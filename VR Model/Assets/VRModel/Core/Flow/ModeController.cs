using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;


namespace KAR.VRModel.Core
{
	public class ModeController : MonoBehaviour
	{
		protected static List<string> previousScenePaths => VRModelCache.singleton.previousScenePaths;

		protected static void OpenScene(SceneAsset sceneAsset)
		{
			previousScenePaths.Clear();
			Debug.Log(EditorSceneManager.loadedSceneCount);

			for (int i = 0; i < EditorSceneManager.loadedSceneCount; i++)
			{
				previousScenePaths.Add(EditorSceneManager.GetSceneAt(i).path);
			}

			string scenePath = AssetDatabase.GetAssetPath(sceneAsset);
			EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
		}


		protected static void ResetToPreviousScenes()
		{
			Debug.Log($"Resetting {previousScenePaths.Count} to previous Scenes");

			for (int i = 0; i < previousScenePaths.Count; i++)
			{
				string scenePath = previousScenePaths[i];
				EditorSceneManager.OpenScene(scenePath, i == 0 ? OpenSceneMode.Single : OpenSceneMode.Additive); // Loads the first scene single to unload other scenes
			}
			previousScenePaths.Clear();
		}
	}
}