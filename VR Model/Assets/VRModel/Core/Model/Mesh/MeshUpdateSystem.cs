using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;
using System.Linq;

namespace KAR.VRModel.Core.Meshes
{
	/// Sends the new positions of the vertices to the meshcontroller of the mesh
	/// Synchronizes the translation component position with the vertexData position
	[UpdateAfter(typeof(HandleUpdateGroup))]
	[AlwaysUpdateSystem]
	public class MeshUpdateSystem : JobComponentSystem
	{
		private VertexUpdateSystem vertexUpdateSystem => World.GetExistingSystem<VertexUpdateSystem>();
		private static HashSet<int> dirtyMeshIDs = new HashSet<int>();

		public static void SetMeshesDirty(params int[] meshIDs)
		{
			foreach (var meshID in meshIDs)
			{
				dirtyMeshIDs.Add(meshID);
			}
		}

		public static void SetMeshesDirty(List<int> meshIDs)
		{
			foreach (var meshID in meshIDs)
			{
				dirtyMeshIDs.Add(meshID);
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			foreach (var meshID in dirtyMeshIDs)
			{
				MeshController meshController = MeshController.GetMeshControllerFromMeshID(meshID);
				Mesh mesh = meshController.GetMesh();

				#region Vertices
				var vertexHandles = VertexHandleManager.GetAllVertexHandlesWithAddresses(meshID);
				List<VertexPosition> positions = new List<VertexPosition>();
				foreach (var handle in vertexHandles)
				{
					foreach (var address in handle.addresses)
					{
						positions.Add(new VertexPosition(
							address.vertexIndex,
							handle.vertexHandleData.globalPosition,
							address.uv,
							address.uv2,
							address.normal,
							(Vector4)address.tangent));
					}
				}
				List<VertexPosition> sortedPositions = positions.OrderBy(x => x.index).ToList(); // Sort the positions by their meshIndex

				var triangleHandles = TriangleHandleManager.GetAllTriangleHandles(meshID); // Gather all triangles in the scene for the specified meshID

				if (sortedPositions.Last().index >= positions.Count) // If the highest index is larger than the amount of positions, we need to compress and reassign the indices
				{
					// Update the triangle indices here
					for (int i = 0; i < triangleHandles.Count; i++)
					{
						TriangleHandleData handle = triangleHandles[i];
						handle.vertexIndexA = sortedPositions.FindIndex(x => x.index == handle.vertexIndexA);
						handle.vertexIndexB = sortedPositions.FindIndex(x => x.index == handle.vertexIndexB);
						handle.vertexIndexC = sortedPositions.FindIndex(x => x.index == handle.vertexIndexC);

						EntityManager.SetComponentData(handle.entity, handle); // Update the trianglehandle entity with the new index
						triangleHandles[i] = handle; // Update the local handle list used for setting the mesh
					}

					// Compress the vertexhandles
					foreach (var handle in vertexHandles)
					{
						var entity = handle.vertexHandleData.entity;
						var buffer = EntityManager.GetBuffer<VertexAddressBufferElement>(entity);

						for (int i = 0; i < buffer.Length; i++)
						{
							var element = buffer[i];
							int newIndex = sortedPositions.FindIndex(x => x.index == element.address.vertexIndex);
							element.address.vertexIndex = newIndex;
							buffer[i] = element;
						}
					}
				}

				Vector3[] vertices = sortedPositions.Select(x => meshController.transform.worldToLocalMatrix.MultiplyPoint(x.position)).ToArray();
				#endregion

				List<int> triangles = new List<int>();
				foreach (var handle in triangleHandles)
				{
					if (handle.vertexIndexA >= vertices.Length
					|| handle.vertexIndexB >= vertices.Length
					|| handle.vertexIndexC >= vertices.Length)
					{
						Debug.LogError("Vertex Index too large");
					};

					triangles.Add(handle.vertexIndexA);
					triangles.Add(handle.vertexIndexB);
					triangles.Add(handle.vertexIndexC);
				}

				Vector2[] uvs = sortedPositions.Select(x => x.uv).ToArray();
				Vector2[] uvs2 = sortedPositions.Select(x => x.uv2).ToArray();
				Vector3[] normals = sortedPositions.Select(x => x.normal).ToArray();
				Vector4[] tangents = sortedPositions.Select(x => x.tangent).ToArray();

				mesh.Clear(); // Clear vertices and triangles
				mesh.vertices = vertices;
				mesh.triangles = triangles.ToArray();
				mesh.uv = uvs;
				mesh.uv2 = uvs2;
				mesh.normals = normals;
				mesh.tangents = tangents;

				mesh.RecalculateBounds();
			}

			dirtyMeshIDs.Clear();
			EntityManager.World.GetExistingSystem<VertexUpdateSystem>().ClearCache();
			return inputDeps;
		}

		private struct VertexPosition
		{
			public int index;
			public Vector3 position;
			public Vector2 uv;
			public Vector2 uv2;
			public Vector3 normal;
			public Vector4 tangent;

			public VertexPosition(int index, Vector3 position, Vector2 uv, Vector2 uv2, Vector3 normal, Vector4 tangent)
			{
				this.index = index;
				this.position = position;
				this.uv = uv;
				this.uv2 = uv2;
				this.normal = normal;
				this.tangent = tangent;
			}
		}
	}
}