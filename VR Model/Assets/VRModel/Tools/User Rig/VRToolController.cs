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

		public SteamVR_Input_Sources inputSource;
		public SteamVR_Action_Boolean triggerClick;
		public SteamVR_Action_Vector2 axis; // Touchpad for the Vive Standard Controllers, Joystick for Index and Oculus Contollers
		public SteamVR_Action_Boolean axisPress;  // Joystick press or touchpad touch

		private void OnEnable()
		{
			triggerClick.AddOnStateDownListener(OnTriggerDown, inputSource);
			triggerClick.AddOnStateUpListener(OnTriggerUp, inputSource);
			axis.AddOnChangeListener(OnAxisChange, inputSource);
			axisPress.AddOnChangeListener(OnAxisPress, inputSource);
		}

		private void OnDisable()
		{
			triggerClick.RemoveOnStateDownListener(OnTriggerDown, inputSource);
			triggerClick.RemoveOnStateUpListener(OnTriggerUp, inputSource);
			axis.RemoveOnChangeListener(OnAxisChange, inputSource);
			axisPress.AddOnChangeListener(OnAxisPress, inputSource);
		}


		#region Trigger
		private void OnTriggerDown(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			if (activeTool != null)
			{
				activeTool.OnBeginAction();
			}
			// Debug.Log("Pressed Controller Trigger");
		}

		private void OnTriggerUp(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			if (activeTool != null)
			{
				activeTool.OnCompleteAction();
			}
			// Debug.Log("Released Controller Trigger");
		}
		#endregion

		#region Axis
		private void OnAxisChange(SteamVR_Action_Vector2 fromAction, SteamVR_Input_Sources fromSource, Vector2 axis, Vector2 delta)
		{
			if (activeTool != null)
			{
				activeTool.OnAxisChange(axis, delta);
			}
		}
		private void OnAxisPress(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource, bool newState)
		{
			if (activeTool != null)
			{
				activeTool.OnAxisPress(newState);
			}
		}
		#endregion
	}
}