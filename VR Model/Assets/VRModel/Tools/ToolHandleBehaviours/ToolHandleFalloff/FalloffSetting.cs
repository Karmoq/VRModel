using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace KAR.VRModel.Tools
{
	[System.Serializable]
	public class FalloffCurveSetting : ToolSetting
	{
		public AnimationCurve falloffCurve;
	}

	[System.Serializable]
	public class PerHandleFalloffCurveSetting : PerHandleSetting<FalloffCurveSetting> { }


	public interface IFalloffSettingSource // I dont like this name
	{
		PerHandleFalloffCurveSetting GetFalloffSetting();
	}
}
