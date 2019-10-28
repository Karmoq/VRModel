using System;
using KAR.VRModel.Core.Meshes;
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
		SetVisibility(mode);
	}


	protected override void OnDisable()
	{
		base.OnDisable();
		previousHandleMode.RemoveOnStateDownListener(OnChangeHandleMode, inputSource);
		nextHandleMode.RemoveOnStateDownListener(OnChangeHandleMode, inputSource);
		scaleZone.RemoveOnChangeListener(OnChangeZoneScale, inputSource);
	}


	#region Mode
	public enum Mode
	{
		Vertices,
		Edges,
		Triangles
	}
	public Mode mode = Mode.Vertices;

	private void OnChangeHandleMode(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
	{
		#region ModeIndex
		int modeIndex = (int)mode;
		if (fromAction == previousHandleMode)
		{
			modeIndex--;
		}
		else if (fromAction == nextHandleMode)
		{
			modeIndex++;
		}
		if (modeIndex >= 3) modeIndex = 0;
		if (modeIndex < 0) modeIndex = 2;

		mode = (Mode)modeIndex;

		SetVisibility(mode);
		#endregion
	}

	public void SetVisibility(Mode mode)
	{
		MeshController.showVertices = mode == Mode.Vertices;
		MeshController.showEdges = mode == Mode.Edges;
		MeshController.showTriangles = mode == Mode.Triangles;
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
