using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.HistorySystem;
using Sirenix.OdinInspector;
using Unity.Entities;
using UnityEditor;
using UnityEngine;


namespace KAR.VRModel.Core
{
	/// <summary>
	/// A VRModel asset that is defined by its mesh, independent of a VRModel
	/// </summary>
	public class Model : ScriptableObject
	{
		public Mesh mesh;
		public int meshID => mesh.GetInstanceID();
		public List<Material> materials = new List<Material>();
		public History history;
		public bool imported = false;

		#region Static
		public static Model Create(MeshRenderer meshRenderer, bool importImmediately = false)
		{
			Model result = Model.CreateInstance<Model>();
			string name = meshRenderer.name;
			name = name.Replace('.', '_');
			AssetDatabase.CreateAsset(result, $"{VRModelConfig.singleton.workspaceFolder}{meshRenderer.name}.asset");

			MeshFilter meshFilter = meshRenderer.GetComponent<MeshFilter>();
			if (!meshFilter.sharedMesh.isReadable)
			{
				result.mesh = KAR.Utility.Meshes.MeshUtility.CopyMesh(meshFilter.sharedMesh);
				AssetDatabase.AddObjectToAsset(result.mesh, result);
			}
			else
			{
				result.mesh = meshFilter.sharedMesh;
			}

			result.materials.AddRange(meshRenderer.sharedMaterials);

			result.history = History.CreateInstance<History>();
			AssetDatabase.AddObjectToAsset(result.history, result);

			if (importImmediately)
			{
				result.Import();
			}
			meshFilter.mesh = result.mesh;
			SceneChangeUtility.SetDirty(meshRenderer.gameObject);
			return result;
		}

		#endregion

		public List<VertexHandleWithAddresses> vertices = new List<VertexHandleWithAddresses>();
		public List<EdgeHandleData> edges = new List<EdgeHandleData>();
		public List<TriangleHandleData> triangles = new List<TriangleHandleData>();


		#region HandleIDs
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
		#endregion


		#region Import
		[Button]
		public void Import()
		{
			if (mesh == null || imported) return;

			ExtractMesh();

			ImportVertices();
			ImportEdges();
			ImportTriangles();

			imported = true;
		}

		private void ExtractMesh()
		{
			if (AssetDatabase.GetAssetPath(mesh) != AssetDatabase.GetAssetPath(this))
			{
				mesh = KAR.Utility.Meshes.MeshUtility.CopyMesh(mesh);
				AssetDatabase.AddObjectToAsset(mesh, this);
			}
		}

		private void ImportVertices()
		{
			Vector3[] positions = mesh.vertices;
			Vector2[] uvs = mesh.uv;
			Vector2[] uvs2 = mesh.uv2;
			Vector3[] normals = mesh.normals;
			Vector4[] tangents = mesh.tangents;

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
					Vector2 uv = uvs.Length > index ? uvs[index] : Vector2.zero;
					Vector2 uv2 = uvs2.Length > index ? uvs2[index] : Vector2.zero;
					Vector3 normal = normals.Length > index ? normals[index] : Vector3.zero;
					Vector4 tangent = tangents.Length > index ? tangents[index] : Vector4.zero;

					addresses.Add(new VertexAddress(meshID, index, uv, uv2, normal, tangent));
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


		#region Utility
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

		[Button]
		public void RecalculateNormals() => mesh.RecalculateNormals();

		[Button]
		public void RecalculateTangents() => mesh.RecalculateTangents();

		[Button]
		public void RecalculateBounds() => mesh.RecalculateBounds();
		#endregion
	}
}