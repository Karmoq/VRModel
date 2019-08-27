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
		#region Singleton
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
		}

		#region PrefabMode
		public VRMPrefabModeController prefabModeController;
		public void LaunchPrefabMode(GameObject prefab)
		{
			prefabModeController = new VRMPrefabModeController();

			prefabModeController.Launch(prefab);

			mode = Mode.PrefabMode;
		}

		#endregion

		public void LaunchSceneMode()
		{
			Debug.LogWarning("Sorry, this feature is not implemented yet");
		}

		private static void OnPlayModeStateChange(PlayModeStateChange state)
		{
			if (state == PlayModeStateChange.ExitingPlayMode)
			{
				if (singleton.mode == Mode.PrefabMode)
				{
					singleton.prefabModeController.OnExitPlayMode();
				}
			}
			else if (state == PlayModeStateChange.EnteredEditMode)
			{
				if (singleton.mode == Mode.PrefabMode)
				{
					singleton.prefabModeController.OnEnterEditMode();
				}
				singleton.mode = Mode.EditMode;
			}
		}
	}
}
#endif