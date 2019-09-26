using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
		public bool showFullInfo = false;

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
			using (new EditorGUILayout.HorizontalScope())
			{
				if (GUILayout.Button("Refresh"))
				{
					controller.Refresh();
				}
				if (GUILayout.Button("Config"))
				{
					VRModelConfigEditor.Open();
				}
			}

			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField("Mode: " + controller.mode);
				GUILayout.FlexibleSpace();
				showFullInfo = EditorGUILayout.Toggle("Full Info", showFullInfo);
			}

			if (showFullInfo) EditorGUILayout.LabelField("Controller: " + VRMController.singleton);
			if (showFullInfo) EditorGUILayout.LabelField("PrefabController: " + VRMController.singleton.prefabModeController);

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
				CheckSelection(Selection.activeObject);
			}

		}

		public void CheckSelection(UnityEngine.Object selection)
		{
			if (selection is GameObject)
			{
				PrefabAssetType prefabType = PrefabUtility.GetPrefabAssetType(selection);
				if (prefabType == PrefabAssetType.Regular)
				{
					if (GUILayout.Button("Create VR Model"))
					{
						Model.CreateModel(selection as GameObject);
					}
				}
				else if (prefabType == PrefabAssetType.Model)
				{
					if (GUILayout.Button("Create VR Model"))
					{
						string modelPath = AssetDatabase.GetAssetPath(selection);
						string path = EditorUtility.SaveFilePanelInProject("Create Prefab from Model", selection.name + " - Prefab", "prefab", "What");
						GameObject prefab = Instantiate(selection);
						PrefabUtility.SaveAsPrefabAsset(prefab, path);
					}
				}
			}
			else if (selection is Model)
			{

			}
		}

		// #region PrefabMode ContextMenu
		// [MenuItem("Assets/Edit in VR Prefab Mode", false, 0)]
		// private static void PrefabModeContextMenu()
		// {
		// 	window.controller.LaunchPrefabMode(Selection.activeObject);
		// }

		// [MenuItem("Assets/Edit in VR Prefab Mode", true, 0)]
		// private static bool PrefabModeContextMenuValidate()
		// {
		// 	return Selection.activeGameObject != null && ValidatePrefabAsset(Selection.activeGameObject);
		// }
		// #endregion
		private static bool ValidatePrefabAsset(GameObject gameObject)
		{
			PrefabAssetType prefabType = PrefabUtility.GetPrefabAssetType(gameObject);
			return prefabType == PrefabAssetType.Regular || prefabType == PrefabAssetType.Variant;
		}

		private static bool ValidateModelAsset(GameObject gameObject)
		{
			return PrefabUtility.GetPrefabAssetType(gameObject) == PrefabAssetType.Model;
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

		private void ShowSceneMode() { }

	}
}
#endif