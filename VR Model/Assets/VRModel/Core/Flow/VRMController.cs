using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;

namespace KAR.VRModel.Core
{
	[System.Serializable]
	public class VRMController
	{
		#region [Singleton]
		public static VRMController singleton
		{
			get
			{
				return VRMControlPanel.window?.controller;
			}
		}
		#endregion

		static VRMController()
		{
			EditorApplication.playModeStateChanged -= OnPlayModeStateChange;
			EditorApplication.playModeStateChanged += OnPlayModeStateChange;
		}

		public Mode mode;
		public enum Mode
		{
			SceneMode, // For editing whole scenes
			PrefabMode, // For editing single prefabs
			EditMode // Normal Edit View
		}

		public void Refresh()
		{
			if (!EditorApplication.isPlaying)
			{
				mode = Mode.EditMode;
			}
			EditorApplication.playModeStateChanged -= OnPlayModeStateChange;
			EditorApplication.playModeStateChanged += OnPlayModeStateChange;
		}

		#region Modes
		#region Prefab Mode
		public void LaunchPrefabMode(GameObject prefab)
		{
			PrefabModeController.Launch(prefab);
			mode = Mode.PrefabMode;
		}
		#endregion

		#region Scene Mode
		public void LaunchSceneMode(SceneAsset sceneAsset)
		{
			AssetDatabase.SaveAssets();
			EditorSceneManager.SaveOpenScenes();
			SceneModeController.Launch(sceneAsset);
			mode = Mode.SceneMode;
		}
		#endregion


		#region Play Mode
		private static void OnPlayModeStateChange(PlayModeStateChange state)
		{
			if (state == PlayModeStateChange.ExitingPlayMode)
			{
			}
			else if (state == PlayModeStateChange.EnteredEditMode)
			{
				if (singleton.mode == Mode.PrefabMode)
				{
					PrefabModeController.OnEnterEditMode();
				}
				else if (singleton.mode == Mode.SceneMode)
				{
					SceneModeController.OnEnterEditMode();
				}
				singleton.mode = Mode.EditMode;
			}
		}
		#endregion
		#endregion
	}
}
#endif