using System.Collections;
using System.IO;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Sirenix.OdinInspector;
using Unity.Collections;
using Unity.Entities;
using UnityEditor;
using UnityEngine;

namespace KAR.VRModel.Core
{
	[System.Serializable]
	public class SubModelController : MonoBehaviour
	{
		#region General Information
		public Model model; // The model this submodel belongs to
		public GameObject instanceObject; // The gameObject instance that this submodel is editing
		public MeshRenderer meshRenderer; // The Mesh Renderer of this submodel
		public MeshFilter meshFilter; // The Mesh filter of this submodel
		public Mesh mesh; // The mesh that we can edit
		public bool isExternalMesh; // If the mesh that this meshRenderer currently is referencing is an external mesh (not save internally in the "Meshes" folder)
		public bool editedMesh = true; // Was the mesh edited (for checking if the mesh has to be saved)
		#endregion

		#region Controllers & Managers
		public MeshController meshController; // Controls all the edits done to the mesh

		public VertexHandleManager vertexHandleManager; // Controlls all vertex handles on the mesh of the submodel
		public EdgeHandleManager edgeHandleManager; // Controls all edge handles on the mesh of the submodel
		public TriangleHandleManager triangleHandleManager; // Controls all triangle handles on the mesh of the submodel
		#endregion

		#region Prefab States
		// This is a collection of states that should be tracked to prevent unwanted state changes in the prefab
		private bool meshRendererEnabled = true;


		#endregion

		/// <summary> Creates a new SubModelController from a gameObject </summary>
		public static SubModelController Create(ModelController controller, GameObject modelObject)
		{
			SubModelController result = new GameObject(modelObject.name + " - Controller").AddComponent<SubModelController>();
			result.model = controller.model;
			result.instanceObject = modelObject;
			result.meshRenderer = modelObject.GetComponent<MeshRenderer>();
			result.meshFilter = modelObject.GetComponent<MeshFilter>();
			return result;
		}

		public void Update()
		{
			transform.position = instanceObject.transform.position;
			transform.rotation = instanceObject.transform.rotation;
			transform.localScale = instanceObject.transform.localScale;
		}

		#region Load & Save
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
			meshController = MeshController.Create(this);

			meshRendererEnabled = meshRenderer.enabled; // Save the state before changing it (gets reset in Save())
			meshRenderer.enabled = false;

			LoadVertices();

			StartCoroutine(LoadVertexHandles());
			StartCoroutine(LoadEdgeHandles());
			StartCoroutine(LoadTriangleHandles());
		}

		public void Save()
		{
			meshRenderer.enabled = meshRendererEnabled; // Reset the state of the meshrenderer
			if (editedMesh)
			{
				SaveMesh();
			}
		}

		public void SaveMesh()
		{
			string modelFolder = model.saveFolder + "Meshes/";

			if (!Directory.Exists(modelFolder)) Directory.CreateDirectory(modelFolder);

			if (isExternalMesh) // if the mesh we edited was external, we have to create a new asset for it
			{
				AssetDatabase.CreateAsset(mesh, modelFolder + mesh.name + ".mesh");
				model.meshes.Add(mesh);
				AssetDatabase.SaveAssets();
			} // otherwise, AssetDatabase.SaveAssets should save the internal mesh
		}
		#endregion

		#region Editing

		private void LoadVertices()
		{
			EntityManager manager = World.Active.EntityManager;

			Entity prefabEntity = manager.CreateEntity();
			manager.AddComponentData<VertexData>(prefabEntity, new VertexData());

			Vector3[] vertices = mesh.vertices;

			NativeArray<Entity> entities = new NativeArray<Entity>(vertices.Length, Allocator.Temp);
			manager.Instantiate(prefabEntity, entities);
			for (int i = 0; i < vertices.Length; i++)
			{
				Entity entity = entities[i];

				manager.SetComponentData<VertexData>(entity, new VertexData()
				{
					address = new VertexAddress(meshController.meshID, i),
					globalPosition = transform.localToWorldMatrix.MultiplyPoint(vertices[i])
				});
			}
			entities.Dispose();
			Debug.Log("Loaded Vertices for " + meshController.meshID);
		}

		#region Handles
		#region Vertices
		private IEnumerator LoadVertexHandles()
		{
			if (vertexHandleManager == null)
			{
				vertexHandleManager = HandleManager.Create<VertexHandleManager>(this);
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
				edgeHandleManager = HandleManager.Create<EdgeHandleManager>(this);
			}
			yield return null;
			edgeHandleManager.Enable();
		}

		#region Triangles
		private IEnumerator LoadTriangleHandles()
		{
			if (triangleHandleManager == null)
			{
				triangleHandleManager = HandleManager.Create<TriangleHandleManager>(this);
			}
			yield return null;
			triangleHandleManager.Enable();
		}

		#endregion
		#endregion

		#endregion

		#region Other
		[Button]
		public void RecalculateNormals()
		{
			mesh.RecalculateNormals();
		}
		#endregion
		#endregion



		#region Editor
#if UNITY_EDITOR
		public void OnInspectorGUI()
		{
			EditorGUILayout.LabelField(instanceObject.name);
			using (new EditorGUI.IndentLevelScope())
			{
				using (new EditorGUILayout.HorizontalScope()) // Game Object
				{
					if (GUILayout.Button(instanceObject.name))
					{
						Selection.activeObject = instanceObject;
					}
				}

				using (new EditorGUILayout.HorizontalScope()) // Mesh
				{
					if (GUILayout.Button(mesh.name))
					{
						EditorGUIUtility.PingObject(mesh);
					}
					if (GUILayout.Button("Select", GUILayout.MaxWidth(100)))
					{
						Selection.activeObject = mesh;
					}
				}
			}
		}

		public bool showManagers = false;
		public void OnControlPanelGUI()
		{
			using (new EditorGUI.IndentLevelScope())
			{
				showManagers = EditorGUILayout.Foldout(showManagers, "Managers");
				if (showManagers)
				{
					vertexHandleManager.OnControlPanelUI();
				}
			}
		}
#endif
		#endregion
	}
}