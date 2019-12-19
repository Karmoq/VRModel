using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEngine;
using static KAR.VRModel.Tools.Meshes.MeshUtility;

namespace KAR.VRModel.Tools.Meshes
{
	/// <summary> 
	/// This is a class that represents a collection of vertices, edges and triangles.
	/// It has some Utility functions that allow easier access to collective data
	/// For differentiation between vertices, edges and triangles that belong to this meshpart and those who are not the words "local" and "global" are used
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
		public List<MeshVertex> GetLocalVertices(params MeshEdge[] edges)
		{
			List<MeshVertex> result = new List<MeshVertex>();
			foreach (var edge in edges)
			{
				foreach (var vertex in vertices)
				{
					if (edge.edgeHandle.vertexIDA == vertex.vertexHandle.vertexID
					|| edge.edgeHandle.vertexIDB == vertex.vertexHandle.vertexID)
					{
						result.Add(vertex);
					}
				}
			}
			return result;
		}


		#region Get Triangles
		/// <summary> Gets all local triangles that is adjacent to one of the edges </summary>
		public Dictionary<MeshTriangle, TriangleSide> GetLocalTriangles(params MeshEdge[] edges)
		{
			Dictionary<MeshTriangle, TriangleSide> result = new Dictionary<MeshTriangle, TriangleSide>();
			foreach (var triangle in triangles)
			{
				foreach (var edge in edges)
				{
					TriangleSide side = triangle.GetSide(edge);
					if (side != TriangleSide.None)
					{
						result.Add(triangle, side);
						break;
					}
				}
			}
			return result;
		}

		/// <summary> Gets all global triangles that is adjacent to one of the edges </summary>
		public Dictionary<MeshTriangle, TriangleSide> GetGlobalTriangles(params MeshEdge[] edges)
		{
			Dictionary<MeshTriangle, TriangleSide> result = new Dictionary<MeshTriangle, TriangleSide>();
			foreach (var triangle in MeshTriangle.GetAll())
			{
				foreach (var edge in edges)
				{
					TriangleSide side = triangle.GetSide(edge);
					if (side != TriangleSide.None)
					{
						result.Add(triangle, side);
						break;
					}
				}
			}
			return result;
		}

		/// <summary> Returns the first local triangle found where one of its edges is edge </summary>
		public MeshTriangle GetLocalTriangle(MeshEdge edge)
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


