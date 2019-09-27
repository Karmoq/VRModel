using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
#if UNITY_EDITOR
using UnityEngine;
#endif

namespace KAR.VRModel.Core
{
	public class Model : ScriptableObject
	{
		public GameObject prefab; // Prefab that can be used in scene

		public History history;



		#region Runtime only
		public GameObject gameObject; // GameObject Instance is used during modelling
		[SerializeField] private List<SubModel> subModels = new List<SubModel>();
		private List<BehaviourState> behaviourStates = new List<BehaviourState>();
		#endregion


		public static Model CreateModel(GameObject originalPrefab, bool createNewPrefab = true)
		{
			string savePath = EditorUtility.SaveFilePanelInProject("Create new VR Model", originalPrefab.name, "asset", "Create a new VR Model file");
			if (savePath.Length == 0) return null;

			Model model = CreateInstance<Model>();
			AssetDatabase.CreateAsset(model, savePath);

			int index = savePath.LastIndexOf('/');
			string saveFolder = savePath.Substring(0, index);

			if (createNewPrefab || PrefabUtility.GetPrefabAssetType(originalPrefab) == PrefabAssetType.Model)
			{
				if (!AssetDatabase.IsValidFolder(saveFolder + "/Prefab/"))
				{
					AssetDatabase.CreateFolder(saveFolder, "Prefab");
				}
				saveFolder = saveFolder + "/Prefab/";

				Object prefabInstance = PrefabUtility.InstantiatePrefab(originalPrefab);
				GameObject newPrefab = PrefabUtility.SaveAsPrefabAsset(prefabInstance as GameObject, saveFolder + model.name + ".prefab");
				DestroyImmediate(prefabInstance);
				model.prefab = newPrefab;
			}

			AssetDatabase.SaveAssets();
			return model;
		}



		public void LoadFromPrefab(bool disableBehaviours = true)
		{
			gameObject = (GameObject)PrefabUtility.InstantiatePrefab(prefab);

			foreach (var transform in gameObject.GetComponentsInChildren<Transform>())
			{
				GameObject subObject = transform.gameObject;
				SubModel subModel = new SubModel();
				subModel.Load(subObject, disableBehaviours);
				subModels.Add(subModel);
			}

			DisableBehaviourStates();
		}

		public void Save()
		{
			foreach (var subModel in subModels)
			{
				subModel.Save();
			}

			subModels.Clear();

			ResetBehaviourStates();

			PrefabUtility.ApplyObjectOverride(gameObject, AssetDatabase.GetAssetPath(prefab), InteractionMode.AutomatedAction);

			DestroyImmediate(gameObject);
			gameObject = null;

			AssetDatabase.SaveAssets();
		}


		#region Behaviour States
		private void DisableBehaviourStates()
		{
			Debug.Log("Disabled all Behaviours", gameObject);
			// Save all the behaviour states and then set them to false
			foreach (var behaviour in gameObject.GetComponentsInChildren<Behaviour>())
			{
				BehaviourState state = new BehaviourState();
				state.behaviour = behaviour;
				state.enabled = behaviour.enabled;
				behaviour.enabled = false;
			}
		}

		private void ResetBehaviourStates()
		{
			Debug.Log("Reset Behaviour States", gameObject);
			foreach (var state in behaviourStates)
			{
				state.behaviour.enabled = state.enabled;
			}
			behaviourStates.Clear();
		}
		#endregion
	}

	[System.Serializable]
	public struct BehaviourState
	{
		public bool enabled;
		public Behaviour behaviour;
	}

	[System.Serializable]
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