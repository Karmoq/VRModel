using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Valve.VR;
#if UNITY_EDITOR
using UnityEditor;
#endif


namespace KAR.VRModel.Tools
{
	[System.Serializable]
	public abstract class ToolSetting
	{
		public Side side;

		public ToolSetting()
		{
			side = Side.None;
		}
		public ToolSetting(Side side)
		{
			this.side = side;
		}

		public enum Side
		{
			Left,
			Right,
			Both,
			None
		}
	}

	[System.Serializable]
	public class PerHandleSetting<T> where T : ToolSetting, new()
	{
		public T leftSetting;
		public T rightSetting;

		public PerHandleSetting()
		{
			leftSetting = new T();
			leftSetting.side = ToolSetting.Side.Left;

			rightSetting = new T();
			rightSetting.side = ToolSetting.Side.Right;
		}

		public T GetSetting(SteamVR_Input_Sources inputSource)
		{
			if (inputSource == SteamVR_Input_Sources.LeftHand)
			{
				return leftSetting;
			}
			else if (inputSource == SteamVR_Input_Sources.RightHand)
			{
				return rightSetting;
			}
			return null;
		}


	}
}