		/// <summary> Returns a MeshPart with all vertices and edges on the borders </summary>
		public MeshPart GetBorder()
		{
			MeshPart result = new MeshPart();
			Dictionary<VertexID, MeshVertex> borderVertices = new Dictionary<VertexID, MeshVertex>();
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

					foreach (var vertex in GetLocalVertices(edge))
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
			MeshTriangle triangleOfEdge = GetLocalTriangles(firstEdge).First().Key;

			// Get the exact side of the triangle to check for the edge direction
			TriangleSide side = triangleOfEdge.GetSide(firstEdge);
			// Gets used to determine the search direction of the while loop
			bool clockWise = (side == TriangleSide.AB || side == TriangleSide.BC || side == TriangleSide.CA);

			// Get the very first vertexID to add the first vertex to the results
			VertexID currentVertexID = clockWise ? firstEdge.edgeHandle.vertexIDA : firstEdge.edgeHandle.vertexIDB;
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
					MeshTriangle triangleOfNewEdge = GetLocalTriangles(newEdge).First().Key;

					// Get the exact side of the triangle to check for the edge direction
					TriangleSide newEdgeSide = triangleOfNewEdge.GetSide(newEdge);
					// Gets used to determine the search direction of the while loop
					clockWise = (newEdgeSide == TriangleSide.AB || newEdgeSide == TriangleSide.BC || newEdgeSide == TriangleSide.CA);

					// Get the very first vertexID to add the first vertex to the results
					currentVertexID = clockWise ? newEdge.edgeHandle.vertexIDA : newEdge.edgeHandle.vertexIDB;
					resultVertices.Add(borderVertices[currentVertexID]);
					borderVertices.Remove(currentVertexID);
					#endregion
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
		#region Extrude
		public void Extrude(MeshPart extrudePart)
		{
			List<VertexPair> pairsForBridge = Separate(extrudePart); // Separate the part

			MeshPart bridge = Bridge(pairsForBridge); // Create bridges between the separated part and the main mesh

			bridge.ApplyChanges(World.DefaultGameObjectInjectionWorld.EntityManager); // Apply the bridge entities
		}
		#endregion

		#region Separate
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

			List<VertexHandleWithAddresses> cache = new List<VertexHandleWithAddresses>();
			foreach (var vertex in separationPart.vertices)
			{
				int meshID = vertex.vertexHandle.meshID;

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

				cache.Add(new VertexHandleWithAddresses(vertex.vertexHandle, newVertexAddresses));
			}

			this.vertices.AddRange(newVertices); // Add the new vertices to this meshPart

			// Create all the new VertexHandles
			var newVertexHandles = VertexHandleManager.CreateCopy(cache.ToArray());
			for (int i = 0; i < newVertexHandles.Count; i++)
			{
				VertexHandleWithAddresses entry = newVertexHandles[i];

				#region New Vertex
				MeshVertex newVertex = new MeshVertex(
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
			MeshUpdateSystem.SetMeshesDirty(separationPart.GetMeshIDs());
			return vertexPairs;
		}
		#endregion

		#region Bridge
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
					thisVertexPair.vertexA.vertexHandle,
					thisVertexPair.vertexB.vertexHandle
				);
				result.edges.Add(new MeshEdge(straightEdgeHandle, true));

				EdgeHandleData diagonalEdgeHandle = EdgeHandleManager.Create(
					thisVertexPair.vertexA.vertexHandle,
					nextVertexPair.vertexB.vertexHandle
				);
				result.edges.Add(new MeshEdge(diagonalEdgeHandle, true));
				#endregion


				#region Triangles
				TriangleHandleData firstTriangle = TriangleHandleManager.Create(
					thisVertexPair.vertexA.vertexHandle,
					nextVertexPair.vertexB.vertexHandle,
					thisVertexPair.vertexB.vertexHandle
				);
				result.triangles.Add(new MeshTriangle(firstTriangle, true));

				TriangleHandleData secondTriangle = TriangleHandleManager.Create(
					thisVertexPair.vertexA.vertexHandle,
					nextVertexPair.vertexA.vertexHandle,
					nextVertexPair.vertexB.vertexHandle
				);
				result.triangles.Add(new MeshTriangle(secondTriangle, true));
				#endregion
			}

