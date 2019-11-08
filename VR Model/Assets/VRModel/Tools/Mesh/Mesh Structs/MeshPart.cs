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

		/// <summary> Returns a MeshPart with all vertices and edges on the borders </summary>
		public MeshPart GetBorder()
		{
			MeshPart result = new MeshPart();
			Dictionary<int, MeshVertex> edgeVertices = new Dictionary<int, MeshVertex>();
			List<MeshEdge> borderEdges = new List<MeshEdge>();

			#region Gathering
			// Gather all edges and vertices on the border
			foreach (var edge in edges)
			{
				int counter = 0;
				foreach (var triangle in triangles)
				{
					if (triangle.ContainsEdge(edge) != TriangleSide.None)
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
						if (!edgeVertices.ContainsKey(vertex.vertexID))
						{
							edgeVertices.Add(vertex.vertexID, vertex);
						}
					}
				}
			}
			#endregion

			if (edgeVertices.Count == 0) return result;
			#region Sorting
			// Sort the edges into one consistent line
			// This is achieved by "wandering" along the edges. 
			// We start at one vertex, find an edge that has that vertex on one of its ends.
			// We add the vertex and the edge to the result.
			// We jump to the other side of the edge and remove the edge to prevent the algorithm from turning around
			List<MeshVertex> resultVertices = new List<MeshVertex>();
			int currentVertexID = edgeVertices.Keys.Min(); // The starting point of the loop
			resultVertices.Add(edgeVertices[currentVertexID]); // Add the first vertex to the result

			int timeOut = 0;
			// As long as there are vertices not yet analyzed, continue on

			while (edgeVertices.Count > 0 && timeOut < 10000)
			{
				timeOut++;
				bool found = false;
				for (int i = 0; i < borderEdges.Count; i++)
				{
					MeshEdge edge = borderEdges[i];

					if (edge.edgeHandle.vertexIDA == currentVertexID)
					{
						result.edges.Add(edge); // Add the edge to the result
						borderEdges.RemoveAt(i); // Remove the edge to prevent turning around

						// change the current VertexID to the opposite ID of the edge
						currentVertexID = edge.edgeHandle.vertexIDB;

						resultVertices.Add(edgeVertices[currentVertexID]);
						edgeVertices.Remove(currentVertexID);
						found = true;
						break;
					}
					else if (edge.edgeHandle.vertexIDB == currentVertexID)
					{
						result.edges.Add(edge); // Add the edge to the result
						borderEdges.RemoveAt(i); // Remove the edge to prevent turning around

						// change the current VertexID to the opposite ID of the edge
						currentVertexID = edge.edgeHandle.vertexIDA;

						resultVertices.Add(edgeVertices[currentVertexID]);
						edgeVertices.Remove(currentVertexID);
						found = true;
						break;
					}
				}

				// if we did not find an edge, we add the current vertex, and "hop" to the next vertex
				// This can happen when the ring is not continuous and the algorithm cant find an edge
				if (!found)
				{
					resultVertices.Add(edgeVertices[currentVertexID]);
					edgeVertices.Remove(currentVertexID);
					if (edgeVertices.Count != 0) currentVertexID = edgeVertices.Keys.First();
				}
			}

			if (resultVertices[0].vertexID == resultVertices[resultVertices.Count - 1].vertexID)
			{
				resultVertices.RemoveAt(resultVertices.Count - 1); // Remove last item as it should be the first;
				Debug.Log("Removed double");
			}

			result.vertices = resultVertices;
			#endregion
			return result;
		}
		#endregion

		#region Actions
		public void Extrude(MeshPart extrudePart)
		{
			List<VertexPair> pairsForBridge = Separate(extrudePart); // Separate the part
			MeshPart bridge = Bridge(pairsForBridge); // Create bridges between the separated part and the main mesh
			bridge.ApplyChanges(World.Active.EntityManager); // Apply the bridge entities
		}

		/// <summary> Separates the meshPart from the mesh at every vertex. Returns list of vertexpairs that represent the old and the new vertices </summary>
		public List<VertexPair> Separate(MeshPart separationPart)
		{
			Dictionary<int, int> vertexCounts = MeshController.GetVertexCounts();
			List<VertexPair> vertexPairs = new List<VertexPair>();

			// Create copies of the edges since they moved with the meshpart and we need some on the main mesh
			// We have to do this first as the edges will be edited later
			foreach (var edge in separationPart.edges)
			{
				EdgeHandleManager.CreateCopy(edge.edgeHandle);
			}

			// Remove the seperation vertices as they will remain on the old mesh
			foreach (var vertex in separationPart.vertices)
			{
				this.vertices.Remove(vertex);
			}

			List<MeshVertex> newVertices = new List<MeshVertex>();

			foreach (var vertex in separationPart.vertices)
			{
				int meshID = vertex.vertexHandleData.meshID;

				List<VertexAddress> newVertexAddresses = new List<VertexAddress>();

				#region Get New Indices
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

				// Copy vertexHandle
				VertexHandleData newVertexHandleData = VertexHandleManager.CreateCopy(vertex.vertexHandleData, newVertexAddresses);

				#region New Vertex
				MeshVertex newVertex = new MeshVertex(
					newVertexHandleData.entity,
					newVertexHandleData,
					newVertexAddresses,
					true
				);

				newVertices.Add(newVertex); // Cache the new vertices to prevent collection modification while iterating
				#endregion

				vertexPairs.Add(new VertexPair(vertex, newVertex));
			}

			this.vertices.AddRange(newVertices); // Add the new vertices to this meshPart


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

			Debug.Log(vertexPairs.Count);

			for (int i = 0; i < vertexPairs.Count; i++)
			{
				VertexPair thisVertexPair = vertexPairs[i];
				VertexPair nextVertexPair = (i == vertexPairs.Count - 1) ? vertexPairs[0] : vertexPairs[i + 1];

				Debug.Log(thisVertexPair.vertexA.vertexID + " - " + nextVertexPair.vertexA.vertexID);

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

			Debug.Log("Bridge Part: " + result.ToString());
			return result;
		}
		#endregion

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

			Debug.Log("Applied changes for "
			+ changedVertices + " Vertices, "
			+ changedEdges + " Edges and "
			+ changedTriangles + " Triangles");
		}


		public override string ToString()
		{
			return "Mesh Part: \n"
			+ vertices.Count + " Vertices \n"
			+ edges.Count + " Edges \n"
			+ triangles.Count + " Triangles \n";
		}
	}
}