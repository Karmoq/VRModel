using System.Collections;
using System.Collections.Generic;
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
					if (edge.edgeHandle.vertexIDA == vertex.vertexData.vertexID
					|| edge.edgeHandle.vertexIDB == vertex.vertexData.vertexID)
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
					result.edges.Add(edge);

					foreach (var vertex in GetVertices(edge))
					{
						if (!edgeVertices.ContainsKey(vertex.vertexID))
						{
							edgeVertices.Add(vertex.vertexID, vertex);
						}
					}
				}
			}
			result.vertices.AddRange(edgeVertices.Values);
			return result;
		}
		#endregion

		#region Actions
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
				int meshID = vertex.vertexData.meshID;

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
				VertexHandleData newVertexHandleData = VertexHandleManager.CreateCopy(vertex.vertexData, newVertexAddresses);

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
		public void Bridge(List<VertexPair> vertexPairs)
		{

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