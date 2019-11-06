using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using UnityEngine;


namespace KAR.VRModel.Tools.Meshes
{
	public class ExtrudeTool : MeshTool
	{

		private void Update()
		{
			if (!active)
			{
				UpdateHovered();
			}
		}


		protected override void OnBeginAction()
		{
			Extrude();
		}


		protected override void OnCompleteAction()
		{
		}

		private void Extrude()
		{
			// Gather all vertices
			// Get all edges that are on the outer border (these are the edges that have only one face)
			// Duplicate all vertices that are on these edges
			// Create Edges between the old vertices and the new vertices
			// Create Faces between the edges

			List<int> vertexIDs = GetSelectedVertexIDs();
			Debug.Log(vertexIDs.Count);

			List<EdgeHandleData> edges = GetEdgesFromVertexIDs(vertexIDs); // All Edges that are present in the selection
			List<TriangleHandleData> faces = GetTrianglesFromVertexIDs(vertexIDs); // All Triangles that are present in the selection

			List<EdgeHandleData> borderEdges = GetBorderEdges(edges, faces); // All edges with only one face adjacent


			// Duplicate the vertices that are on the borderedges
			// For every face in the extrude faces, search for indices connected to the old vertices and replace them with the new index
			// Create the connecting faces
			// Refresh the triangles of the mesh
			// Refresh all edges

		}

		/// <summary> Returns all vertices that are in the current selection </summary>
		private List<int> GetSelectedVertexIDs()
		{
			List<int> result = new List<int>();

			foreach (var entity in selectedEntities)
			{
				if (Handles.mode == HandleMode.Vertices && manager.HasComponent<VertexHandleData>(entity))
				{
					var vertexHandle = manager.GetComponentData<VertexHandleData>(entity);
					result.Add(vertexHandle.vertexID);
				}
				else if (Handles.mode == HandleMode.Edges && manager.HasComponent<EdgeHandleData>(entity))
				{
					var edgeHandle = manager.GetComponentData<EdgeHandleData>(entity);
					if (!result.Contains(edgeHandle.vertexA)) result.Add(edgeHandle.vertexA);
					if (!result.Contains(edgeHandle.vertexB)) result.Add(edgeHandle.vertexB);
				}
				else if (Handles.mode == HandleMode.Triangles && manager.HasComponent<TriangleHandleData>(entity))
				{
					var triangleHandle = manager.GetComponentData<TriangleHandleData>(entity);
					if (!result.Contains(triangleHandle.vertexIDA)) result.Add(triangleHandle.vertexIDA);
					if (!result.Contains(triangleHandle.vertexIDB)) result.Add(triangleHandle.vertexIDB);
					if (!result.Contains(triangleHandle.vertexIDC)) result.Add(triangleHandle.vertexIDC);
				}
			}

			return result;
		}

		#region Get Border Edges
		// TODO: Jobify this
		private List<EdgeHandleData> GetBorderEdges(List<EdgeHandleData> edges, List<TriangleHandleData> triangles)
		{
			List<EdgeHandleData> result = new List<EdgeHandleData>();

			foreach (var edge in edges)
			{
				int counter = 0;
				foreach (var triangle in triangles)
				{
					if (triangle.ContainsEdge(edge))
					{
						counter++;
						if (counter > 1)
						{
							break; // Break early as we only want the edges with one adjacent triangle
						}
					}
				}
				if (counter == 1)
				{
					result.Add(edge);
				}
			}
			return result;
		}
		#endregion

		#region Duplicate Vertices

		private List<VertexDataPair> SplitVertices(List<VertexData> vertices)
		{
			List<VertexDataPair> result = new List<VertexDataPair>();
			foreach (var vertexData in vertices)
			{
			}
			return result;
		}

		private struct VertexDataPair
		{
			public VertexData original;
			public VertexData copy;

			public VertexDataPair(VertexData original, VertexData copy)
			{
				this.original = original;
				this.copy = copy;
			}
		}
		#endregion

		#region Debug
		private List<EdgeHandleData> debugEdges = new List<EdgeHandleData>();
		private List<TriangleHandleData> debugTriangles = new List<TriangleHandleData>();


		private void OnDrawGizmos()
		{
			Gizmos.color = Color.red;
			foreach (var edge in debugEdges)
			{
				Gizmos.DrawLine(edge.positionA, edge.positionB);
			}
		}
		#endregion
	}
}