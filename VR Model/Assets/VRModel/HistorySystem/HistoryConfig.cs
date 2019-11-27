using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.HistorySystem
{
	[CreateAssetMenu(menuName = "VRModel/HistoryConfig")]
	public class HistoryConfig : ModuleConfig
	{
		public SteamVR_Action_Boolean undoButton;
	}
}