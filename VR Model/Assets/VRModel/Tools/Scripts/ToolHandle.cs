using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools
{

	/// <summary> Controls the runtime values </summary>
	public abstract class ToolHandle : MonoBehaviour
	{
		public VRToolController toolController { get; private set; }
		protected SteamVR_Input_Sources inputSource
		{
			get
			{
				return toolController != null ? toolController.inputSource : SteamVR_Input_Sources.Any;
			}
		}

		protected bool active;
		protected Matrix4x4 globalMatrix => transform.localToWorldMatrix;
		protected Matrix4x4 lastFrameMatrix { get; private set; }



		public virtual void Initialize(VRToolController toolController)
		{
			this.toolController = toolController;
		}

		protected virtual void Update()
		{
			UpdateSettings();
		}

		protected virtual void LateUpdate()
		{
			lastFrameMatrix = transform.localToWorldMatrix;
		}

		protected virtual void UpdateSettings() { }
	}

	public abstract class ToolHandle<T> : ToolHandle where T : Tool
	{
		[SerializeField] public T tool;

		protected virtual void OnEnable()
		{
			tool.activateAction.AddOnChangeListener(OnActivateChange, inputSource);
		}

		protected virtual void OnDisable()
		{
			tool.activateAction.RemoveOnChangeListener(OnActivateChange, inputSource);
		}

		protected abstract void BeginAction();
		protected abstract void EndAction();

		#region Activation
		private void OnActivateChange(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource, bool newState)
		{
			active = newState;
			if (active)
			{
				BeginAction();
			}
			else
			{
				EndAction();
			}
		}
		#endregion
	}
}