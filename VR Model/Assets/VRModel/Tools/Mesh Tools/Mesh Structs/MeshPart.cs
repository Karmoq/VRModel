using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	/// <summary> 
	/// This is a class that represents a collection of vertices, edges and triangles.
	/// It has some Utility functions that allow easier access to collective data
	/// </summary>
	public class MeshPart
	{
		public List<MeshVertex> vertices = new List<MeshVertex>();
		public List<MeshEdge> edges = new List<MeshEdge>();
		public List<MeshTriangle> triangles = new List<MeshTriangle>();

		public MeshPart() { }
		public MeshPart(List<MeshVertex> vertices, List<MeshEdge> edges, List<MeshTriangle> triangles)
		{
			this.vertices = vertices;
			this.edges = edges;
			this.triangles = triangles;
		}

		#region Get Data
		/// <summary> Returns entities depending on the handlemode </summary>
		public List<Entity> GetEntities(HandleMode handleMode)
		{
			List<Entity> result = new List<Entity>();

			if (handleMode == HandleMode.Vertices)
			{
				foreach (var vertex in vertices)
				{
					result.Add(vertex.entity);
				}
			}
			else if (handleMode == HandleMode.Edges)
			{
				foreach (var edge in edges)
				{
					result.Add(edge.entity);
				}
			}
			else if (handleMode == HandleMode.Triangles)
			{
				foreach (var triangle in triangles)
				{
					result.Add(triangle.entity);
				}
			}
			return result;
		}

		/// <summary> Returns all vertices from field vertices that are part of edges </summary>
		public List<MeshVertex> GetVertices(params MeshEdge[] edges)
		{
			List<MeshVertex> result = new List<MeshVertex>();
			foreach (var edge in edges)
			{
				foreach (var vertex in vertices)
				{
					if (edge.edgeHandle.vertexIDA == vertex.vertexHandleData.vertexID
					|| edge.edgeHandle.vertexIDB == vertex.vertexHandleData.vertexID)
					{
						result.Add(vertex);
					}
				}
			}
			return result;
		}

		#region Get Triangles
		/// <summary> Get all triangles that have one of their edges covered by edges </summary>
		public List<MeshTriangle> GetTrianglesFromEdgesPart(params MeshEdge[] edges)
		{
			List<MeshTriangle> result = new List<MeshTriangle>();
			foreach (var triangle in triangles)
			{
				foreach (var edge in edges)
				{
					if (triangle.GetSide(edge) != TriangleSide.None)
					{
						result.Add(triangle);
						break;
					}
				}
			}
			return result;
		}

		/// <summary> Returns the first triangle found where one of its edges is edge </summary>
		public MeshTriangle GetTriangleFromEdge(MeshEdge edge)
		{
			foreach (var triangle in triangles)
			{
				if (triangle.GetSide(edge) != TriangleSide.None)
				{
					return triangle;
				}
			}
			return null;
		}
		#endregion


		/// <summary> Returns a MeshPart with all vertices and edges on the borders </summary>
		public MeshPart GetBorder()
		{
			MeshPart result = new MeshPart();
			Dictionary<int, MeshVertex> borderVertices = new Dictionary<int, MeshVertex>();
			List<MeshEdge> borderEdges = new List<MeshEdge>();

			#region Gathering
			// Gather all edges and vertices on the border
			foreach (var edge in edges)
			{
				int counter = 0;
				foreach (var triangle in triangles)
				{
					if (triangle.GetSide(edge) != TriangleSide.None)
					{
						counter++;
					}
					if (counter > 1)
					{
						break;
					}
				}
				if (counter == 1)
				{
					borderEdges.Add(edge);

					foreach (var vertex in GetVertices(edge))
					{
						if (!borderVertices.ContainsKey(vertex.vertexID))
						{
							borderVertices.Add(vertex.vertexID, vertex);
						}
					}
				}
			}
			#endregion


			// Debug.Log("Edges: " + borderEdges.Count);
			// Debug.Log("Vertices: " + borderVertices.Count);

			if (borderEdges.Count == 0) return result;
			#region Sorting
			// Sort the edges into one consistent line
			// This is achieved by "wandering" along the edges. 
			// We start at one vertex, find an edge that has that vertex on one of its ends.
			// We add the vertex and the edge to the result.
			// We jump to the other side of the edge and remove the edge to prevent the algorithm from turning around

			List<MeshVertex> resultVertices = new List<MeshVertex>();
			List<MeshEdge> resultEdges = new List<MeshEdge>();


			#region Initialze the first Edge
			MeshEdge firstEdge = borderEdges[0];
			MeshTriangle triangleOfEdge = GetTrianglesFromEdgesPart(firstEdge)[0];

			// Get the exact side of the triangle to check for the edge direction
			TriangleSide side = triangleOfEdge.GetSide(firstEdge);
			// Gets used to determine the search direction of the while loop
			bool clockWise = (side == TriangleSide.AB || side == TriangleSide.BC || side == TriangleSide.CA);

			// Get the very first vertexID to add the first vertex to the results
			int currentVertexID = clockWise ? firstEdge.edgeHandle.vertexIDA : firstEdge.edgeHandle.vertexIDB;
			resultVertices.Add(borderVertices[currentVertexID]);
			borderVertices.Remove(currentVertexID);

			// Add the first edge
			resultEdges.Add(firstEdge);
			borderEdges.Remove(firstEdge);

			// Update currentVertexID to the other vertexID of the edge and add that second vertex to the rsults
			currentVertexID = !clockWise ? firstEdge.edgeHandle.vertexIDA : firstEdge.edgeHandle.vertexIDB; // The starting point of the loop. This should be the second point of the edge since we add the first edge manually
			resultVertices.Add(borderVertices[currentVertexID]);
			borderVertices.Remove(currentVertexID);
			#endregion


			int timeOut = 0;
			while (borderEdges.Count > 0 && timeOut < 5000)
			{
				timeOut++; // Just a safety measure to prevent complete crashing if I made a mistake
				bool found = false; // If we found an edge that has the currentVertexID. Also means that the currentVertexID gets updated to the other side of that edge
				foreach (var edge in borderEdges)
				{
					if (currentVertexID == edge.edgeHandle.vertexIDA)
					{
						currentVertexID = edge.edgeHandle.vertexIDB; // Update the currentVertexID
						resultEdges.Add(edge); // Add the edge to the results
						borderEdges.Remove(edge); // Remove the edge from the loop. We can do this since we are breaking out of the loop anyways
						found = true;
						break; // break out of the edge loop
					}
					else if (currentVertexID == edge.edgeHandle.vertexIDB)
					{
						currentVertexID = edge.edgeHandle.vertexIDA; // Update the currentVertexID
						resultEdges.Add(edge); // Add the edge to the results
						borderEdges.Remove(edge); // Remove the edge from the loop. We can do this since we are breaking out of the loop anyways
						found = true;
						break; // break out of the edge loop
					}
				}

				if (found) // if we found an edge, that means we updated the currentVertexID
				{
					if (borderVertices.ContainsKey(currentVertexID))
					{
						resultVertices.Add(borderVertices[currentVertexID]); // Add the vertex with the new currentVertexID
						borderVertices.Remove(currentVertexID); // Remove the vertex from the borderVertices
					}
				}
				else // If we did not find an edge and did not update the currentVertexID, find a new first edge and initialize it
				{
					#region Initialze a new first Edge
					MeshEdge newEdge = borderEdges[0];
					MeshTriangle triangleOfNewEdge = GetTrianglesFromEdgesPart(newEdge)[0];

					// Get the exact side of the triangle to check for the edge direction
					TriangleSide newEdgeSide = triangleOfNewEdge.GetSide(newEdge);
					// Gets used to determine the search direction of the while loop
					clockWise = (newEdgeSide == TriangleSide.AB || newEdgeSide == TriangleSide.BC || newEdgeSide == TriangleSide.CA);

					// Get the very first vertexID to add the first vertex to the results
					currentVertexID = clockWise ? newEdge.edgeHandle.vertexIDA : newEdge.edgeHandle.vertexIDB;
					resultVertices.Add(borderVertices[currentVertexID]);
					borderVertices.Remove(currentVertexID);

					// Add the first edge
					resultEdges.Add(newEdge);
					borderEdges.Remove(newEdge);

					// Update currentVertexID to the other vertexID of the edge and add that second vertex to the rsults
					currentVertexID = !clockWise ? newEdge.edgeHandle.vertexIDA : newEdge.edgeHandle.vertexIDB; // The starting point of the loop. This should be the second point of the edge since we add the first edge manually
					resultVertices.Add(borderVertices[currentVertexID]);
					borderVertices.Remove(currentVertexID);
					#endregion
				}
			}

			result.edges = resultEdges;
			result.vertices = resultVertices;
			#endregion
			return result;
		}
		#endregion

		#region Actions
		public void Extrude(MeshPart extrudePart)
		{
			var watch = new System.Diagnostics.Stopwatch();
			watch.Start();
			List<VertexPair> pairsForBridge = Separate(extrudePart); // Separate the part
																	 // Debug.Log("Separation time: " + watch.ElapsedMilliseconds);
			watch.Restart();


			MeshPart bridge = Bridge(pairsForBridge); // Create bridges between the separated part and the main mesh
													  // Debug.Log("Bridge time: " + watch.ElapsedMilliseconds);

			watch.Restart();
			bridge.ApplyChanges(World.Active.EntityManager); // Apply the bridge entities
															 // Debug.Log("Bridge Application time: " + watch.ElapsedMilliseconds);
		}

		/// <summary> Separates the meshPart from the mesh at every vertex. Returns list of vertexpairs that represent the old and the new vertices </summary>
		public List<VertexPair> Separate(MeshPart separationPart)
		{
			Dictionary<int, int> vertexCounts = MeshController.GetVertexCounts();
			List<VertexPair> vertexPairs = new List<VertexPair>();

			// Create copies of the edges since they moved with the meshpart and we need some on the main mesh
			// We have to do this first as the edges will be edited later
			EdgeHandleManager.CreateCopy(separationPart.edges.Select(e => e.edgeHandle).ToArray());


			// Remove the seperation vertices as they will remain on the old mesh
			foreach (var vertex in separationPart.vertices)
			{
				this.vertices.Remove(vertex);
			}

			#region Create Vertices
			List<MeshVertex> newVertices = new List<MeshVertex>();

			List<VertexHandleManager.VertexHandleWithAddresses> cache = new List<VertexHandleManager.VertexHandleWithAddresses>();
			foreach (var vertex in separationPart.vertices)
			{
				int meshID = vertex.vertexHandleData.meshID;

				List<VertexAddress> newVertexAddresses = new List<VertexAddress>();

				#region Get new Indices
				// Get new indices from the meshes for the new vertices
				if (vertexCounts.ContainsKey(meshID))
				{
					foreach (var index in vertex.vertexAddresses)
					{
						int newIndex = vertexCounts[meshID]; // dont add one because the count is always one larger than the last index
						VertexAddress newAddress = new VertexAddress(meshID, newIndex);
						newVertexAddresses.Add(newAddress);
						vertexCounts[meshID] = newIndex + 1; // update the vertexcount in the local dictionary. The actual vertexcount of the mesh itself will be updated in meshupdatesystem
					}
				}
				#endregion

				cache.Add(new VertexHandleManager.VertexHandleWithAddresses(vertex.vertexHandleData, newVertexAddresses));
			}

			this.vertices.AddRange(newVertices); // Add the new vertices to this meshPart

			// Create all the new VertexHandles
			var newVertexHandles = VertexHandleManager.CreateCopy(cache.ToArray());
			for (int i = 0; i < newVertexHandles.Count; i++)
			{
				VertexHandleManager.VertexHandleWithAddresses entry = newVertexHandles[i];

				#region New Vertex
				MeshVertex newVertex = new MeshVertex(
					entry.vertexHandleData.entity,
					entry.vertexHandleData,
					entry.addresses,
					true
				);
				newVertices.Add(newVertex); // Cache the new vertices to prevent collection modification while iterating
				#endregion

				// Add a new VertexPair
				vertexPairs.Add(new VertexPair(separationPart.vertices[i], newVertex));
			}
			#endregion

			#region Update handles
			// Replace Edge Indices
			foreach (var edge in edges)
			{
				edge.ReplaceVertices(vertexPairs);
			}

			// Replace Triangle Indices
			foreach (var triangle in triangles)
			{
				triangle.ReplaceVertices(vertexPairs);
			}
			#endregion

			// Tell the meshupdatesystem that there are dirty triangles and that they need to be reloaded
			MeshUpdateSystem.SetTrianglesDirty();
			return vertexPairs;
		}


		/// <summary> Creates Bridges between all the vertexPairs </summary>
		public MeshPart Bridge(List<VertexPair> vertexPairs)
		{
			MeshPart result = new MeshPart();


			for (int i = 0; i < vertexPairs.Count; i++)
			{
				VertexPair thisVertexPair = vertexPairs[i];
				VertexPair nextVertexPair = (i == vertexPairs.Count - 1) ? vertexPairs[0] : vertexPairs[i + 1];

				#region Edges
				EdgeHandleData straightEdgeHandle = EdgeHandleManager.Create(
					thisVertexPair.vertexA.vertexHandleData,
					thisVertexPair.vertexB.vertexHandleData
				);
				result.edges.Add(new MeshEdge(straightEdgeHandle.entity, straightEdgeHandle, true));

				EdgeHandleData diagonalEdgeHandle = EdgeHandleManager.Create(
					thisVertexPair.vertexA.vertexHandleData,
					nextVertexPair.vertexB.vertexHandleData
				);
				result.edges.Add(new MeshEdge(diagonalEdgeHandle.entity, diagonalEdgeHandle, true));
				#endregion


				#region Triangles
				TriangleHandleData firstTriangle = TriangleHandleManager.Create(
					thisVertexPair.vertexA.vertexHandleData,
					nextVertexPair.vertexB.vertexHandleData,
					thisVertexPair.vertexB.vertexHandleData
				);
				result.triangles.Add(new MeshTriangle(firstTriangle.entity, firstTriangle, true));

				TriangleHandleData secondTriangle = TriangleHandleManager.Create(
					thisVertexPair.vertexA.vertexHandleData,
					nextVertexPair.vertexA.vertexHandleData,
					nextVertexPair.vertexB.vertexHandleData
				);
				result.triangles.Add(new MeshTriangle(secondTriangle.entity, secondTriangle, true));
				#endregion
			}

			// Debug.Log("Bridge Part: " + result.ToString());
			return result;
		}
		#endregion




		#region Utility


		#endregion



		#region Debug
		public bool debugApply = false;
		public void ApplyChanges(EntityManager manager)
		{
			int changedVertices = 0;
			foreach (var vertex in vertices)
			{
				if (vertex.ApplyChanges(manager)) changedVertices++;
			}

			int changedEdges = 0;
			foreach (var edge in edges)
			{
				if (edge.ApplyChanges(manager)) changedEdges++;
			};

			int changedTriangles = 0;
			foreach (var triangle in triangles)
			{
				if (triangle.ApplyChanges(manager)) changedTriangles++;
			};

			if (debugApply)
			{
				Debug.Log("Applied changes for "
				+ changedVertices + " Vertices, "
				+ changedEdges + " Edges and "
				+ changedTriangles + " Triangles");
			}
		}


		public override string ToString()
		{
			return "Mesh Part: \n"
			+ vertices.Count + " Vertices \n"
			+ edges.Count + " Edges \n"
			+ triangles.Count + " Triangles \n";
		}
		#endregion
	}
}