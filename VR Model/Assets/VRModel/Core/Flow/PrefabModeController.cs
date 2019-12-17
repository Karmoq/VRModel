#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace KAR.VRModel.Core
{
	[System.Serializable]
	public class PrefabModeController : ModeController
	{
		#region Singleton
		private static PrefabModeController _singleton;
		public static PrefabModeController singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<PrefabModeController>();
				return _singleton;
			}
		}
		#endregion

		public GameObject prefab;
		public GameObject prefabInstance;
		public Vector3 prefabSpawnPosition;

		public List<Model> models = new List<Model>();
		public List<ModelController> modelControllers = new List<ModelController>();


		#region Flow
		/// <summary> Launches the prefab mode from outside playmode </summary>
		public static void Launch(GameObject prefab)
		{
			SceneAsset prefabSceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(VRModelConfig.singleton.prefabScenePath);
			if (prefabSceneAsset == null)
			{
				Debug.LogError($"Prefab Scene Asset not found");
				return;
			}
			OpenScene(prefabSceneAsset); // Open the prefab scene set in the config file

			if (PrefabModeController.singleton == null) // Guarantee the prefab mode controller
			{
				new GameObject().AddComponent<PrefabModeController>().name = "VR Model Prefab Controller";
			}
			PrefabModeController.singleton.prefab = prefab; // Set the prefab to be edited

			EditorApplication.isPlaying = true;
		}

		/// <summary> Loads the model from the modelfield </summary>
		private void Start()
		{
			prefabInstance = GameObject.Instantiate(prefab);

			foreach (var meshRenderer in prefabInstance.GetComponentsInChildren<MeshRenderer>())
			{
				MeshFilter meshFilter = meshRenderer.GetComponent<MeshFilter>();
				if (meshFilter != null)
				{
					Model model = WorkspaceController.GetModelMesh(meshRenderer);
					ModelController modelController = ModelController.Create(model, meshRenderer.gameObject);
					models.Add(model);
					modelControllers.Add(modelController);

					modelController.Load();
				}
			}
		}

		/// <summary> Call this to manually quit the editing mode </summary>
		public void Quit()
		{
			EditorApplication.isPlaying = false;
		}

		#region PlayMode Change
		/// <summary> Gets called when the playmode is exited </summary>
		public void OnApplicationQuit()
		{
			Debug.Log("VRModel/Prefab Controller: Quitting prefabMode");

			foreach (var modelController in modelControllers)
			{
				modelController.Save();
			}
		}

		public static void OnEnterEditMode()
		{
			ResetToPreviousScenes();
			if (singleton != null)
			{
				singleton.prefab = null;
				singleton.prefabInstance = null;
				singleton.modelControllers.Clear();
				singleton.models.Clear();
			}
		}
		#endregion
		#endregion

		#region Control Panel
		public void OnControlPanelGUI()
		{
			if (GUILayout.Button(prefab.name))
			{
				Selection.activeObject = prefab;
			}

			if (GUILayout.Button(prefabInstance.name))
			{
				Selection.activeObject = prefabInstance;
			}


			GUILayout.FlexibleSpace();


			if (GUILayout.Button("Quit Prefab Mode"))
			{
				Quit();
			}
		}

		#endregion
	}

	public class PrefabModeException : System.Exception
	{
		public PrefabModeException(string message) : base(message) { }
	}
}
#endif