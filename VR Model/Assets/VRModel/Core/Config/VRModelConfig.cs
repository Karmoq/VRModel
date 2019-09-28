using KAR.Utility;
using UnityEngine;

#if UNITY_EDITOR
namespace KAR.VRModel
{
	public class VRModelConfig : ScriptableObject
	{
		#region Singleton
		private static VRModelConfig _singleton;
		public static VRModelConfig singleton
		{
			get
			{
				if (_singleton == null) _singleton = ScriptableObjectUtility.Find<VRModelConfig>();
				if (_singleton == null) _singleton = ScriptableObjectUtility.Create<VRModelConfig>("Assets/VRModel/Config");
				return _singleton;
			}
		}
		#endregion

		public bool keepOriginalPrefab = true;
		public string prefabScenePath = "Asset/VRModel/Scenes/Default Prefab Scene.unity";

		#region Controllers
		#region VertexController
		public GameObject vertexControllerPrefab;
		public float vertexControllerSize = 0.05f;
		#endregion
		#endregion
	}
}
#endif