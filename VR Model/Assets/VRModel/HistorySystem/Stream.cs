using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;



namespace KAR.VRModel.HistorySystem
{
	[System.Serializable]
	public class Stream : ScriptableObject
	{
		public History history;

		[SerializeField] private List<Action> actions = new List<Action>();
		public Action currentAction;
		public int currentIndex => actions.IndexOf(currentAction);

		public void AddAction(Action action)
		{
			actions.Add(action);
			action.previousAction = currentAction;
			if (currentAction != null) currentAction.nextAction = action;
			currentAction = action;
			action.stream = this;
			EditorUtility.SetDirty(action);

			AssetDatabase.AddObjectToAsset(action, this);
		}

		public T AddAction<T>() where T : Action
		{
			T action = ScriptableObject.CreateInstance<T>();
			actions.Add(action);
			action.previousAction = currentAction;
			if (currentAction != null) currentAction.nextAction = action;
			currentAction = action;
			action.stream = this;
			AssetDatabase.AddObjectToAsset(action, this);
			return action;
		}

		public void Undo()
		{
			currentAction.Undo();
			currentAction = currentAction.previousAction;
		}

		public static Stream CreateStream(History history, string name, bool save = true)
		{
			Stream result = CreateInstance<Stream>();
			result.name = name;
			result.history = history;
			AssetDatabase.AddObjectToAsset(result, history);
			if (save) AssetDatabase.SaveAssets();
			return result;
		}
	}
}