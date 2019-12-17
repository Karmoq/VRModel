using System.Collections;
using System.Collections.Generic;
using System.IO;
using KAR.Utility;
using KAR.VRModel.Core;
using UnityEditor;
using UnityEngine;




namespace KAR.VRModel.HistorySystem
{
	public class History : ScriptableObject
	{
		public Model model;
		public Stream mainStream;
		public List<Stream> streams = new List<Stream>();

		public static List<Action> globalHistory = new List<Action>(); // Used when clicking the back button, for deciding which action to undo (runtime only)

		public void Load()
		{
			LoadMainStream();
		}

		private void LoadMainStream()
		{
			if (mainStream == null)
			{
				mainStream = Stream.CreateStream(AssetUtility.GetAssetFolder(this) + "/Streams/", "Main Stream", true);
				mainStream.history = this;
			}
		}

		public static History Create(Model model)
		{
			History history = CreateInstance<History>();
			history.model = model;
			string path = AssetDatabase.GetAssetPath(model);
			path = path.Substring(0, path.LastIndexOf('/'));

			if (!Directory.Exists(path)) Directory.CreateDirectory(path);

			AssetDatabase.CreateAsset(history, path + "History.asset");

			history.mainStream = Stream.CreateStream(path + "Streams/", "Main Stream", false);
			history.mainStream.history = history;

			AssetDatabase.SaveAssets();
			return history;
		}

		/// <summary> Takes the last item in globalHistory and calls Undo on its stream </summary>
		public static void Undo()
		{
			int index = globalHistory.Count - 1;
			if (index >= 0)
			{
				Action action = globalHistory[index];
				action.stream.Undo();
				globalHistory.RemoveAt(index);
			}
		}
	}
}