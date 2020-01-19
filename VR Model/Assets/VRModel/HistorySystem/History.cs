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

		[SerializeField] private Stream _mainStream;
		public Stream mainStream
		{
			get
			{
				if (_mainStream == null)
				{
					_mainStream = Stream.CreateStream(this, "Main History Stream");
				}
				return _mainStream;
			}
		}
		public List<Stream> streams = new List<Stream>();

		private static List<Action[]> globalHistory = new List<Action[]>(); // Used when clicking the back button, for deciding which action to undo (runtime only)

		public static void AddToGlobalHistory(params Action[] actions)
		{
			globalHistory.Add(actions);
		}

		/// <summary> Takes the last item in globalHistory and calls Undo on its stream </summary>
		public static void Undo()
		{
			int index = globalHistory.Count - 1;
			if (index >= 0)
			{
				Action[] actions = globalHistory[index];
				foreach (var action in actions)
				{
					action?.stream.Undo();
				}
				globalHistory.RemoveAt(index);
			}
		}
	}
}