using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Formats.Fbx.Exporter;
using UnityEngine;


namespace KAR.VRModel.Core
{
	public class SaveHandler : EditorWindow
	{
		public static SaveHandler singleton;



		public static List<CachedObject> newAssets = new List<CachedObject>();
		public static List<CachedObject> replacableAssets = new List<CachedObject>();

		public static void SaveCachedObjects(List<CachedObject> cachedObjects)
		{
			newAssets.Clear();

			foreach (CachedObject cachedObject in cachedObjects)
			{
				SortCachedObject(cachedObject);
			}

			singleton = GetWindow<SaveHandler>();
			singleton.ShowUtility();
		}

		public void OnGUI()
		{
			EditorGUILayout.LabelField("New Assets");

			foreach (CachedObject newAsset in newAssets)
			{
				EditorGUILayout.LabelField(newAsset.prefab.name);
				GUI.color = System.IO.File.Exists(newAsset.assetPath) ? Color.red : Color.white;
				EditorGUILayout.BeginHorizontal();
				newAsset.assetPath = EditorGUILayout.TextField("Asset Path", newAsset.assetPath);
				if (GUILayout.Button("...", GUILayout.MaxWidth(30)))
				{
					string path = EditorUtility.SaveFilePanel("Save " + newAsset.prefab.name, newAsset.assetPath, newAsset.prefab.name, "fbx");
					path = path.Substring(path.LastIndexOf("Asset"));
					newAsset.assetPath = path;
				}
				GUI.color = Color.white;
				EditorGUILayout.EndHorizontal();
			}

			EditorGUILayout.Space();

			EditorGUILayout.LabelField("Existing Assets");

			foreach (CachedObject replacableAsset in replacableAssets)
			{
				EditorGUILayout.LabelField(replacableAsset.prefab.name);
				replacableAsset.overwriteOriginal = EditorGUILayout.Toggle("Overwrite original", replacableAsset.overwriteOriginal);

				GUI.enabled = !replacableAsset.overwriteOriginal;
				GUI.color = System.IO.File.Exists(replacableAsset.assetPath) ? Color.green : Color.white;
				replacableAsset.assetPath = EditorGUILayout.TextField("Asset Path", replacableAsset.assetPath, GUILayout.ExpandWidth(true));
				if (GUILayout.Button("..."))
				{
					string path = EditorUtility.SaveFilePanel("Save " + replacableAsset.prefab.name, replacableAsset.assetPath, replacableAsset.prefab.name, ".fbx");
					path = path.Substring(path.LastIndexOf("Asset"));
					replacableAsset.assetPath = path;
				}
				GUI.enabled = true;
				GUI.color = Color.white;
			}

			GUILayout.FlexibleSpace();

			if (GUILayout.Button("Confirm"))
			{
				foreach (CachedObject newAsset in newAssets)
				{
					SaveObject(newAsset, newAsset.assetPath);
				}

				foreach (CachedObject replacableAsset in replacableAssets)
				{
					SaveObject(replacableAsset, replacableAsset.assetPath);
				}
				newAssets.Clear();
				replacableAssets.Clear();
				CacheHandler.Clear();
				singleton.Close();
			}
		}

		/// <summary> Sorts cached object into newAssets and replacableAssets </summary>
		public static void SortCachedObject(CachedObject cachedObject)
		{
			GameObject sceneObject = EditorUtility.InstanceIDToObject(cachedObject.instanceID) as GameObject;
			if (sceneObject == null)
			{
				Debug.LogWarning("Warning: Found cached object with an inexistent scene object", cachedObject.prefab);
			}

			GameObject originalPrefab = PrefabUtility.GetCorrespondingObjectFromOriginalSource(sceneObject);
			if (originalPrefab == null)
			{
				newAssets.Add(cachedObject);
			}
			else
			{
				replacableAssets.Add(cachedObject);
				cachedObject.overwriteOriginal = true;
				cachedObject.originalAsset = originalPrefab;
				cachedObject.assetPath = AssetDatabase.GetAssetPath(originalPrefab.GetInstanceID());
			}
		}

		public static void SaveObject(CachedObject cachedObject, string assetPath)
		{
			string result = ModelExporter.ExportObject(assetPath, cachedObject.prefab);
			AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(cachedObject.prefab));
			AssetDatabase.SaveAssets();
		}
	}
}
