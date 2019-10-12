#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace KAR.VRModel.Core
{
	[System.Serializable]
	public class VRMPrefabModeController : MonoBehaviour
	{
		#region Singleton
		private static VRMPrefabModeController _singleton;
		public static VRMPrefabModeController singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<VRMPrefabModeController>();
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
			OpenPrefabScene(); // Open the prefab scene set in the config file

			if (VRMPrefabModeController.singleton == null) // Guarantee the prefab mode controller
			{
				new GameObject().AddComponent<VRMPrefabModeController>().name = "VR Model Prefab Controller";
			}
			VRMPrefabModeController.singleton.model = _model; // Set the model to be edited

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

		#region Scene
		private static List<string> previousScenePaths => VRModelCache.singleton.previousScenePaths;
		private static void OpenPrefabScene()
		{
			previousScenePaths.Clear();
			for (int i = 0; i < EditorSceneManager.loadedSceneCount; i++)
			{
				previousScenePaths.Add(EditorSceneManager.GetSceneAt(i).path);
			}
			try
			{
				VRModelCache.singleton.prefabScenePath = EditorSceneManager.OpenScene(VRModelConfig.singleton.prefabScenePath, OpenSceneMode.Single).path;
			}
			catch (Exception e)
			{
				throw new PrefabModeException("VRModel: Could not find prefab scene at path " + VRModelCache.singleton.prefabScenePath + " \n " + e.ToString());
			}
		}

		private static void ResetToPreviousScenes()
		{
			foreach (var scenePath in previousScenePaths)
			{
				EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
			}
			if (EditorSceneManager.loadedSceneCount > 1)
			{
				EditorSceneManager.CloseScene(EditorSceneManager.GetSceneByPath(VRModelCache.singleton.prefabScenePath), true);
			}
			previousScenePaths.Clear();
		}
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