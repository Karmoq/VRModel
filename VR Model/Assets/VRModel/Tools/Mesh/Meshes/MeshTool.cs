using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Tools;
using UnityEngine;
using Valve.VR;

public abstract class MeshTool : Tool
{
	public SteamVR_Action_Boolean previousHandleMode;
	public SteamVR_Action_Boolean nextHandleMode;
	public SteamVR_Action_Vector2 scaleZone;

	protected override void OnEnable()
	{
		base.OnEnable();

		previousHandleMode.AddOnStateDownListener(OnChangeHandleMode, inputSource);
		nextHandleMode.AddOnStateDownListener(OnChangeHandleMode, inputSource);
		scaleZone.AddOnChangeListener(OnChangeZoneScale, inputSource);

	}


	protected override void OnDisable()
	{
		base.OnDisable();
		previousHandleMode.RemoveOnStateDownListener(OnChangeHandleMode, inputSource);
		nextHandleMode.RemoveOnStateDownListener(OnChangeHandleMode, inputSource);
		scaleZone.RemoveOnChangeListener(OnChangeZoneScale, inputSource);
	}


	#region Mode
	private void OnChangeHandleMode(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
	{
		if (fromAction == nextHandleMode) Handles.NextMode();
		else if (fromAction == previousHandleMode) Handles.NextMode(-1);
	}

	#endregion

	#region Zone/Collider
	private void OnChangeZoneScale(SteamVR_Action_Vector2 fromAction, SteamVR_Input_Sources fromSource, Vector2 axis, Vector2 delta)
	{
		UpdateScale(axis.y);
	}

	private void UpdateScale(float delta)
	{
		float scale = transform.localScale.x;
		scale += (delta * (scale * 0.1f)) * 0.5f;
		scale = Mathf.Clamp(scale, 0.01f, 10);
		transform.localScale = Vector3.one * scale;
	}

	#endregion
}
