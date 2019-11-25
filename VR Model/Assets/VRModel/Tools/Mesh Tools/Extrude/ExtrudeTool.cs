using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools.Meshes
{
	[CreateAssetMenu(menuName = "VRModel/Tools/Extrude Tool")]
	public class ExtrudeTool : MeshTool
	{
		/// <summary> Returns the mesh part extruded out of the main mesh </summary>
		public static List<Entity> Extrude(List<Entity> entities)
		{
			var watch = new System.Diagnostics.Stopwatch();
			watch.Start();
			List<int> vertexIDs = GetSelectedVertexIDs(entities);
			List<MeshVertex> vertices = GetVerticesFromVertexIDs(vertexIDs);
			List<MeshEdge> edges = GetEdgesFromVertexIDs(vertexIDs); // All Edges that are present in the selection
			List<MeshTriangle> triangles = GetGlobalTrianglesFromEdges(edges, TriangleEdgeAdjencyType.Full); // Get all triangles that are fully enclosed by the edges

			// Debug.Log("Time to gather meshPart: " + watch.ElapsedMilliseconds);

			MeshPart meshToSeparate = new MeshPart(vertices, edges, triangles);
			// Debug.Log("SeparationMesh: " + meshToSeparate.ToString());

			MeshPart border = meshToSeparate.GetBorder(); // The ring of edges and vertices around the meshToSeparate
			if (border == null) Debug.LogWarning("No border found");

			Debug.Log($"Border {border.ToString()}");

			meshToSeparate.Extrude(border);

			meshToSeparate.ApplyChanges(manager);


			MeshUpdateSystem.SetTrianglesDirty();
			MeshUpdateSystem.SetVerticesDirty();

			List<Entity> result = meshToSeparate.GetEntities(Handles.mode);
			return result;
		}


		/// <summary> Returns all vertices that are in the current selection </summary>
		private static List<int> GetSelectedVertexIDs(List<Entity> selectedEntitites)
		{
			HashSet<int> uniqueIDs = new HashSet<int>(); // We are using a hashset since we only need unique ids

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
	}
}