using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace KAR.VRModel
{
	[System.Serializable]
	public class Model
	{
		public GameObject gameObject;
		public List<SubModel> subModels = new List<SubModel>();
		public string name => gameObject.name;
		public void Load(GameObject _gameObject, bool disableBehaviours = true)
		{
			gameObject = _gameObject;

			foreach (var transform in gameObject.GetComponentsInChildren<Transform>())
			{
				GameObject subObject = transform.gameObject;
				subModels.Add(new SubModel(subObject, disableBehaviours));
			}
		}
	}

	public class SubModel
	{
		public GameObject gameObject;
		public MeshRenderer meshRenderer;
		public MeshFilter meshFilter;

		private Dictionary<Behaviour, bool> defaultBehaviourStates = new Dictionary<Behaviour, bool>();
		public SubModel(GameObject _gameObject, bool disableBehaviours = true)
		{
			gameObject = _gameObject;
			meshRenderer = gameObject.GetComponent<MeshRenderer>();
			meshFilter = gameObject.GetComponent<MeshFilter>();

			if (disableBehaviours)
			{
				DisableBehaviours();
			}
		}

		#region Behaviour State
		private void DisableBehaviours()
		{
			foreach (var behaviour in gameObject.GetComponents<Behaviour>())
			{
				defaultBehaviourStates.Add(behaviour, behaviour.enabled);
				behaviour.enabled = false;
			}
		}
		private void ResetBehaviourStates()
		{
			foreach (var entry in defaultBehaviourStates)
			{
				entry.Key.enabled = entry.Value;
			}
			defaultBehaviourStates.Clear();
		}
		#endregion
	}
}