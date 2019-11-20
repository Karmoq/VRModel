using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Physics.Systems;
using UnityEngine;
using Unity.Collections;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Core.Meshes;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshUtility
	{
		public static EntityManager manager => World.Active.EntityManager;


		#region Queries
		public static EntityQuery VertexQuery => World.Active.EntityManager.CreateEntityQuery(typeof(VertexHandleData));
		public static EntityQuery EdgeQuery => World.Active.EntityManager.CreateEntityQuery(typeof(EdgeHandleData));
		public static EntityQuery TriangleQuery => World.Active.EntityManager.CreateEntityQuery(typeof(TriangleHandleData));
		#endregion


		public static List<MeshVertex> GetAllVertexHandles()
		{
			List<MeshVertex> result = new List<MeshVertex>();
			NativeArray<Entity> entityArray = MeshUtility.VertexQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexHandleData> vertexHandleDataArray = MeshUtility.VertexQuery.ToComponentDataArray<VertexHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexHandleData vertexHandleData = vertexHandleDataArray[i];

				// Get the vertex addresses
				List<VertexAddress> vertexAddresses = new List<VertexAddress>();

				var indexBuffer = manager.GetBuffer<VertexAddressBufferElement>(entity);
				foreach (var index in indexBuffer)
				{
					vertexAddresses.Add(index);
				}

				// Create the new struct
				MeshVertex newMeshVertex = new MeshVertex(
					entity,
					vertexHandleData,
					vertexAddresses
				);

				result.Add(newMeshVertex);
			}
			entityArray.Dispose();
			vertexHandleDataArray.Dispose();

			return result;
		}

		public static List<MeshEdge> GetAllEdgeHandles()
		{
			List<MeshEdge> result = new List<MeshEdge>();
			NativeArray<Entity> entityArray = MeshUtility.EdgeQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<EdgeHandleData> edgeHandleDataArray = MeshUtility.EdgeQuery.ToComponentDataArray<EdgeHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				EdgeHandleData edgeHandleData = edgeHandleDataArray[i];

				MeshEdge newMeshVertex = new MeshEdge(entity, edgeHandleData);
				result.Add(newMeshVertex);
			}

			entityArray.Dispose();
			edgeHandleDataArray.Dispose();
			return result;
		}

		public static List<MeshTriangle> GetAllTriangleHandles()
		{
			List<MeshTriangle> result = new List<MeshTriangle>();
			NativeArray<Entity> entityArray = MeshUtility.TriangleQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<TriangleHandleData> triangleHandleDataArray = MeshUtility.TriangleQuery.ToComponentDataArray<TriangleHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				TriangleHandleData triangleHandleData = triangleHandleDataArray[i];

				MeshTriangle newMeshVertex = new MeshTriangle(entity, triangleHandleData);
				result.Add(newMeshVertex);
			}

			entityArray.Dispose();
			triangleHandleDataArray.Dispose();
			return result;
		}


	}
}