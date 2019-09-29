using System.Collections;
using System.Collections.Generic;
using System.IO;
using KAR.Utility;
using UnityEditor;
using UnityEngine;




namespace KAR.VRModel.HistorySystem
{
	public class History : ScriptableObject
	{
		public Stream mainStream;
		public List<Stream> streams = new List<Stream>();


		public void Load()
		{
			LoadMainStream();
		}


		private void LoadMainStream()
		{
			if (mainStream == null)
			{
				mainStream = Stream.CreateStream(ScriptableObjectUtility.GetAssetFolder(this) + "/Streams/", "Main Stream", true);
				mainStream.history = this;
			}
		}

		public static History Create(string path)
		{
			History history = CreateInstance<History>();

			if (!Directory.Exists(path)) Directory.CreateDirectory(path);

			AssetDatabase.CreateAsset(history, path + "History.asset");

			history.mainStream = Stream.CreateStream(path + "Streams/", "Main Stream", false);
			history.mainStream.history = history;

			AssetDatabase.SaveAssets();
			return history;
		}

	}
}