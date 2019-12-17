using System;
using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using KAR.VRModel.UI;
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
			lastFrameControllerOrientation = Quaternion.LookRotation(otherHandle.toolController.controllerTransform.localPosition - toolController.controllerTransform.localPosition);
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

			VRUI.Set(false);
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

			if (otherHandle != null)
			{
				otherHandle.otherHandle = null;
				otherHandle.Undo(fromAction, fromSource);

			}
		}


		private Quaternion lastFrameControllerOrientation; // The orientation from the mainHandle to the otherHandle
		protected override void Update()
		{
			if (active)
			{
				if (otherHandle == null) toolController.UnloadCurrentTool();
				if (otherHandle.active && mainHandle)
				{
					Vector3 globalCenter = (toolController.controllerTransform.position + otherHandle.toolController.controllerTransform.position) * 0.5f;
					float distance = Vector3.Distance(toolController.controllerTransform.localPosition, otherHandle.toolController.controllerTransform.localPosition); // Distance between the controllers right now. We use the localPosition as the rescaling changes the global Positions
					float distRatio = distance / beginDistance; // Calculate the ratio relative to the beginning of the action

					if (distRatio != 0)
					{
						ScaleAround(globalCenter, beginScale / distRatio);
					}

					Quaternion controllerOrientation = Quaternion.LookRotation(otherHandle.toolController.controllerTransform.localPosition - toolController.controllerTransform.localPosition);
					Quaternion deltaRotation = controllerOrientation * (Quaternion.Inverse(lastFrameControllerOrientation));
					// Debug.Log($"{deltaRotation} - {deltaRotation.eulerAngles}");
					RotateAround(globalCenter, deltaRotation);

					lastFrameControllerOrientation = controllerOrientation;
				}
				else
				{
					RigController.singleton.transform.position += lastFramePosition - transform.position;
				}
			}
		}

		protected void ScaleAround(Vector3 pivot, Vector3 scale)
		{
			Vector3 position = RigController.singleton.transform.position;

			Vector3 temp = position - pivot;
			float relativeScale = scale.x / RigController.singleton.transform.localScale.x;

			RigController.singleton.transform.position = pivot + temp * relativeScale;
			RigController.singleton.transform.localScale = scale;
		}

		protected void RotateAround(Vector3 point, Quaternion deltaRotation)
		{
			Vector3 eulerAngles = deltaRotation.eulerAngles;
			RigController.singleton.transform.RotateAround(point, Vector3.up, -eulerAngles.y);
		}
	}
}