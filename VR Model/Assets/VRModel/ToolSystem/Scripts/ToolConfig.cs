using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Reflection;
using System.Linq;
using Valve.VR;
using KAR.Utility;
#if UNITY_EDITOR
using UnityEditor;
#endif


namespace KAR.VRModel.Tools
{
	[CreateAssetMenu(menuName = "VRModel/Tools/New Tool Configuration")]
	public class ToolConfig : ModuleConfig
	{
		#region [Singleton]
		private static ToolConfig _singleton;
		public static ToolConfig singleton
		{
			get
			{
				if (_singleton == null)
				{
					_singleton = VRModelConfig.singleton.GetConfig<ToolConfig>();
				}
				return _singleton;
			}
		}
		#endregion

		public List<Tool> tools = new List<Tool>();
		public SteamVR_Action_Boolean undoButton;


		#region [Editor]
#if UNITY_EDITOR
		public void OnInspectorGUI()
		{

			foreach (var tool in tools)
			{
				tool.OnInspectorGUI();
			}
			AddToolGUI();
		}

		private Type[] toolTypes = null;
		private void AddToolGUI()
		{
			if (toolTypes == null || toolTypes.Length == 0) toolTypes = GetToolTypes();

			int toolTypeIndex = EditorGUILayout.Popup("Add Tool", -1, toolTypes.Select(x => x.Name).ToArray());
			if (toolTypeIndex != -1 && toolTypeIndex < toolTypes.Length)
			{
				Type type = toolTypes[toolTypeIndex];
				Tool tool = Tool.CreateInstance(type) as Tool;
				AssetDatabase.AddObjectToAsset(tool, this);
				tools.Add(tool);
				tool.name = type.Name;
				AssetDatabase.SaveAssets();
			}
		}
#endif
		#endregion
		private static Type[] GetToolTypes()
		{
			List<Type> result = new List<Type>();
			foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				var allTypes = assembly.GetTypes();
				foreach (var type in allTypes)
				{
					if (type.IsSubclassOf(typeof(Tool))
					&& !type.IsAbstract)
					{
						result.Add(type);
					}
				}
			}
			return result.ToArray();
		}
	}

	#region [Inspector]
#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(ToolConfig))]
	public class ToolSettingsEditor : Editor
	{
		ToolConfig instance = null;
		public override void OnInspectorGUI()
		{
			instance = target as ToolConfig;
			EditorGUILayout.PropertyField(serializedObject.FindProperty("undoButton"));

			using (var check = new EditorGUI.ChangeCheckScope())
			{
				instance.OnInspectorGUI();

				if (check.changed)
				{
					EditorUtility.SetDirty(instance);
				}
			}
		}
	}
#endif
	#endregion
}
