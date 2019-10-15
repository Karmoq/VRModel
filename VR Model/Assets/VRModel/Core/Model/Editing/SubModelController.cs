using System.Collections;
using System.Collections.Generic;
using System.IO;
using KAR.VRModel.Core.Meshes.Edges;
using KAR.VRModel.Core.Meshes.Vertices;
using Sirenix.OdinInspector;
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

		#region Controllers & Managers;
		public MeshController meshController; // Controls all the edits done to the mesh
		public VertexManager vertexManager; // Controlls all vertices on the mesh of the submodel
		public EdgeManager edgeManager;
		#endregion

		/// <summary> Creates a new SubModelController from a gameObject </summary>
		public static SubModelController Create(ModelController controller, GameObject modelObject)
		{
			SubModelController result = new GameObject(modelObject.name + " - Controller").AddComponent<SubModelController>();
			result.model = controller.model;
			result.instanceObject = modelObject;
			result.meshRenderer = modelObject.GetComponent<MeshRenderer>();
			result.meshFilter = modelObject.GetComponent<MeshFilter>();

			#region MeshController
			result.meshController = result.gameObject.AddComponent<MeshController>(); // Add a new MeshController
			result.meshController.subModelController = result; // Add the reference to the submodelcontroller
#if ECS
			result.meshController.meshIndex = MeshController.AddMeshController(result.meshController); // Add the MeshController to its static dictionary
#endif
			#endregion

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

			StartCoroutine(LoadVertices());
			StartCoroutine(LoadEdges());
		}

		public void Save()
		{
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
			} // otherwise, AssetDatabase.SaveAssets should save the internal mesh
		}
		#endregion

		#region Editing
		#region Vertices
		private IEnumerator LoadVertices()
		{
			if (vertexManager == null)
			{
				vertexManager = VertexManager.Create(this);
			}
			yield return null; // wait for one frame
			vertexManager.Enable();
		}

		// TODO: Not very performant!
		/// <summary> Gets called when one of the vertex controllers was moved</summary>
		public void OnVertexEdit(VertexController controller)
		{
			List<Vector3> vertices = new List<Vector3>();
			mesh.GetVertices(vertices);

			foreach (int index in controller.indices)
			{
				vertices[index] = controller.GetLocalPosition(); // Apply the edit of the vertexController to the mesh
				Debug.Log("SetVertex at " + index);
			}
			mesh.SetVertices(vertices);
			editedMesh = true;
		}
		#endregion

		#region Edges
		private IEnumerator LoadEdges()
		{
			if (edgeManager == null)
			{
				edgeManager = EdgeManager.Create(this);
			}
			yield return null;
			edgeManager.Enable();
		}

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
					vertexManager.OnControlPanelUI();
				}
			}
		}
#endif
		#endregion
	}
}