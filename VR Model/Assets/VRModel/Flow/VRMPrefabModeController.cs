#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KAR.VRModel.Core
{
	[System.Serializable]
	public class VRMPrefabModeController
	{
		#region Singleton
		public static VRMPrefabModeController singleton
		{
			get
			{
				return VRMControlPanel.window?.controller?.prefabModeController;
			}
		}
		#endregion

		public Model model;

		#region Flow
		/// <summary> Launches the prefab mode </summary>
		public void Launch(GameObject prefab)
		{
			OpenPrefabScene();

			EditorApplication.isPlaying = true;

			GameObject gameObject = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
			model = new Model();
			model.Load(gameObject);
		}

		/// <summary> Call this to manually quit the editing mode </summary>
		public void Quit()
		{
			EditorApplication.isPlaying = false;
		}

		/// <summary> Gets called when the playmode is exited </summary>
		public void OnExitPlayMode()
		{
			Debug.Log("VRModel/Prefab Controller: Quitting prefabMode");
			SaveToCache();
		}

		public void OnEnterEditMode()
		{
			ResetToPreviousScenes();
		}
		#endregion

		#region Model
		public Dictionary<Component, bool> enableStates = new Dictionary<Component, bool>();
		public List<MeshRenderer> renderers = new List<MeshRenderer>();




		#endregion


		#region Cache
		public void SaveToCache()
		{

		}
		#endregion

		#region Scene
		private List<string> previousScenePaths = new List<string>();
		private string prefabScenePath;
		private void OpenPrefabScene()
		{
			previousScenePaths.Clear();
			for (int i = 0; i < EditorSceneManager.loadedSceneCount; i++)
			{
				previousScenePaths.Add(EditorSceneManager.GetSceneAt(i).path);
			}

			try
			{
				prefabScenePath = EditorSceneManager.OpenScene(VRModelConfig.singleton.prefabScenePath, OpenSceneMode.Single).path;
			}
			catch (Exception e)
			{
				throw new PrefabModeException("VRModel: Could not find prefab scene at path " + prefabScenePath + " \n " + e.ToString());
			}
		}

		private void ResetToPreviousScenes()
		{
			foreach (var scenePath in previousScenePaths)
			{
				EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
			}
			if (EditorSceneManager.loadedSceneCount > 1)
			{
				EditorSceneManager.CloseScene(EditorSceneManager.GetSceneByPath(prefabScenePath), true);
			}
			previousScenePaths.Clear();
		}
		#endregion

	}

	public class PrefabModeException : System.Exception
	{
		public PrefabModeException(string message) : base(message) { }
	}
}
#endif