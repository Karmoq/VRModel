using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core;
using KAR.VRModel.UI;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools
{
	public class VRToolController : MonoBehaviour
	{
		public Transform controllerTransform;

		public Tool activeTool;
		public ToolHandle activeToolHandle;
		public List<Tool> toolHistory = new List<Tool>();

		public SteamVR_Input_Sources inputSource;
		public SteamVR_Action_Boolean uiButton;

		public VRToolController otherController;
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

			if (inputSource == SteamVR_Input_Sources.LeftHand)
			{
				otherController = RigController.singleton.rightController;
			}
			else if (inputSource == SteamVR_Input_Sources.RightHand)
			{
				otherController = RigController.singleton.leftController;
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
			Tool previousTool = UnloadCurrentTool();

			activeTool = tool;
			toolHistory.Add(activeTool);

			activeToolHandle = tool.CreateToolHandle(this);
			activeToolHandle.transform.SetParent(transform, false);

			activeToolHandle.OnLoad();
		}
		public Tool UnloadCurrentTool()
		{
			if (activeTool != null || activeToolHandle != null)
			{
				Destroy(activeToolHandle?.gameObject);
			}
			return activeTool;
		}

		public Tool GetPreviousTool()
		{
			if (toolHistory.Count >= 2)
			{
				int index = toolHistory.Count - 2; // We want the second-to-last item in the list, as the active tool is in there too
				return toolHistory[index];
			}
			return null;
		}
		#endregion


		private void OnTriggerEnter(Collider other)
		{
			ToolSelector toolSelector = other.GetComponent<ToolSelector>();
			if (toolSelector != null)
			{
				LoadTool(toolSelector.tool);
			}
		}
	}
}