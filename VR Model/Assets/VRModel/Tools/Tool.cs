using System;
using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.HistorySystem;
using UnityEngine;

namespace KAR.VRModel.Tools
{
	public abstract class Tool : MonoBehaviour
	{
		public abstract void OnBeginAction();
		public virtual void OnUpdateAction() { }
		public abstract void OnCompleteAction();
		public virtual void OnAxisChange(Vector2 position, Vector2 delta) { }

		public virtual void OnAxisPress(bool newState) { }
	}
}