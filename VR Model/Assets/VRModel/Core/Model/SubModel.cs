using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEditor;
using UnityEngine;

namespace KAR.VRModel.Core
{
	[CreateAssetMenu(menuName = "VRModel/Submodel")]
	public class SubModel : ScriptableObject
	{
		public Model model;
		public GameObject gameObject;
		public bool isExternalMesh { get; private set; }
		public Mesh mesh;
		public int meshID => mesh.GetInstanceID();

		private EntityManager manager => World.Active.EntityManager;

		[SerializeField] private int nextVertexID = 0;
		public int GetNewVertexID()
		{
			return nextVertexID++;
		}

		[SerializeField] private int nextEdgeID = 0;
		public int GetNewEdgeID()
		{
			return nextEdgeID++;
		}

		[SerializeField] private int nextTriangleID = 0;
		public int GetNewTriangleID()
		{
			return nextTriangleID++;
		}

		// These lists are only used for saving, they do not represent runtime data!
		public List<VertexHandleWithAddresses> vertices = new List<VertexHandleWithAddresses>();
		public List<EdgeHandleData> edges = new List<EdgeHandleData>();
		public List<TriangleHandleData> triangles = new List<TriangleHandleData>();

		#region Import
		public static SubModel Import(GameObject gameObject, Model model, bool createNewMeshAsset = true)
		{
			var watch = new Stopwatch();
			watch.Start();
			SubModel result = SubModel.CreateInstance<SubModel>();
			result.model = model;

			result.gameObject = gameObject;

			Mesh mesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
			int meshID = mesh.GetInstanceID();
			if (AssetDatabase.IsSubAsset(mesh.GetInstanceID()))
			{
				// Check if this is an imported asset, if yes, we have to create a new one
			}

			if (createNewMeshAsset) // Determine if we create a new Mesh Asset or overwrite the old one
			{
				mesh = KAR.Utility.Meshes.MeshUtility.CopyMesh(mesh);

				// Get/Create the folder that the mesh should be stored in
				string meshFolder = model.saveFolder + "Meshes/";
				if (!Directory.Exists(meshFolder)) Directory.CreateDirectory(meshFolder);

				// Create the asset name
				string assetName = meshFolder + mesh.name + ".mesh";
				assetName = assetName.Replace(':', '_');
				assetName = assetName.Replace("(Clone)", "");

				// Create the asset
				AssetDatabase.CreateAsset(mesh, assetName);
				result.SetMeshID(meshID);
				result.isExternalMesh = false;
				result.name = mesh.name.Replace("(Clone)", "");
				AssetDatabase.SaveAssets();
			}
			result.mesh = mesh;
			gameObject.GetComponent<MeshFilter>().sharedMesh = result.mesh;

			result.isExternalMesh = true;

			result.ImportVertices();
			result.ImportEdges();
			result.ImportTriangles();

			AssetDatabase.AddObjectToAsset(result, model);
			UnityEngine.Debug.Log($"Imported mesh of {gameObject.name} in {watch.ElapsedMilliseconds} milliseconds");
			return result;
		}

		private void ImportVertices()
		{
			Vector3[] positions = mesh.vertices;

			#region Pregrouping
			Dictionary<Vector3, List<int>> vertexGroups = new Dictionary<Vector3, List<int>>();
			for (int i = 0; i < positions.Length; i++)
			{
				Vector3 position = positions[i];
				if (vertexGroups.ContainsKey(position))
				{
					vertexGroups[position].Add(i);
				}
				else
				{
					vertexGroups.Add(position, new List<int> { i });
				}
			}
			#endregion

			foreach (var group in vertexGroups)
			{
				VertexHandleData vertexHandleData = new VertexHandleData
				{
					entity = Entity.Null,
					vertexID = new VertexID(meshID, GetNewVertexID()),
					globalPosition = group.Key,
					dirty = true
				};

				List<VertexAddress> addresses = new List<VertexAddress>();
				foreach (var index in group.Value)
				{
					addresses.Add(new VertexAddress(meshID, index));
				}
				var vertexWithAddresses = new VertexHandleWithAddresses(
					vertexHandleData,
					addresses
				);

				vertices.Add(vertexWithAddresses);
			}
		}

