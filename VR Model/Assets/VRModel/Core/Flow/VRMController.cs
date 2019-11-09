using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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


		public List<Model> allModels = new List<Model>();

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
				RefreshModels();
			}
			EditorApplication.playModeStateChanged -= OnPlayModeStateChange;
			EditorApplication.playModeStateChanged += OnPlayModeStateChange;
		}

		#region Modes
		#region Prefab Mode
		public void LaunchPrefabMode(Model model)
		{
			if (model.IsValid())
			{
				VRMPrefabModeController.Launch(model);
				mode = Mode.PrefabMode;
			}
			else
			{
				Debug.LogError("Could not load model " + model + ". Validation failed");
			}
		}
		#endregion

		#region Scene Mode
		public void LaunchSceneMode()
		{
			Debug.LogWarning("Sorry, this feature is not implemented yet");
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
					VRMPrefabModeController.OnEnterEditMode();
				}
				singleton.mode = Mode.EditMode;
			}
		}
		#endregion
		#endregion


		private void RefreshModels()
		{
			allModels = KAR.Utility.ScriptableObjectUtility.FindAll<Model>();
		}
	}
}
#endif