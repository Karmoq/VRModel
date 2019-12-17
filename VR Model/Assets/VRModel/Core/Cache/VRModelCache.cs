using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEditor;
#if UNITY_EDITOR
using UnityEngine;
using static KAR.VRModel.Core.SceneModeController;

namespace KAR.VRModel
{
	public class VRModelCache : ScriptableObject
	{

		#region Singleton
		private static VRModelCache _singleton;
		public static VRModelCache singleton
		{
			get
			{
				if (_singleton == null) _singleton = KAR.Utility.ScriptableObjectUtility.Find<VRModelCache>();
				if (_singleton == null) _singleton = KAR.Utility.ScriptableObjectUtility.Create<VRModelCache>("Assets/VRModel/Config/");
				return _singleton;
			}
		}
		#endregion

		public List<string> previousScenePaths = new List<string>();
		public string prefabScenePath = "";


		public List<SceneChangeUtility.CachedGameObject> cachedObjects = new List<SceneChangeUtility.CachedGameObject>();
		private static string _prefabCacheFolder;
		public static string prefabCacheFolder
		{
			get
			{
				if (string.IsNullOrEmpty(_prefabCacheFolder))
				{
					string cachePath = AssetDatabase.GetAssetPath(singleton);
					cachePath = cachePath.Substring(0, cachePath.LastIndexOf('/'));
					_prefabCacheFolder = $"{cachePath}/Prefabs";
					if (!AssetDatabase.IsValidFolder(_prefabCacheFolder))
					{
						AssetDatabase.CreateFolder(cachePath, "Prefabs");
					}
				}
				return _prefabCacheFolder;
			}
		}
	}
#endif
}