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
			List<VertexID> vertexIDs = GetSelectedVertexIDs(entities);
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



	}
}