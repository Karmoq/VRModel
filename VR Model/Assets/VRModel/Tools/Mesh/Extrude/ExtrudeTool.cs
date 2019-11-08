using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
			else
			{
				UpdateSelectionPositions();
			}
			positionLastFrame = transform.position;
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
			var watch = new System.Diagnostics.Stopwatch();
			watch.Start();
			List<int> vertexIDs = GetSelectedVertexIDs();
			List<MeshVertex> vertices = GetVerticesFromVertexIDs(vertexIDs);
			List<MeshEdge> edges = GetEdgesFromVertexIDs(vertexIDs); // All Edges that are present in the selection
			List<MeshTriangle> triangles = GetTrianglesFromEdges(edges, TriangleEnclosingType.Full); // Get all triangles that are fully enclosed by the edges

			// Debug.Log("Time to gather meshPart: " + watch.ElapsedMilliseconds);

			MeshPart meshToSeparate = new MeshPart(vertices, edges, triangles);
			// Debug.Log(meshToSeparate.ToString());

			MeshPart border = meshToSeparate.GetBorder(); // The ring of edges and vertices around the meshToSeparate
			if (border == null) Debug.LogWarning("No border found");
			// Debug.Log("Border " + border.ToString());

			debugEdges = border.edges;
			debugVertices = border.vertices;

			meshToSeparate.Extrude(border);

			meshToSeparate.ApplyChanges(manager);

			selectedEntities = meshToSeparate.GetEntities(Handles.mode);


			MeshUpdateSystem.SetTrianglesDirty();
			MeshUpdateSystem.SetVerticesDirty();
		}

		/// <summary> Returns all vertices that are in the current selection </summary>
		private List<int> GetSelectedVertexIDs()
		{
			HashSet<int> uniqueIDs = new HashSet<int>(); // We are using a hashset since we only need unique ids

			foreach (var entity in selectedEntities)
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

		#region Debug
		private List<MeshVertex> debugVertices = new List<MeshVertex>();
		private List<MeshEdge> debugEdges = new List<MeshEdge>();
		private List<MeshTriangle> debugTriangles = new List<MeshTriangle>();

		private void OnDrawGizmos()
		{
			float hueStep;
			float hue;

			if (debugEdges.Count > 0)
			{
				hueStep = 0.5f / (float)debugEdges.Count;
				hue = 0;
				foreach (var edge in debugEdges)
				{
					Gizmos.color = Color.HSVToRGB(hue, 1, 1);
					hue += hueStep;
					Gizmos.DrawLine(edge.edgeHandle.positionA, edge.edgeHandle.positionB);
				}
			}


			if (debugVertices.Count > 0)
			{
				hueStep = 0.5f / (float)debugVertices.Count;
				hue = 0;
				foreach (var vertex in debugVertices)
				{
					Gizmos.color = Color.HSVToRGB(hue, 1, 1);
					hue += hueStep;
					Gizmos.DrawSphere(vertex.vertexHandleData.globalPosition, 0.01f);
				}
			}
		}
		#endregion

	}
}