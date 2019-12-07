using System;
using UnityEngine;
using Valve.VR;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.VRModel.Tools
{

	/// <summary>
	/// Responsible for settings and creating toolHandles
	/// Contains the algorithms needed for the actions
	/// </summary>
	public abstract class Tool : ScriptableObject
	{
		#region Settings
		#region Shared
		[SerializeField] public ColorSetting color;
		[SerializeField] public SteamVR_Action_Boolean activateAction;
		#endregion
		public List<SteamVR_ActionSet> actionSets = new List<SteamVR_ActionSet>();
		#endregion

		public GameObject toolHandlePrefab;

		public virtual ToolHandle CreateToolHandle(VRToolController toolController)
		{
			if (toolHandlePrefab != null)
			{
				toolHandlePrefab.SetActive(false);
				ToolHandle result = GameObject.Instantiate(toolHandlePrefab).GetComponent<ToolHandle>();
				result.Initialize(toolController);
				result.gameObject.SetActive(true);

				foreach (var actionSet in actionSets)
				{
					actionSet.Activate(toolController.inputSource);
				}
				return result;
			}
			return null;
		}


		#region Editor
		public virtual void OnInspectorGUI()
		{
			DrawHeaderGUI();
		}
		protected virtual void DrawHeaderGUI()
		{
			EditorGUILayout.LabelField(name);
		}
		#endregion
	}
}