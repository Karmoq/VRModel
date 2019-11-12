using System;
using System.Collections;
using System.Collections.Generic;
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
		public bool UIMode = false;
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
		}

		private void Update()
		{

		}

		private void OnEnable()
		{
			uiButton.AddOnChangeListener(OnUIButtonChange, inputSource);
		}

		private void OnDisable()
		{
			uiButton.RemoveOnChangeListener(OnUIButtonChange, inputSource);
		}

		private void OnUIButtonChange(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource, bool newState)
		{
			if (fromSource == inputSource)
			{
				UIMode = newState;
				// UIModeCollider.enabled = UIMode;

				if (activeTool != null)
				{
					// -> Enable/Disable the current toolhandle
				}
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
				Destroy(activeToolHandle.gameObject);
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