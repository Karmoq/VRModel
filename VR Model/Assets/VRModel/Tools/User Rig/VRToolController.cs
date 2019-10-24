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

		private void Awake()
		{
			var actionSetActivator = GetComponent<SteamVR_ActivateActionSetOnLoad>();
			if (actionSetActivator != null)
			{
				actionSetActivator.forSources = inputSource;
			}
		}
	}
}