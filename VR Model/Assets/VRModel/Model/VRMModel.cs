using System.Collections;
using System.Collections.Generic;
using UnityEditor;
#if UNITY_EDITOR
using UnityEngine;
#endif

namespace KAR.VRModel
{
	[System.Serializable]
	public class Model
	{
		public GameObject prefab;
		public GameObject gameObject;
		[SerializeField] private List<SubModel> subModels = new List<SubModel>();
		public string name => gameObject.name;
		public void LoadFromPrefab(GameObject _prefab, bool disableBehaviours = true)
		{
			prefab = _prefab;

			gameObject = (GameObject)PrefabUtility.InstantiatePrefab(prefab);

			foreach (var transform in gameObject.GetComponentsInChildren<Transform>())
			{
				GameObject subObject = transform.gameObject;
				SubModel subModel = new SubModel();
				subModel.Load(subObject, disableBehaviours);
				subModels.Add(subModel);
			}
		}

		public void Save()
		{
			foreach (var subModel in subModels)
			{
				subModel.Save();
			}

			PrefabUtility.ApplyPrefabInstance(gameObject, InteractionMode.AutomatedAction);
			AssetDatabase.SaveAssets();
		}
	}

	public class SubModel
	{
		public GameObject gameObject;
		public MeshRenderer meshRenderer;
		public MeshFilter meshFilter;
		public Mesh originalMesh;
		public Mesh workingCopy;

		private Dictionary<Behaviour, bool> defaultBehaviourStates = new Dictionary<Behaviour, bool>();

		public void Load(GameObject _gameObject, bool disableBehaviours = true)
		{
			gameObject = _gameObject;
			meshRenderer = gameObject.GetComponent<MeshRenderer>();
			meshFilter = gameObject.GetComponent<MeshFilter>();

			if (disableBehaviours)
			{
				DisableBehaviours();
			}
		}

		public void Save()
		{
			ResetBehaviourStates();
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