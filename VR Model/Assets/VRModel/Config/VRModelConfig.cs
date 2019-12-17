using System;
using System.Collections.Generic;
using KAR.Utility;
using UnityEngine;
using Valve.VR;

#if UNITY_EDITOR
namespace KAR.VRModel
{
	public partial class VRModelConfig : ScriptableObject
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

		public T GetConfig<T>() where T : ModuleConfig
		{
			foreach (var config in moduleConfigs)
			{
				if (config is T)
				{
					return config as T;
				}
			}
			return null;
		}

		public string prefabScenePath = "Asset/VRModel/Scenes/Default Prefab Scene.unity";

		public string workspaceFolder = "Assets/VRModel Workspace/";


		#region Meshes
		public bool disableMeshRenderers;
		#endregion


		#region Modules
		public List<ModuleConfig> moduleConfigs = new List<ModuleConfig>();


		#endregion


		#region Tools
		#region Handles
		public Color defaultHandleColor;
		public Color hoveredHandleColor;
		public Color selectedHandleColor;
		public Color backgroundHandleColor;

		#region Vertices
		public float vertexHandleSize = 0.05f;
		#endregion

		#region Edges
		public float edgeHandleSize = 0.05f;

		#endregion
		#endregion
		#endregion
	}
}
#endif