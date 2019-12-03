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
		public Action parent;

		[SerializeField] private List<Action> actions = new List<Action>();
		public Action currentAction;

		public void AddAction(Action action)
		{
			actions.Add(action);
			action.previousAction = currentAction;
			if (currentAction != null) currentAction.nextAction = action;
			currentAction = action;
			action.stream = this;

			AssetDatabase.AddObjectToAsset(action, this);

			History.globalHistory.Add(action);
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

			History.globalHistory.Add(action);
			return action;
		}

		public void Undo()
		{
			currentAction.Undo();
			currentAction = currentAction.previousAction;
		}

		public static Stream CreateStream(string path, string name, bool save = true)
		{
			if (!Directory.Exists(path)) Directory.CreateDirectory(path);

			Stream result = CreateInstance<Stream>();
			result.name = name;
			AssetDatabase.CreateAsset(result, path + name + ".asset");

			AssetDatabase.SaveAssets();
			return result;
		}
	}
}