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
		}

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
	}
}
#endif