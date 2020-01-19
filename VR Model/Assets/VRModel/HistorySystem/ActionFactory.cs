using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.HistorySystem
{
	public class ActionFactory
	{

	}

	public abstract class ActionFactory<T> where T : Action
	{
		public bool hasData = false;

		public void CreateNewAction()
		{
			T action = ScriptableObject.CreateInstance<T>();
		}

		public abstract void SendToHistory();
	}
}