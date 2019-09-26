using System.Collections;
using System.Collections.Generic;
using UnityEngine;




public class History : ScriptableObject
{
	public Stream mainStream;
	public List<Stream> streams = new List<Stream>();

	public static void Create()
	{

	}


	[System.Serializable]
	public class Stream
	{
		public History history;
		public Action parent;


		[SerializeField] private List<Action> actions = new List<Action>();

		public void AddAction(Action action)
		{
			actions.Add(action);
		}
	}
}
