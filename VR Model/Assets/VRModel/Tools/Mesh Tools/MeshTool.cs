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
		public static EntityManager manager => World.DefaultGameObjectInjectionWorld.EntityManager;

		#region VertexIDs
		/// <summary> Returns all vertices that are in the current selection </summary>
		public static List<VertexID> GetSelectedVertexIDs(List<Entity> selectedEntitites)
		{
			HashSet<VertexID> uniqueIDs = new HashSet<VertexID>(); // We are using a hashset since we only need unique ids

			foreach (var entity in selectedEntitites)
			{
				if (Handles.mode == HandleMode.Vertices && manager.HasComponent<VertexHandleData>(entity))
				{
					var vertexHandle = manager.GetComponentData<VertexHandleData>(entity);
					uniqueIDs.Add(vertexHandle.vertexID);
				}
				else if (Handles.mode == HandleMode.Edges && manager.HasComponent<EdgeHandleData>(entity))
				{
					var edgeHandle = manager.GetComponentData<EdgeHandleData>(entity);
					uniqueIDs.Add(edgeHandle.vertexIDA);
					uniqueIDs.Add(edgeHandle.vertexIDB);
				}
				else if (Handles.mode == HandleMode.Triangles && manager.HasComponent<TriangleHandleData>(entity))
				{
					var triangleHandle = manager.GetComponentData<TriangleHandleData>(entity);
					uniqueIDs.Add(triangleHandle.vertexIDA);
					uniqueIDs.Add(triangleHandle.vertexIDB);
					uniqueIDs.Add(triangleHandle.vertexIDC);
				}
			}

			return uniqueIDs.ToList();
		}

		#endregion

		#region Vertices
		/// <summary> Convertes a list of vertexIDs to a list of meshVertex objects </summary>
		public static List<MeshVertex> GetVerticesFromVertexIDs(List<VertexID> vertexIDs)
		{
			List<MeshVertex> result = new List<MeshVertex>();
			NativeArray<Entity> entityArray = MeshUtility.VertexQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexHandleData> vertexHandleDataArray = MeshUtility.VertexQuery.ToComponentDataArray<VertexHandleData>(Allocator.TempJob);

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
		public static List<MeshEdge> GetEdgesFromVertexIDs(List<VertexID> vertexIDs)
		{
			List<MeshEdge> result = new List<MeshEdge>();

			NativeArray<Entity> entityArray = MeshUtility.EdgeQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<EdgeHandleData> edgeHandleArray = MeshUtility.EdgeQuery.ToComponentDataArray<EdgeHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				EdgeHandleData edgeHandle = edgeHandleArray[i];

				if (vertexIDs.Contains(edgeHandle.vertexIDA)
				&& vertexIDs.Contains(edgeHandle.vertexIDB))
				{
					result.Add(new MeshEdge(edgeHandle));
				}
			}
			entityArray.Dispose();
			edgeHandleArray.Dispose();
			return result;
		}
		#endregion

		#region Triangles
		public enum TriangleEdgeAdjencyType
		{
			Full, // Only triangles that are fully enclosed the given edges
			Part // Triangles that share one of the given edges
		}
		/// <summary>
		/// Gets a list of triangles that are in correleation with a list of edges
		/// The parameter enclosing type allows for detailed filtering: FUll means the list of edges has to have all three edges of a triangle, while Part means the triangle only has to have one edge in the list of edges
		/// </summary>
		public static List<MeshTriangle> GetGlobalTrianglesFromEdges(List<MeshEdge> edges, TriangleEdgeAdjencyType adjecencyType = TriangleEdgeAdjencyType.Full)
		{
			List<MeshTriangle> result = new List<MeshTriangle>();

			NativeArray<Entity> entityArray = MeshUtility.TriangleQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<TriangleHandleData> triangleHandleArray = MeshUtility.TriangleQuery.ToComponentDataArray<TriangleHandleData>(Allocator.TempJob);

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
					if (triangleSide != TriangleSide.None && adjecencyType == TriangleEdgeAdjencyType.Part)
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
						result.Add(new MeshTriangle(triangleHandle));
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
	}
}