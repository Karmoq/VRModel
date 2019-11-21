using System;
using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.UI;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools
{
	public class VRToolController : MonoBehaviour
	{
		public Tool activeTool;
		public ToolHandle activeToolHandle;

		public SteamVR_Input_Sources inputSource;
		public SteamVR_Action_Boolean uiButton;

		#region UI
		public Collider UIModeCollider;
		#endregion

		private void Awake()
		{
			var actionSetActivator = GetComponent<SteamVR_ActivateActionSetOnLoad>();
			if (actionSetActivator != null)
			{
				actionSetActivator.forSources = inputSource;
			}

			if (UIModeCollider == null) UIModeCollider = GetComponent<Collider>();

			if (activeTool != null)
			{
				LoadTool(activeTool);
			}
		}

		private void Update()
		{

		}

		private void OnEnable()
		{
			uiButton.AddOnChangeListener(OnUIButtonChange, inputSource);
			VRUI.onToggleVisiblity += OnUIToggleVisibility;
		}

		private void OnDisable()
		{
			uiButton.RemoveOnChangeListener(OnUIButtonChange, inputSource);
			VRUI.onToggleVisiblity -= OnUIToggleVisibility;
		}

		private void OnUIButtonChange(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource, bool newState)
		{
			if (newState)
			{
				UI.VRUI.Toggle();
			}
		}

		private void OnUIToggleVisibility(bool visible)
		{
			if (activeToolHandle != null)
			{
				activeToolHandle.gameObject.SetActive(!visible);
			}
		}

		#region Tool loading
		public void LoadTool(Tool tool)
		{
			if (tool == activeTool) return;
			UnloadPreviousTool();

			activeTool = tool;

			activeToolHandle = tool.CreateToolHandle(this);
			activeToolHandle.transform.SetParent(transform, false);
		}
		public void UnloadPreviousTool()
		{
			if (activeTool != null || activeToolHandle != null)
			{
				Destroy(activeToolHandle?.gameObject);
			}
		}
		#endregion


		public void OnTriggerEnter(Collider other)
		{
			ToolSelector toolSelector = other.GetComponent<ToolSelector>();
			if (toolSelector != null)
			{
				LoadTool(toolSelector.tool);
			}
		}
	}
}