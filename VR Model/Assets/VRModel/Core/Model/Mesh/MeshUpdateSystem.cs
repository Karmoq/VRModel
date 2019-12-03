using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using Unity.Jobs;
using Unity.Collections;
using UnityEngine;
using Unity.Burst;
using System.Linq;

namespace KAR.VRModel.Core.Meshes
{
	/// Sends the new positions of the vertices to the meshcontroller of the mesh
	/// Synchronizes the translation component position with the vertexData position
	[UpdateAfter(typeof(HandleUpdateGroup))]
	public class MeshUpdateSystem : JobComponentSystem
	{
		private VertexUpdateSystem vertexUpdateSystem => World.Active.GetExistingSystem<VertexUpdateSystem>();

		private static bool verticesDirty = false;
		public static void SetVerticesDirty() => verticesDirty = true;
		private static bool trianglesDirty = false;
		public static void SetTrianglesDirty() => trianglesDirty = true;

		private NativeMultiHashMap<int, VertexPosition> vertexMap;
		private NativeHashMap<int, int> dirtyMeshesVertices;

		private NativeMultiHashMap<int, Triangle> triangleMap;
		private NativeHashMap<int, int> dirtyMeshesTriangles;


		protected override void OnCreate()
		{
			vertexMap = new NativeMultiHashMap<int, VertexPosition>(100 * 8128, Allocator.Persistent);
			dirtyMeshesVertices = new NativeHashMap<int, int>(10, Allocator.Persistent);

			triangleMap = new NativeMultiHashMap<int, Triangle>(100 * 8128, Allocator.Persistent);
			dirtyMeshesTriangles = new NativeHashMap<int, int>(10, Allocator.Persistent);
		}

		protected override void OnDestroy()
		{
			if (vertexMap.IsCreated) vertexMap.Dispose();
			if (dirtyMeshesVertices.IsCreated) dirtyMeshesVertices.Dispose();

			if (triangleMap.IsCreated) triangleMap.Dispose();
			if (dirtyMeshesTriangles.IsCreated) dirtyMeshesTriangles.Dispose();
		}

		[BurstCompile]
		public struct UpdateVertexJob : IJobForEachWithEntity<VertexHandleData>
		{
			[ReadOnly]
			public BufferFromEntity<VertexAddressBufferElement> indexBufferFromEntity;

			public NativeHashMap<int, int>.ParallelWriter dirtyMeshes; // this is only a hashmap because we need the parallel writing, i have not found any other way to allow parallel writing
			public NativeMultiHashMap<int, VertexPosition>.ParallelWriter results; // meshID - vertexIDs

			// public NativeMultiHashMap<int, VertexPosition> results; // meshID - vertexIDs
			public void Execute(Entity entity, int index, ref VertexHandleData vertexHandleData)
			{
				dirtyMeshes.TryAdd(vertexHandleData.meshID, 0);

				DynamicBuffer<VertexAddressBufferElement> indexBuffer = indexBufferFromEntity[entity];
				for (int i = 0; i < indexBuffer.Length; i++)
				{
					results.Add(vertexHandleData.meshID,
					new VertexPosition(
						indexBuffer[i].address.vertexIndex,
						vertexHandleData.globalPosition
					));
				}
				vertexHandleData.dirty = false;
			}
		}