			// Debug.Log("Bridge Part: " + result.ToString());
			return result;
		}
		#endregion

		#region Cut
		/// <summary> Cuts the mesh at the cutEdges. Gets edges from the edgecastHits and newly created ones. Gets all triangles from global </summary>
		public void Cut(List<EdgecastHit> edgecastHits)
		{
			Dictionary<int, int> vertexCounts = MeshController.GetVertexCounts(); // Get vertex counts to allow vertex creation

			edges = new List<MeshEdge>();

			foreach (var edgeHit in edgecastHits)
			{
				int meshID = edgeHit.edgeHandle.meshID; // Get the meshID
				MeshEdge edge = new MeshEdge(edgeHit.edgeHandle, true); // Create a new MeshEdge
				edges.Add(edge); // Add the new meshEdge to the local list

				MeshVertex newVertex = new MeshVertex(edgeHit.hitInfo.Position, meshID, vertexCounts[meshID]); // Create a new MeshVertex add the hit position
				vertices.Add(newVertex); // Add the vertex to the local list
				vertexCounts[meshID] += 1; // Increment the vertexCount locally for the creation of the next for loop iteration

				SplitEdge(edge, newVertex); // Split the edge with the
				ApplyChanges(World.DefaultGameObjectInjectionWorld.EntityManager); // Apply the split changes, as we are changing data that we need in the next iteration

				MeshUpdateSystem.SetMeshesDirty(meshID);
			}

		}

		/// <summary> Splits an edge in two at point splitVertex. Edits data of meshpart </summary>
		private void SplitEdge(MeshEdge edge, MeshVertex splitVertex)
		{
			Dictionary<MeshTriangle, TriangleSide> trianglesWithSides = GetGlobalTriangles(edge);

			MeshEdge newEdge = new MeshEdge(EdgeHandleManager.CreateCopy(edge.edgeHandle));

			edge.edgeHandle.vertexIDB = splitVertex.vertexID;
			edge.edgeHandle.positionB = splitVertex.vertexHandle.globalPosition;
			edge.dirty = true;

			newEdge.edgeHandle.vertexIDA = splitVertex.vertexID;
			newEdge.edgeHandle.positionA = splitVertex.vertexHandle.globalPosition;
			newEdge.dirty = true;

			foreach (var entry in trianglesWithSides)
			{
				MeshTriangle newTriangle = new MeshTriangle(TriangleHandleManager.CreateCopy(entry.Key.triangleHandle)); // Create a copy of the triangle
				MeshEdge splitEdge = new MeshEdge(EdgeHandleManager.CreateEmpty(newTriangle.triangleHandle.meshID), true); // Create a new Edge between the triangles
				splitEdge.edgeHandle.positionA = splitVertex.vertexHandle.globalPosition;
				splitEdge.edgeHandle.vertexIDA = splitVertex.vertexID;

				if (entry.Value == TriangleSide.AB || entry.Value == TriangleSide.BA)
				{
					entry.Key.ReplaceVertex(1, splitVertex); // ABC => AsC
					newTriangle.ReplaceVertex(0, splitVertex); // ABC => sBC
					splitEdge.edgeHandle.positionB = entry.Key.triangleHandle.positionC;
					splitEdge.edgeHandle.vertexIDB = entry.Key.triangleHandle.vertexIDC;
				}
				else if (entry.Value == TriangleSide.BC || entry.Value == TriangleSide.CB)
				{
					entry.Key.ReplaceVertex(2, splitVertex); // ABC => ABs
					newTriangle.ReplaceVertex(1, splitVertex); // ABC => AsC
					splitEdge.edgeHandle.positionB = entry.Key.triangleHandle.positionA;
					splitEdge.edgeHandle.vertexIDB = entry.Key.triangleHandle.vertexIDA;
				}
				else if (entry.Value == TriangleSide.CA || entry.Value == TriangleSide.AC)
				{
					entry.Key.ReplaceVertex(2, splitVertex); // ABC => ABs
					newTriangle.ReplaceVertex(0, splitVertex); // ABC => sBC
					splitEdge.edgeHandle.positionB = entry.Key.triangleHandle.positionB;
					splitEdge.edgeHandle.vertexIDB = entry.Key.triangleHandle.vertexIDB;
				}
				else
				{
					Debug.LogWarning("We should not get here, we did not find the edge!!!");
				}
				this.edges.Add(splitEdge);
				this.triangles.Add(entry.Key);
				this.triangles.Add(newTriangle);

				splitEdge.ApplyChanges(manager);
				newTriangle.ApplyChanges(manager);
				entry.Key.ApplyChanges(manager);
			}

			this.edges.Add(newEdge);
			newEdge.ApplyChanges(manager);
		}
		#endregion
		#endregion

		public void ApplyChanges(EntityManager manager, bool debug = false)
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

			if (debug)
			{
				Debug.Log("Applied changes for "
				+ changedVertices + " Vertices, "
				+ changedEdges + " Edges and "
				+ changedTriangles + " Triangles");
			}
		}

		public List<int> GetMeshIDs()
		{
			List<int> result = new List<int>();
			foreach (var vertex in vertices)
			{
				if (!result.Contains(vertex.vertexHandle.meshID))
				{
					result.Add(vertex.vertexHandle.meshID);
				}
			}
			foreach (var edge in edges)
			{
				if (!result.Contains(edge.edgeHandle.meshID))
				{
					result.Add(edge.edgeHandle.meshID);
				}
			}
			foreach (var triangle in triangles)
			{
				if (!result.Contains(triangle.triangleHandle.meshID))
				{
					result.Add(triangle.triangleHandle.meshID);
				}
			}
			return result;
		}

		#region Debug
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