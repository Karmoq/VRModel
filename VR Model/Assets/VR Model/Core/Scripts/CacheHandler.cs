using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.VRModel.Core
{
	public class CacheHandler : ScriptableObject
	{
		public static CacheHandler singleton
		{
			get
			{
				if (VRMController.singleton.cacheHandler == null)
				{
					CacheHandler cacheHandler = CreateInstance<CacheHandler>();
#if UNITY_EDITOR
					AssetDatabase.CreateAsset(cacheHandler, "Assets/VR Model/Cache/CacheHandler.asset");
					AssetDatabase.SaveAssets();
#endif
					cacheHandler.name = "CacheHandler";
					VRMController.singleton.cacheHandler = cacheHandler;
				}
				return VRMController.singleton.cacheHandler;
			}
		}

		public List<CachedObject> _cachedObjects = new List<CachedObject>();
		public static List<CachedObject> cachedObjects { get { return singleton._cachedObjects; } }


		public static void CacheObjects(params int[] instanceIDs)
		{
			foreach (int instanceID in instanceIDs)
			{
				CacheObject(instanceID);
			}
		}

		public static void CacheObject(int instanceID)
		{
			GameObject objectToCache = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
			if (objectToCache == null) return;

			GameObject cachedPrefab = PrefabUtility.SaveAsPrefabAsset(objectToCache, "Assets/VR Model/Cache/" + objectToCache.name + ".prefab");
			AssetDatabase.SaveAssets();
			if (cachedPrefab != null)
			{
				CachedObject cachedObject = new CachedObject(cachedPrefab, instanceID);
				cachedObjects.Add(cachedObject);
			}
		}

		public static void Clear()
		{
			cachedObjects.Clear();
		}

		public static void SaveObjects()
		{
			SaveHandler.SaveCachedObjects(cachedObjects);
			cachedObjects.Clear();
		}
	}
}