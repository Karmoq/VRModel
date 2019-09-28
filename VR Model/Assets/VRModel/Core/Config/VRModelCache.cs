using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEngine;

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
	}
#endif
}