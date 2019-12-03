using System;
using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools
{
	public class MoveViewToolHandle : ToolHandle<MoveViewTool>
	{
		private Vector3 beginScale;
		private float beginDistance = 1;

		private MoveViewToolHandle otherHandle;
		bool mainHandle = false;

		protected override void BeginAction()
		{
			beginDistance = Vector3.Distance(toolController.controllerTransform.localPosition, otherHandle.toolController.controllerTransform.localPosition); // Distance between the controllers right now. We use the localPosition as the rescaling changes the global Positions
			beginScale = RigController.singleton.transform.localScale;
		}

		protected override void EndAction()
		{
		}

		public override void OnLoad()
		{
			base.OnLoad();

			// Synchronize the tools, so that both controllers have the moveviewtool loaded
			if (toolController.otherController.activeTool != tool)
			{
				toolController.otherController.LoadTool(tool);
				otherHandle = toolController.otherController.activeToolHandle as MoveViewToolHandle;
				Debug.Log($"Synchronzed toolHandles {otherHandle}");

				otherHandle.otherHandle = this;
				// Determine the mainHandle
				mainHandle = true;
				otherHandle.mainHandle = false;
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			VRModelConfig.singleton.GetConfig<ToolConfig>().undoButton.AddOnStateDownListener(Undo, inputSource);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			VRModelConfig.singleton.GetConfig<ToolConfig>().undoButton.RemoveOnStateDownListener(Undo, inputSource);
		}

		private void Undo(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			Tool previousTool = toolController.GetPreviousTool();
			if (previousTool != null)
			{
				toolController.LoadTool(previousTool);
			}
		}

		protected override void Update()
		{
			if (active)
			{
				if (otherHandle.active && mainHandle)
				{
					float distance = Vector3.Distance(toolController.controllerTransform.localPosition, otherHandle.toolController.controllerTransform.localPosition); // Distance between the controllers right now. We use the localPosition as the rescaling changes the global Positions
					float distRatio = distance / beginDistance; // Calculate the ratio relative to the beginning of the action

					if (distRatio != 0) RigController.singleton.transform.localScale = beginScale / distRatio; // Apply the new scale
				}
				else
				{
					RigController.singleton.transform.position += lastFramePosition - transform.position;
				}
			}
		}
	}
}