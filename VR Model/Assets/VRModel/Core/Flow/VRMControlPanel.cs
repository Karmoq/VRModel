using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;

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

		private VRMController _controller;
		public VRMController controller
		{
			get
			{
				if (_controller == null) Initialize();
				return _controller;
			}
		}

		public bool showFullInfo = false;

		public void Initialize()
		{
			_controller = new VRMController();
			EditorApplication.isPlaying = false;
			controller.mode = VRMController.Mode.EditMode;
		}

		public void OnSelectionChange()
		{
			Repaint();
		}

		#region GUI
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
			if (showFullInfo)
			{
				if (PrefabModeController.singleton != null && GUILayout.Button("PrefabController: " + PrefabModeController.singleton))
				{
					Selection.activeGameObject = PrefabModeController.singleton.gameObject;
				}
			}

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
			CheckSelection(Selection.activeObject);
		}


		#region Selection
		private bool createNewPrefab = true;
		public void CheckSelection(UnityEngine.Object selection)
		{
			if (!EditorApplication.isPlaying)
			{
				if (selection is GameObject)
				{
					PrefabAssetType prefabType = PrefabUtility.GetPrefabAssetType(selection);

					if (prefabType == PrefabAssetType.Model || prefabType == PrefabAssetType.Regular || prefabType == PrefabAssetType.Variant)
					{
						using (new EditorGUILayout.HorizontalScope())
						{
							if (GUILayout.Button("Create VR Model"))
							{
								Model.CreateModel(selection as GameObject);
							}
							createNewPrefab = GUILayout.Toggle(createNewPrefab, "Create new Prefab");
						}
					}
				}
				else if (selection is Model)
				{
					if (GUILayout.Button("Launch VR Model in Prefab Mode"))
					{
						VRMController.singleton.LaunchPrefabMode(selection as Model);
					}
				}
				else if (selection is SceneAsset)
				{
					if (GUILayout.Button("Launch scene in Scene Mode"))
					{
						VRMController.singleton.LaunchSceneMode(selection as SceneAsset);
					}
				}
				else
				{
					GUILayout.Label("Select a prefab or a VRModel for more options");
				}
			}
		}
		#endregion
		#endregion

		#region PrefabMode
		private void ShowPrefabMode()
		{
			Meshes.Handles.Handles.OnControlPanelGUI();

			MeshController.OnControlPanelGUI();

			PrefabModeController.singleton.OnControlPanelGUI();

			GUILayout.FlexibleSpace();
		}
		#endregion

		private void ShowSceneMode()
		{
			GameObject instancedObject = Selection.activeGameObject;
			if (instancedObject != null)
			{
				if (EditorApplication.isPlaying)
				{
					if (GUILayout.Button("Set Selected GameObject Dirty for caching"))
					{
						SceneChangeUtility.SetDirty(instancedObject);
					}
				}
			}
		}
		#endregion
	}
}
#endif