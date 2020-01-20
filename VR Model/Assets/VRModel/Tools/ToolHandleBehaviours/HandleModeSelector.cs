using System;
using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using Valve.VR;

namespace KAR.VRModel.Tools.Meshes
{
	public class HandleModeSelector : ToolHandleBehaviour
	{
		public MeshTool meshTool => meshToolHandle.meshTool;
		protected MeshToolHandle meshToolHandle => toolHandle as MeshToolHandle;

		public void OnEnable()
		{
			meshTool.previousHandleMode.AddOnStateDownListener(OnPreviousHandleMode, inputSource);
			meshTool.nextHandleMode.AddOnStateDownListener(OnNextHandleMode, inputSource);
		}

		public void OnDisable()
		{
			meshTool.previousHandleMode.RemoveOnStateDownListener(OnPreviousHandleMode, inputSource);
			meshTool.nextHandleMode.RemoveOnStateDownListener(OnNextHandleMode, inputSource);
		}

		#region HandleMode
		protected void OnNextHandleMode(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			CycleHandleMode(1);
			HandleRenderSystem.RefreshHandleColors();
		}

		protected void OnPreviousHandleMode(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			CycleHandleMode(-1);
			HandleRenderSystem.RefreshHandleColors();
		}

		protected static void CycleHandleMode(int delta)
		{
			int currentHandleMode = (int)Handles.mode;
			currentHandleMode += delta;

			int maxHandleModeIndex = Enum.GetValues(typeof(HandleMode)).Length - 1;
			if (currentHandleMode < 0) currentHandleMode = maxHandleModeIndex;
			else if (currentHandleMode > maxHandleModeIndex) currentHandleMode = 0;
			Handles.SetMode((HandleMode)currentHandleMode);
		}
		#endregion
	}
}