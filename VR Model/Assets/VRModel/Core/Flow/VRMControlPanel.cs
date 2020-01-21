using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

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
		public void CheckSelection(UnityEngine.Object selection)
		{
			if (!EditorApplication.isPlaying)
			{
				if (selection is SceneAsset)
				{
					if (GUILayout.Button("Launch scene in Scene Mode"))
					{
						VRMController.singleton.LaunchSceneMode(selection as SceneAsset);
					}
				}
				else
				{
					Scene activeScene = EditorSceneManager.GetActiveScene();
					if (activeScene != null)
					{
						if (GUILayout.Button("Launch current Scene in Scene Mode"))
						{
							string scenePath = activeScene.path;
							SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
							if (sceneAsset != null) VRMController.singleton.LaunchSceneMode(sceneAsset);
						}
					}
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
			GameObject selectedObject = Selection.activeGameObject;
			if (selectedObject != null)
			{
				if (EditorApplication.isPlaying)
				{
					if (GUILayout.Button("Set Selected GameObject Dirty for caching"))
					{
						SceneChangeUtility.SetDirty(selectedObject);
					}

					var renderer = selectedObject.GetComponent<MeshRenderer>();
					var filter = selectedObject.GetComponent<MeshFilter>();
					if (renderer != null && filter != null)
					{
						if (GUILayout.Button("Load Renderer"))
						{
							SceneModeController.singleton.LoadModel(renderer);
						}
					}

					if (GUILayout.Button("Refresh Triangles"))
					{
						TriangleHandleUpdateSystem.RefreshAll();
					}
				}
			}
		}
		#endregion
	}
}
#endif