using System.Collections;
using System.Collections.Generic;
using KAR.VRModel;
using UnityEditor;
using UnityEngine;

public class SceneChangeUtility
{
	[System.Serializable]
	public class CachedGameObject
	{
		public int instanceID; // The instance ID of the instanced object we are caching
		public GameObject prefab; // The cached prefab that will be applied to the instanced object
	}

	public static void SetDirty(GameObject gameObject)
	{
		CachedGameObject change = new CachedGameObject();
		change.instanceID = gameObject.GetInstanceID();

		change.prefab = PrefabUtility.SaveAsPrefabAsset(gameObject, $"{VRModelCache.prefabCacheFolder}/{change.instanceID}.prefab");

		VRModelCache.singleton.cachedObjects.Add(change);
	}
}