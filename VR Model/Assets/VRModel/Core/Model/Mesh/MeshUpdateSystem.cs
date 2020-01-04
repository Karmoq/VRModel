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
				var sortedPositions = positions.OrderBy(x => x.index);

				Vector3[] vertices = sortedPositions.Select(x => meshController.transform.worldToLocalMatrix.MultiplyPoint(x.position)).ToArray();
				#endregion

				var triangleHandles = TriangleHandleManager.GetAllTriangleHandles(meshID);

				List<int> triangles = new List<int>();
				foreach (var handle in triangleHandles)
				{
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