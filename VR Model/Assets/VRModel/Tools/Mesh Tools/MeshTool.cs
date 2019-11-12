using System;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools.Meshes
{
	public abstract class MeshTool : Tool
	{
		#region Input
		[SerializeField] public SteamVR_Action_Boolean previousHandleMode;
		[SerializeField] public SteamVR_Action_Boolean nextHandleMode;
		[SerializeField] public SteamVR_Action_Vector2 scaleZone;
		#endregion

		#region Settings
		// Scale of the colliders
		[SerializeField] public PerHandleColliderSetting colliderSetting;
		#endregion

		#region Utility
		public static EntityManager manager => World.Active.EntityManager;

		#region Queries
		private static EntityQuery vertexQuery;
		private static EntityQuery vertexHandleQuery;
		private static EntityQuery edgeQuery;
		private static EntityQuery triangleQuery;

		public static void LoadQueries()
		{
			vertexQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexHandleData));
			edgeQuery = World.Active.EntityManager.CreateEntityQuery(typeof(EdgeHandleData));
			triangleQuery = World.Active.EntityManager.CreateEntityQuery(typeof(TriangleHandleData));
		}
		#endregion

		#region Vertices
		/// <summary> Convertes a list of vertexIDs to a list of vertex structs </summary>
		public static List<MeshVertex> GetVerticesFromVertexIDs(List<int> vertexIDs)
		{
			LoadQueries();
			List<MeshVertex> result = new List<MeshVertex>();
			NativeArray<Entity> entityArray = vertexQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexHandleData> vertexHandleDataArray = vertexQuery.ToComponentDataArray<VertexHandleData>(Allocator.TempJob);

			foreach (var ID in vertexIDs.Distinct())
			{
				for (int i = 0; i < entityArray.Length; i++)
				{
					Entity vertexHandleEntity = entityArray[i];
					VertexHandleData vertexHandleData = vertexHandleDataArray[i];

					if (vertexHandleData.vertexID == ID)
					{
						// Get the vertex addresses
						List<VertexAddress> vertexAddresses = new List<VertexAddress>();

						var indexBuffer = manager.GetBuffer<VertexAddressBufferElement>(vertexHandleEntity);
						foreach (var index in indexBuffer)
						{
							vertexAddresses.Add(index);
						}

						// Create the new struct
						MeshVertex newMeshVertex = new MeshVertex(
							vertexHandleEntity,
							vertexHandleData,
							vertexAddresses
						);

						result.Add(newMeshVertex);
						break; // break as we already found our ID and can proceed to the next VertexID
					}

				}
			}
			entityArray.Dispose();
			vertexHandleDataArray.Dispose();

			return result;
		}
		#endregion

		#region Edges
		public static List<MeshEdge> GetEdgesFromVertexIDs(List<int> vertexIDs)
		{
			List<MeshEdge> result = new List<MeshEdge>();

			NativeArray<Entity> entityArray = edgeQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<EdgeHandleData> edgeHandleArray = edgeQuery.ToComponentDataArray<EdgeHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				EdgeHandleData edgeHandle = edgeHandleArray[i];

				if (vertexIDs.Contains(edgeHandle.vertexIDA)
				&& vertexIDs.Contains(edgeHandle.vertexIDB))
				{
					result.Add(new MeshEdge(entity, edgeHandle));
				}
			}
			entityArray.Dispose();
			edgeHandleArray.Dispose();
			return result;
		}
		#endregion

		#region Triangles
		public enum TriangleEnclosingType
		{
			Full, // Only triangles that are fully enclosed the given edges
			Part // Triangles that share one of the given edges
		}
		/// <summary>
		/// Gets a list of triangles that are in correleation with a list of edges
		/// The parameter enclosing type allows for detailed filtering: FUll means the list of edges has to have all three edges of a triangle, while Part means the triangle only has to have one edge in the list of edges
		/// </summary>
		public static List<MeshTriangle> GetTrianglesFromEdges(List<MeshEdge> edges, TriangleEnclosingType enclosingType = TriangleEnclosingType.Full)
		{
			List<MeshTriangle> result = new List<MeshTriangle>();

			NativeArray<Entity> entityArray = triangleQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<TriangleHandleData> triangleHandleArray = triangleQuery.ToComponentDataArray<TriangleHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				TriangleHandleData triangleHandle = triangleHandleArray[i];

				// Bools to check if these sides were included
				bool AB = false;
				bool BC = false;
				bool CA = false;

				foreach (var edge in edges)
				{
					TriangleSide triangleSide = MeshTriangle.GetSide(triangleHandle, edge);
					// Check if we can break early when we only need one side
					if (triangleSide != TriangleSide.None && enclosingType == TriangleEnclosingType.Part)
					{
						AB = BC = CA = true;
					}
					else if (triangleSide == TriangleSide.AB || triangleSide == TriangleSide.BA)
					{
						AB = true;
					}
					else if (triangleSide == TriangleSide.BC || triangleSide == TriangleSide.CB)
					{
						BC = true;
					}
					else if (triangleSide == TriangleSide.CA || triangleSide == TriangleSide.AC)
					{
						CA = true;
					}

					if (AB && BC && CA)
					{
						result.Add(new MeshTriangle(entity, triangleHandle));
						break; // 
					}
				}
			}
			entityArray.Dispose();
			triangleHandleArray.Dispose();
			return result;
		}

		#endregion
		#endregion


		#region Settings
		#region Collider
		[System.Serializable]
		public class ColliderSetting : ToolSetting
		{
			public Vector3 scale = Vector3.one * 0.3f;
			public ColliderType colliderType = ColliderType.Sphere;
			public Mesh colliderMesh;

			public ColliderSetting() : base() { }
			public ColliderSetting(Side side) : base(side) { }
		}

		[System.Serializable]
		public class PerHandleColliderSetting : PerHandleSetting<ColliderSetting> { }
		#endregion
		#endregion
	}
}