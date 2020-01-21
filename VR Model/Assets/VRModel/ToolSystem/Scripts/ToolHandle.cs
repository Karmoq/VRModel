using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.UI;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools
{

	/// <summary> Controls the runtime values </summary>
	public class ToolHandle : MonoBehaviour
	{
		public VRToolController toolController { get; private set; }
		public SteamVR_Input_Sources inputSource
		{
			get
			{
				return toolController != null ? toolController.inputSource : SteamVR_Input_Sources.Any;
			}
		}

		protected bool active;

		protected Vector3 lastFramePosition; // The position of last Frame
		protected Vector3 lastFrameEulerAngles; // The eulerAngles of last frame
		protected Vector3 lastFrameScale; // The scale of lastFrame;
		protected Quaternion lastFrameRotation; // The rotation of lastFrame
		public virtual void Initialize(VRToolController toolController)
		{
			this.toolController = toolController;
		}

		public virtual void OnLoad()
		{

		}

		protected virtual void Awake() { }

		protected virtual void Update() { }

		protected virtual void LateUpdate()
		{
			lastFramePosition = transform.position;
			lastFrameEulerAngles = transform.eulerAngles;
			lastFrameScale = transform.lossyScale;
			lastFrameRotation = transform.rotation;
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

			if (newState == true)
			{
				if (VRUI.visible)
				{

				}
				else
				{
					active = true;
					BeginAction();
				}
			}
			else // newState == false
			{
				if (active)
				{
					active = false;
					EndAction();
				}
			}


		}
		#endregion
	}
}