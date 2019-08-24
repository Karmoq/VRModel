using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

#if UNITY_EDITOR
using UnityEditor;

namespace KAR.VRModel.Core
{
	public class VRMControlPanel : EditorWindow
	{
		#region Static
		public static VRMControlPanel _window;
		public static VRMControlPanel window
		{
			get
			{
				if (_window == null) _window = GetWindow<VRMControlPanel>();
				return _window;
			}
		}

		[MenuItem("VRModel/Control Panel")]
		public static void Open()
		{
			window.Show();
			window.Initialize();
		}
		#endregion

		public VRMController controller;

		public void Initialize()
		{
			controller = new VRMController();
			EditorApplication.isPlaying = false;
			controller.mode = VRMController.Mode.EditMode;
		}

		public void OnSelectionChange()
		{
			Repaint();
		}

		public void OnGUI()
		{
			if (GUILayout.Button("Refresh"))
			{
				controller.Refresh();
			}

			EditorGUILayout.LabelField("Mode: " + controller.mode);
			EditorGUILayout.LabelField("Controller: " + VRMController.singleton);
			EditorGUILayout.LabelField("PrefabController: " + VRMController.singleton.prefabModeController);

			switch (controller.mode)
			{
				case VRMController.Mode.EditMode:
					ShowEditMode();
					break;
				case VRMController.Mode.SceneMode:
					ShowSceneMode();
					break;
				case VRMController.Mode.PrefabMode:
					ShowPrefabMode();
					break;
			}
		}

		#region EditMode
		private void ShowEditMode()
		{
			if (Selection.activeGameObject != null)
			{
				CheckSelection(Selection.activeGameObject);
			}

		}

		public void CheckSelection(GameObject selection)
		{
			PrefabAssetType prefabType = PrefabUtility.GetPrefabAssetType(selection);
			if (prefabType == PrefabAssetType.Regular)
			{
				if (GUILayout.Button("Edit Prefab in PrefabMode"))
				{
					controller.LaunchPrefabMode(selection);
				}
			}
			else if (prefabType == PrefabAssetType.Model)
			{
				if (GUILayout.Button("Create Prefab from Model"))
				{
					string modelPath = AssetDatabase.GetAssetPath(selection);
					string path = EditorUtility.SaveFilePanelInProject("Create Prefab from Model", selection.name + " - Prefab", "prefab", "What");
					GameObject prefab = Instantiate(selection);
					PrefabUtility.SaveAsPrefabAsset(prefab, path);
				}
			}
		}

		#endregion

		#region PrefabMode
		private void ShowPrefabMode()
		{
			if (GUILayout.Button("Quit Prefab Mode"))
			{
				VRMPrefabModeController.singleton?.Quit();
			}


			if (GUILayout.Button(VRMPrefabModeController.singleton.model.name))
			{
				Selection.activeGameObject = VRMPrefabModeController.singleton.model.gameObject;
			}
		}
		#endregion

		private void ShowSceneMode()
		{
		}

	}
}
#endif