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

		public SteamVR_Action_Boolean onClick;
		public SteamVR_Input_Sources inputSource;


		private void OnEnable()
		{
			onClick.AddOnStateDownListener(OnTriggerDown, inputSource);
			onClick.AddOnStateUpListener(OnTriggerUp, inputSource);
		}

		private void OnDisable()
		{
			onClick.RemoveOnStateDownListener(OnTriggerDown, inputSource);
			onClick.RemoveOnStateUpListener(OnTriggerUp, inputSource);
		}



		private void OnTriggerDown(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			if (activeTool != null)
			{
				activeTool.OnBeginAction();
			}
			Debug.Log("Pressed Controller");
		}

		private void OnTriggerUp(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			if (activeTool != null)
			{
				activeTool.OnCompleteAction();
			}
			Debug.Log("Released Controller");
		}

	}
}