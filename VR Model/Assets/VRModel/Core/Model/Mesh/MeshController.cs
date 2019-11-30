using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using KAR.VRModel.Core.Meshes.Handles;
using System.Linq;
using System;
using System.Collections;
using Sirenix.OdinInspector;
using System.IO;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.VRModel.Core.Meshes
{
	public class MeshController : MonoBehaviour
	{
		public SubModelController subModelController;
		private Model model => subModelController?.submodel?.model;
		private GameObject instanceObject => subModelController?.instanceObject;
		public Mesh mesh; // The mesh that we can edit

		private MeshRenderer meshRenderer; // The Mesh Renderer of this submodel
		private MeshFilter meshFilter; // The Mesh filter of this submodel

		public int vertexCount => mesh != null ? mesh.vertexCount : -1;
		public int triangleCount => mesh != null ? (int)(mesh.triangles.Count() / 3) : -1;

		#region HandleManagers
		public VertexHandleManager vertexHandleManager; // Controlls all vertex handles on the mesh of the submodel
		public EdgeHandleManager edgeHandleManager; // Controls all edge handles on the mesh of the submodel
		public TriangleHandleManager triangleHandleManager; // Controls all triangle handles on the mesh of the submodel
		#endregion

		#region Unity Functions
		private void Start()
		{
			meshRenderer = instanceObject.GetComponent<MeshRenderer>();
			meshFilter = instanceObject.GetComponent<MeshFilter>();
		}

		public void OnDestroy()
		{
			indexedControllers.Remove(meshID);
		}
		#endregion

		#region Public Methods
		public int meshID;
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



		#region MeshController Management
		private static Dictionary<int, MeshController> indexedControllers = new Dictionary<int, MeshController>();
		public static MeshController Create(SubModelController subModelController)
		{
			MeshController result = subModelController.gameObject.AddComponent<MeshController>();
			subModelController.meshController = result;
			result.subModelController = subModelController;
			result.meshRenderer = subModelController.instanceObject.GetComponent<MeshRenderer>();
			result.meshFilter = subModelController.instanceObject.GetComponent<MeshFilter>();
			result.mesh = result.meshFilter.sharedMesh;
			return result;
		}

		public static void EnableRenderers(bool enable)
		{
			foreach (var entry in indexedControllers)
			{
				entry.Value.EnableRenderer(enable);
			}
		}

		private static int AddToGlobalIndex(MeshController meshController)
		{
			int instanceID = meshController.mesh.GetInstanceID();
			indexedControllers.Add(instanceID, meshController);
			return instanceID;
		}

		public static MeshController GetMeshController(int index)
		{
			if (indexedControllers.ContainsKey(index))
			{
				return indexedControllers[index];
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
		private bool isExternalMesh; // If the mesh that this meshRenderer currently is referencing is an external mesh (not save internally in the "Meshes" folder)
		public bool meshDirty = true; // Was the mesh edited (for checking if the mesh has to be saved)
		public void Load()
		{
			isExternalMesh = !model.meshes.Contains(meshFilter.sharedMesh);

			if (isExternalMesh)
			{
				mesh = Mesh.Instantiate(meshFilter.sharedMesh);
				meshFilter.sharedMesh = mesh;
			}
			else
			{
				mesh = meshFilter.sharedMesh;
			}
			meshID = AddToGlobalIndex(this);

			subModelController.meshRendererEnabled = meshRenderer.enabled; // This is not optimal, this should happen in submodelcontroller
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

			string modelFolder = model.saveFolder + "Meshes/";

			if (!Directory.Exists(modelFolder)) Directory.CreateDirectory(modelFolder);

			if (isExternalMesh) // if the mesh we edited was external, we have to create a new asset for it
			{
				string assetName = modelFolder + mesh.name + ".mesh";
				assetName = assetName.Replace(':', '_');
				assetName = assetName.Replace("(Clone)", "");
				AssetDatabase.CreateAsset(mesh, assetName);
				model.meshes.Add(mesh);
				subModelController.submodel.mesh = mesh;
				meshID = mesh.GetInstanceID();
				subModelController.submodel.SetMeshID(meshID);
				AssetDatabase.SaveAssets();
			} // otherwise, AssetDatabase.SaveAssets should save the internal mesh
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