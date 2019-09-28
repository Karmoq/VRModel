using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.HistorySystem;
using UnityEngine;

namespace KAR.VRModel.Tools
{
	public abstract class Tool : MonoBehaviour
	{

		public abstract void OnBeginAction();
		public abstract void OnUpdateAction();
		public abstract void OnCompleteAction();
	}
}