		private void ImportEdges()
		{
			Vector3[] vertices = mesh.vertices;
			int[] triangles = mesh.triangles;

			List<Edge> edges = new List<Edge>();
			#region Preparation
			for (int i = 0; i < triangles.Length; i += 3)
			{
				VertexAddress addressA = new VertexAddress(meshID, triangles[i]);
				VertexAddress addressB = new VertexAddress(meshID, triangles[i + 1]);
				VertexAddress addressC = new VertexAddress(meshID, triangles[i + 2]);

				VertexID vertexA = GetVertexIDFromVertexAddress(addressA);
				VertexID vertexB = GetVertexIDFromVertexAddress(addressB);
				VertexID vertexC = GetVertexIDFromVertexAddress(addressC);

				Edge edgeA = new Edge(vertexA, vertexB);
				Edge edgeB = new Edge(vertexB, vertexC);
				Edge edgeC = new Edge(vertexC, vertexA);

				bool createEdgeA = true;
				bool createEdgeB = true;
				bool createEdgeC = true;

				// Check for duplicates
				foreach (var edge in edges)
				{
					if (edge.Equals(edgeA)) createEdgeA = false;
					if (edge.Equals(edgeB)) createEdgeB = false;
					if (edge.Equals(edgeC)) createEdgeC = false;
					if (!createEdgeA && !createEdgeB && !createEdgeC)
					{
						break;
					}
				}

				if (createEdgeA) edges.Add(edgeA);
				if (createEdgeB) edges.Add(edgeB);
				if (createEdgeC) edges.Add(edgeC);

			}
			#endregion

			#region Entity Creation
			for (int i = 0; i < edges.Count; i++)
			{
				Edge edge = edges[i];
				EdgeHandleData newEdgeHandle = new EdgeHandleData()
				{
					meshID = meshID,
					edgeID = GetNewEdgeID(),
					dirty = true,
					entity = Entity.Null,
					vertexIDA = edge.vertexA,
					vertexIDB = edge.vertexB,
				};
				this.edges.Add(newEdgeHandle);
			}
			#endregion
		}

		private struct Edge
		{
			public VertexID vertexA;
			public VertexID vertexB;

			public Edge(VertexID vertexA, VertexID vertexB)
			{
				this.vertexA = vertexA;
				this.vertexB = vertexB;
			}

			public bool Equals(Edge other)
			{
				return (vertexA == other.vertexA && vertexB == other.vertexB)
				|| (vertexA == other.vertexB && vertexB == other.vertexA);
			}
		}

		private void ImportTriangles()
		{
			Vector3[] vertices = mesh.vertices;
			int[] triangles = mesh.triangles;

			for (int i = 0; i < triangles.Length; i += 3)
			{
				int entityIndex = (int)(i / 3);

				VertexAddress addressA = new VertexAddress(meshID, triangles[i]);
				VertexAddress addressB = new VertexAddress(meshID, triangles[i + 1]);
				VertexAddress addressC = new VertexAddress(meshID, triangles[i + 2]);

				VertexID vertexA = GetVertexIDFromVertexAddress(addressA);
				VertexID vertexB = GetVertexIDFromVertexAddress(addressB);
				VertexID vertexC = GetVertexIDFromVertexAddress(addressC);

				TriangleHandleData triangleHandle = new TriangleHandleData()
				{
					entity = Entity.Null,
					triangleID = GetNewTriangleID(),
					positionsDirty = true,
					indicesDirty = true,
					meshID = meshID,
					vertexIDA = vertexA,
					vertexIndexA = addressA.vertexIndex,
					vertexIDB = vertexB,
					vertexIndexB = addressB.vertexIndex,
					vertexIDC = vertexC,
					vertexIndexC = addressC.vertexIndex
				};
				this.triangles.Add(triangleHandle);
			}
		}
		#endregion

		/// <summary> Returns the vertexID of the vertexAddress, local only </summary>
		private VertexID GetVertexIDFromVertexAddress(VertexAddress vertexAddress)
		{
			foreach (var vertex in vertices)
			{
				// We dont have to check for the meshID as it should not be different
				foreach (var address in vertex.addresses)
				{
					if (address.vertexIndex == vertexAddress.vertexIndex)
					{
						return vertex.vertexHandleData.vertexID;
					}
				}
			}
			return VertexID.Null;
		}

		public void SetMeshID(int newMeshID)
		{
			for (int a = 0; a < vertices.Count; a++)
			{
				VertexHandleWithAddresses vertex = vertices[a];
				vertex.vertexHandleData.vertexID.meshID = newMeshID;
				vertices[a] = vertex;
			}

			for (int b = 0; b < edges.Count; b++)
			{
				EdgeHandleData edge = edges[b];
				edge.meshID = newMeshID;
				edge.vertexIDA.meshID = newMeshID;
				edge.vertexIDB.meshID = newMeshID;
				edges[b] = edge;
			}

			for (int c = 0; c < triangles.Count; c++)
			{
				TriangleHandleData triangle = triangles[c];
				triangle.meshID = newMeshID;
				triangle.vertexIDA.meshID = newMeshID;
				triangle.vertexIDB.meshID = newMeshID;
				triangle.vertexIDC.meshID = newMeshID;
				triangles[c] = triangle;
			}
		}
	}
}