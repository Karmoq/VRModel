using System.Collections;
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

		public void AddAction(Action action)
		{
			actions.Add(action);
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