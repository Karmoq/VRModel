using System.Collections.Generic;
using UnityEngine;
using KAR.VRModel.Core.Meshes.Handles;
using System.Linq;
using System.Collections;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.VRModel.Core.Meshes
{
	public class MeshController : MonoBehaviour
	{
		public ModelController modelController;
		private GameObject instanceObject => modelController?.instanceObject;
		public Mesh mesh => modelController.modelMesh.mesh; // The mesh that we can edit
		private MeshRenderer meshRenderer; // The Mesh Renderer of this submodel
		private MeshFilter meshFilter; // The Mesh filter of this submodel

		public int vertexCount => mesh != null ? mesh.vertexCount : -1;
		public int triangleCount => mesh != null ? (int)(mesh.triangles.Count() / 3) : -1;

		#region HandleManagers
		public VertexHandleManager vertexHandleManager; // Controlls all vertex handles on the mesh of the submodel
		public List<VertexHandleWithAddresses> vertices => modelController.modelMesh.vertices;
		public EdgeHandleManager edgeHandleManager; // Controls all edge handles on the mesh of the submodel
		public List<EdgeHandleData> edges => modelController.modelMesh.edges;
		public TriangleHandleManager triangleHandleManager; // Controls all triangle handles on the mesh of the submodel
		public List<TriangleHandleData> triangles => modelController.modelMesh.triangles;
		#endregion


		public int GetNewVertexID() => modelController.modelMesh.GetNewVertexID();
		public int GetNewEdgeID() => modelController.modelMesh.GetNewEdgeID();
		public int GetNewTriangleID() => modelController.modelMesh.GetNewTriangleID();


		#region Unity Functions
		public void OnDestroy()
		{
			indexedControllers.Remove(meshID);
		}
		#endregion

		#region Public Methods
		public int meshID => modelController.modelMesh.meshID;
		public Mesh GetMesh()
		{
			return mesh;
		}

		public void EnableRenderer(bool enable)
		{
			meshRenderer.enabled = enable;
		}

		public void DirtyMesh()
		{
			meshDirty = true;
		}

		[Button]
		public void RecalculateNormals()
		{
			mesh.RecalculateNormals();
		}
		#endregion

		#region MeshController Management4
		/// <summary> A dictionary for easy access to a meshcontroller with a meshID (meshID -> MeshController) </summary>
		private static Dictionary<int, MeshController> indexedControllers = new Dictionary<int, MeshController>();

		public static MeshController Create(ModelController modelController)
		{
			MeshController result = modelController.gameObject.AddComponent<MeshController>();
			result.modelController = modelController;
			return result;
		}

		public static void EnableRenderers(bool enable)
		{
			foreach (var entry in indexedControllers)
			{
				entry.Value.EnableRenderer(enable);
			}
		}

		public static MeshController GetMeshControllerFromMeshID(int meshID)
		{
			if (indexedControllers.ContainsKey(meshID))
			{
				return indexedControllers[meshID];
			}
			return null;
		}

		public static Dictionary<int, int> GetVertexCounts()
		{
			Dictionary<int, int> result = new Dictionary<int, int>();

			foreach (var entry in indexedControllers)
			{
				if (entry.Value.vertexCount == -1)
				{
					Debug.LogWarning("Warning! you are querying for vertexCounts of meshes that are not yet loaded!");
				}
				result.Add(entry.Value.meshID, entry.Value.vertexCount);
			}
			return result;
		}
		#endregion


		#region Load/Save
		#region Load
		public bool meshDirty = true; // Was the mesh edited (for checking if the mesh has to be saved)
		public void Load()
		{
			meshRenderer = instanceObject.GetComponent<MeshRenderer>();
			meshFilter = instanceObject.GetComponent<MeshFilter>();

			indexedControllers.Add(meshID, this);

			EnableRenderer(!VRModelConfig.singleton.disableMeshRenderers);

			StartCoroutine(LoadMesh());
		}

		public IEnumerator LoadMesh()
		{
			yield return null; // We wait one frame to allow the meshController transform to be properly initialized, so that we dont get offset localPositions for the vertices
			yield return StartCoroutine(LoadVertexHandles());
			yield return null;
			yield return StartCoroutine(LoadEdgeHandles());
			yield return null;
			yield return StartCoroutine(LoadTriangleHandles());
		}
		#endregion



		#region Handles
		#region Vertices
		private IEnumerator LoadVertexHandles()
		{
			if (vertexHandleManager == null)
			{
				vertexHandleManager = HandleManager.CreateManager<VertexHandleManager>(this);
			}
			yield return null; // wait for one frame
			vertexHandleManager.Enable();
		}
		#endregion

		#region Edges
		private IEnumerator LoadEdgeHandles()
		{
			if (edgeHandleManager == null)
			{
				edgeHandleManager = HandleManager.CreateManager<EdgeHandleManager>(this);
			}
			yield return null;
			edgeHandleManager.Enable();
		}
		#endregion

		#region Triangles
		private IEnumerator LoadTriangleHandles()
		{
			if (triangleHandleManager == null)
			{
				triangleHandleManager = HandleManager.CreateManager<TriangleHandleManager>(this);
			}
			yield return null;
			triangleHandleManager.Enable();
		}

		#endregion
		#endregion

		#region Save
		// Saves the mesh asset, returns the old meshID
		public int Save()
		{
			int meshID = this.meshID;
			if (!meshDirty) return meshID;


			return meshID;
		}
		#endregion
		#endregion

		#region Utility
		// public static Dictionary<int, int> GetMaxIndices()
		// {
		// 	EntityQuery vertexQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexData), typeof(VertexAddressBufferElement));

		// 	NativeArray<Entity> entityArray = vertexQuery.ToEntityArray(Allocator.TempJob);
		// 	for (int i = 0; i < entityArray.Length; i++)
		// 	{
		// 		Entity entity = entityArray[i];

		// 	}
		// 	entityArray.Dispose();
		// }


		#endregion



		#region Editor
#if UNITY_EDITOR
		public static void OnControlPanelGUI()
		{
			EditorGUILayout.LabelField("MeshController settings");
			using (new EditorGUI.IndentLevelScope())
			{
				using (new EditorGUI.IndentLevelScope())
				{
					using (new EditorGUI.IndentLevelScope())
					{
						foreach (var entry in indexedControllers)
						{
							EditorGUILayout.LabelField(entry.Value.name);
							using (new EditorGUI.IndentLevelScope())
							{
								Mesh mesh = entry.Value.mesh;
								EditorGUILayout.LabelField("" + mesh.GetInstanceID());
								EditorGUILayout.LabelField("" + entry.Key);
							}
						}
					}
				}
			}
		}
#endif


		#endregion
	}
}