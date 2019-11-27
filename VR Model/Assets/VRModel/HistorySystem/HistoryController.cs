using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KAR.VRModel.Core;
using Valve.VR;
using System;

namespace KAR.VRModel.HistorySystem
{
	public class HistoryController : MonoBehaviour
	{
		public History currentHistory;

		public void Load(Model model)
		{
			currentHistory = model.history;
		}

		private void OnEnable()
		{
			VRModelConfig.singleton.GetConfig<HistoryConfig>().undoButton.AddOnStateDownListener(Undo, SteamVR_Input_Sources.Any);
			Debug.Log("Enabled!");
		}
		private void OnDisable()
		{
			VRModelConfig.singleton.GetConfig<HistoryConfig>().undoButton.RemoveOnStateDownListener(Undo, SteamVR_Input_Sources.Any);
		}

		private void Undo(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			Debug.Log("Undoooo!");
			currentHistory.mainStream.Undo();
		}
	}
}