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

		public Model model;
		public ModelController modelController;
		public Vector3 prefabSpawnPosition;


		#region Flow
		/// <summary> Launches the prefab mode from outside playmode </summary>
		public static void Launch(Model _model)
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
			PrefabModeController.singleton.model = _model; // Set the model to be edited

			EditorApplication.isPlaying = true;
		}

		/// <summary> Loads the model from the modelfield </summary>
		private void Start()
		{
			if (model != null)
			{
				modelController = model.Load();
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

			model?.Save();
			model = null;
			modelController = null;
		}

		public static void OnEnterEditMode()
		{
			ResetToPreviousScenes();
			if (singleton != null)
			{
				singleton.model = null;
				singleton.modelController = null;
			}
		}
		#endregion
		#endregion

		#region Control Panel
		public void OnControlPanelGUI()
		{
			if (GUILayout.Button(model.name))
			{
				Selection.activeObject = model;
			}

			modelController?.OnControlPanelGUI();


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