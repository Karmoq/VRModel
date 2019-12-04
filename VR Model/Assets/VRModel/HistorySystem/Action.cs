using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using UnityEngine;


namespace KAR.VRModel.HistorySystem
{
	[System.Serializable]
	public abstract class Action : ScriptableObject
	{
		public Stream stream;
		public Model model => stream?.history?.model;
		public Action previousAction;
		public Action nextAction;

		public bool hasData = false;

		public abstract void Do();

		public abstract void Undo();
	}
}