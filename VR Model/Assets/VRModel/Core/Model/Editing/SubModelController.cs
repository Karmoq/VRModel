using KAR.VRModel.Core.Meshes;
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

		#endregion

		#region Controllers & Managers
		public MeshController meshController; // Controls all the edits done to the mesh

		#endregion

		#region Prefab States
		// This is a collection of states that should be tracked to prevent unwanted state changes in the prefab
		public bool meshRendererEnabled = true;


		#endregion

		/// <summary> Creates a new SubModelController from a gameObject </summary>
		public static SubModelController Create(ModelController controller, GameObject modelObject)
		{
			SubModelController result = new GameObject(modelObject.name + " - Controller").AddComponent<SubModelController>();
			result.model = controller.model;
			result.instanceObject = modelObject;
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
			meshController = MeshController.Create(this);
			meshController.Load();
		}

		public void Save()
		{
			meshController.EnableRenderer(meshRendererEnabled); // Reset the state of the meshrenderer
			meshController.Save();
		}
		#endregion

		#region Editing



		private static int _nextVertexID = 1;
		public static int GetNextVertexID() => _nextVertexID++;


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

				// TODO:Move this to meshcontroller
				// using (new EditorGUILayout.HorizontalScope()) // Mesh
				// {
				// 	if (GUILayout.Button(mesh.name))
				// 	{
				// 		EditorGUIUtility.PingObject(mesh);
				// 	}
				// 	if (GUILayout.Button("Select", GUILayout.MaxWidth(100)))
				// 	{
				// 		Selection.activeObject = mesh;
				// 	}
				// }
			}
		}

		public void OnControlPanelGUI()
		{
			using (new EditorGUI.IndentLevelScope())
			{

			}
		}
#endif
		#endregion
	}
}