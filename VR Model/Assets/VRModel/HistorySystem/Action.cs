using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace KAR.VRModel.HistorySystem
{
	[System.Serializable]
	public abstract class Action : ScriptableObject
	{
		public Stream stream;
		public Action previousAction;
		public Action nextAction;


		public abstract void Do();

		public abstract void Undo();
	}
}