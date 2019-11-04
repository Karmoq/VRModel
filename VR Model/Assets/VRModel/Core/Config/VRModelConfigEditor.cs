using UnityEngine;
using Unity.Entities;
using KAR.VRModel.Core.Meshes.Handles;

#if UNITY_EDITOR
using UnityEditor;

namespace KAR.VRModel
{
	public class VRModelConfigEditor : EditorWindow
	{
		public static VRModelConfigEditor window;
		public static VRModelConfig config => VRModelConfig.singleton;

		[MenuItem("VRModel/Config")]
		public static void Open()
		{
			window = GetWindow<VRModelConfigEditor>();
			window.Show();
		}

		public void OnGUI()
		{
			EditorGUILayout.LabelField("VR Model Config");
			DrawPrefabScene();

			DrawHandleSettings();
		}

		void OnDestroy()
		{
			AssetDatabase.SaveAssets();
		}

		#region Handles
		private void DrawHandleSettings()
		{
			using (var check = new EditorGUI.ChangeCheckScope())
			{
				DrawHandleColors();
				DrawVertexHandleSettings();
				GUILayout.Space(5);
				DrawEdgeHandleSettings();
				if (check.changed)
				{
					EditorUtility.SetDirty(config);
				}
			}
		}
		private void DrawHandleColors()
		{
			EditorGUILayout.LabelField("Handle Colors");
			using (new EditorGUI.IndentLevelScope())
			{
				config.defaultHandleColor = EditorGUILayout.ColorField("Default Handle Color", config.defaultHandleColor);
				config.hoveredHandleColor = EditorGUILayout.ColorField("Hovered Handle Color", config.hoveredHandleColor);
				config.selectedHandleColor = EditorGUILayout.ColorField("Selected Handle Color", config.selectedHandleColor);
				config.backgroundHandleColor = EditorGUILayout.ColorField("Background Handle Color", config.backgroundHandleColor);
			}
		}

		#region Vertex Handles
		public void DrawVertexHandleSettings()
		{
			EditorGUILayout.LabelField("Vertex Handle Settings");
			using (var check = new EditorGUI.ChangeCheckScope())
			{
				using (new EditorGUI.IndentLevelScope())
				{
					config.vertexHandleSize = EditorGUILayout.Slider("Vertex Handle Size", config.vertexHandleSize, 0.01f, 0.1f);
				}
				if (check.changed)
				{
					EditorUtility.SetDirty(config);
				}
			}
		}
		#endregion

		#region Edge Handles
		public void DrawEdgeHandleSettings()
		{
			EditorGUILayout.LabelField("Vertex Handle Settings");
			using (var check = new EditorGUI.ChangeCheckScope())
			{
				using (new EditorGUI.IndentLevelScope())
				{
					config.edgeHandleSize = EditorGUILayout.Slider("Edge Handle Size", config.edgeHandleSize, 0.01f, 0.1f);
				}
				if (check.changed)
				{
					EdgeHandleUpdateSystem.RefreshAll();
					EditorUtility.SetDirty(config);
				}
			}
		}
		#endregion
		#endregion





		#region Prefab Scene
		private SceneAsset prefabScene;
		private void DrawPrefabScene()
		{
			if (prefabScene == null)
			{
				prefabScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(VRModelConfig.singleton.prefabScenePath);
			}
			SceneAsset newPrefabScene = (SceneAsset)EditorGUILayout.ObjectField("Prefab Scene", prefabScene, typeof(SceneAsset), false);
			if (newPrefabScene != prefabScene)
			{
				prefabScene = newPrefabScene;
				VRModelConfig.singleton.prefabScenePath = AssetDatabase.GetAssetPath(prefabScene);
				EditorUtility.SetDirty(VRModelConfig.singleton);
				AssetDatabase.SaveAssets();
			}
		}
		#endregion
	}
}
#endif