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
	public abstract class ToolSetting { }

	[System.Serializable]
	public abstract class ToolSetting<T> : ToolSetting
	{
		public T value;

		public static implicit operator T(ToolSetting<T> setting) { return setting.value; }
	}

	[System.Serializable]
	public class PerHandleSetting<T> where T : ToolSetting, new()
	{
		public T leftSetting;
		public T rightSetting;

		public PerHandleSetting()
		{
			leftSetting = new T();
			rightSetting = new T();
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

		public void SetSetting(SteamVR_Input_Sources inputSource, T value, bool both = false)
		{
			if (inputSource == SteamVR_Input_Sources.LeftHand || both)
			{
				leftSetting = value;
			}
			else if (inputSource == SteamVR_Input_Sources.RightHand || both)
			{
				rightSetting = value;
			}
		}
	}


	#region Color
	[System.Serializable]
	public class ColorSetting : ToolSetting<Color>
	{
		public ColorSetting()
		{
			value = Color.white;
		}
	}
	#endregion
}