using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Tools.Meshes;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools
{
	[RequireComponent(typeof(MeshToolHandle))]
	public class ToolScale : ToolHandleBehaviour
	{
		protected MeshToolHandle meshToolHandle => toolHandle as MeshToolHandle;
		protected MeshTool meshTool => meshToolHandle.meshTool;
		protected Vector3 scale => meshTool.colliderSetting.GetSetting(inputSource).scale;

		private void OnEnable()
		{
			meshTool.scaleZone.AddOnChangeListener(OnScaleChange, inputSource);
		}

		private void OnDisable()
		{
			meshTool.scaleZone.RemoveOnChangeListener(OnScaleChange, inputSource);
		}

		private void Update()
		{
			UpdateSettings();
		}

		private void UpdateSettings()
		{
			transform.localScale = scale;
		}

		protected void OnScaleChange(SteamVR_Action_Vector2 fromAction, SteamVR_Input_Sources fromSource, Vector2 axis, Vector2 delta)
		{
			float scale = this.scale.x;
			scale += (axis.y * (scale * 0.1f)) * 0.5f;
			scale = Mathf.Clamp(scale, 0.01f, 1f);

			meshTool.colliderSetting.GetSetting(inputSource).scale = Vector3.one * scale;
		}

	}
}