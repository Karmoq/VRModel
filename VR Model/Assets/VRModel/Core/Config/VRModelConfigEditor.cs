using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

		#region Handles
		private void DrawHandleSettings()
		{
			DrawVertexHandleSettings();
			GUILayout.Space(5);
			DrawEdgeHandleSettings();
		}
		#region Vertex Handles
		public void DrawVertexHandleSettings()
		{
			EditorGUILayout.LabelField("Vertex Handle Settings");
			using (new EditorGUI.IndentLevelScope())
			{
				config.vertexHandleSize = EditorGUILayout.Slider("Vertex Handle Size", config.vertexHandleSize, 0.01f, 0.1f);
			}
		}
		#endregion

		#region Edge Handles
		public void DrawEdgeHandleSettings()
		{
			EditorGUILayout.LabelField("Vertex Handle Settings");
			using (new EditorGUI.IndentLevelScope())
			{
				config.edgeHandleSize = EditorGUILayout.Slider("Edge Handle Size", config.edgeHandleSize, 0.01f, 0.1f);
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