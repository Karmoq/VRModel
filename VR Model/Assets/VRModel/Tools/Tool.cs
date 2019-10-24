using System;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools
{
	[RequireComponent(typeof(SteamVR_ActivateActionSetOnLoad))]
	public abstract class Tool : MonoBehaviour
	{
		public SteamVR_Input_Sources inputSource
		{
			get
			{
				return toolController != null ? toolController.inputSource : SteamVR_Input_Sources.Any;
			}
		}
		private VRToolController toolController;

		protected virtual void OnEnable()
		{
			toolController = GetComponentInParent<VRToolController>();
			if (toolController == null)
			{
				enabled = false;
				return;
			}

			GetComponent<SteamVR_ActivateActionSetOnLoad>().forSources = inputSource;

			activateAction.AddOnChangeListener(OnActivateChange, inputSource);
		}

		protected virtual void OnDisable()
		{
			activateAction.RemoveOnChangeListener(OnActivateChange, inputSource);
		}


		protected virtual void UpdateInput()
		{

		}

		#region Activate
		public SteamVR_Action_Boolean activateAction;
		public bool active = false;
		private void OnActivateChange(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource, bool newState)
		{
			if (newState == true)
			{
				OnBeginAction();
			}
			else
			{
				OnCompleteAction();
			}
			active = newState;
		}

		protected abstract void OnBeginAction();
		protected abstract void OnCompleteAction();
		#endregion
	}
}