		[BurstCompile]
		public struct UpdateTriangleJob : IJobForEachWithEntity<TriangleHandleData>
		{
			public NativeHashMap<int, int>.ParallelWriter dirtyMeshes; // look at updatevertexjob to see why a hashmap im too lazy to copy paste
			public NativeMultiHashMap<int, Triangle>.ParallelWriter results; // meshID - Triangle
			public void Execute(Entity entity, int index, ref TriangleHandleData triangleData)
			{
				dirtyMeshes.TryAdd(triangleData.meshID, 0);

				results.Add(triangleData.meshID, new Triangle(
					triangleData.vertexIndexA,
					triangleData.vertexIndexB,
					triangleData.vertexIndexC
				));
			}
		}


		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			#region Update Vertices
			if (verticesDirty)
			{
				JobHandle vertexJob = new UpdateVertexJob()
				{
					results = vertexMap.AsParallelWriter(),
					dirtyMeshes = dirtyMeshesVertices.AsParallelWriter(),
					indexBufferFromEntity = GetBufferFromEntity<VertexAddressBufferElement>()
				}.Schedule(this, inputDeps);
				vertexJob.Complete();

				UpdateVertices();

				dirtyMeshesVertices.Clear();
				vertexMap.Clear();

				inputDeps = vertexJob;
			}
			#endregion

			#region Update Triangles
			if (trianglesDirty)
			{
				JobHandle triangleJob = new UpdateTriangleJob()
				{
					results = triangleMap.AsParallelWriter(),
					dirtyMeshes = dirtyMeshesTriangles.AsParallelWriter()
				}.Schedule(this, inputDeps);
				triangleJob.Complete();
				UpdateTriangles();

				dirtyMeshesTriangles.Clear();
				triangleMap.Clear();

				inputDeps = triangleJob;
			}
			#endregion

			vertexUpdateSystem.ClearCache();
			return inputDeps;
		}

		#region Vertices
		private void UpdateVertices()
		{
			var dirtyMeshIDs = dirtyMeshesVertices.GetKeyArray(Allocator.TempJob);

			foreach (var key in dirtyMeshIDs)
			{
				int meshID = key;
				MeshController meshController = MeshController.GetMeshControllerFromMeshID(meshID);
				if (meshController == null)
				{
					Debug.LogWarning($"MeshController with ID {meshID} not found!");
					continue;
				}
				List<VertexPosition> vertexPositions = new List<VertexPosition>();

				foreach (var position in vertexMap.GetValuesForKey(meshID))
				{
					vertexPositions.Add(position);
				}

				var sortedVertices = vertexPositions.OrderBy(x => x.index); // Sort the vertices after their indices

				Mesh mesh = meshController.GetMesh(); // Get the mesh of the meshController

				mesh.SetVertices(sortedVertices.Select(
					x => meshController.transform.worldToLocalMatrix.MultiplyPoint(x.globalPosition)).ToArray());
				// Convert the list of sorted VertexPositions to Vector3 and multply every item by the transform matrix

			}
			dirtyMeshIDs.Dispose();

			verticesDirty = false;
		}

		public struct VertexPosition
		{
			public int index;
			public Vector3 globalPosition;

			public VertexPosition(int index, Vector3 globalPosition)
			{
				this.index = index;
				this.globalPosition = globalPosition;
			}
		}
		#endregion

		#region Triangles
		private void UpdateTriangles()
		{
			var dirtyMeshIDs = dirtyMeshesTriangles.GetKeyArray(Allocator.TempJob);

			foreach (var key in dirtyMeshIDs)
			{
				int meshID = key;
				MeshController meshController = MeshController.GetMeshControllerFromMeshID(meshID);
				if (meshController == null)
				{
					Debug.Log($"MeshController with meshID {meshID} not found!");
					continue;
				}

				List<int> tris = new List<int>();

				foreach (var triangle in triangleMap.GetValuesForKey(meshID))
				{
					tris.Add(triangle.indexA);
					tris.Add(triangle.indexB);
					tris.Add(triangle.indexC);
				}

				Mesh mesh = meshController.GetMesh();

				mesh.SetTriangles(tris.ToArray(), 0);
				mesh.RecalculateNormals();
			}

			dirtyMeshIDs.Dispose();

			trianglesDirty = false;
		}

		public struct Triangle
		{
			public int indexA;
			public int indexB;
			public int indexC;

			public Triangle(int indexA, int indexB, int indexC)
			{
				this.indexA = indexA;
				this.indexB = indexB;
				this.indexC = indexC;
			}
		}
		#endregion
	}
}