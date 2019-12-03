using System.Collections.Generic;
using UnityEditor;
using KAR.VRModel.HistorySystem;
#if UNITY_EDITOR
using UnityEditor.Callbacks;
using UnityEngine;
#endif

namespace KAR.VRModel.Core
{
	public class Model : ScriptableObject
	{
		#region Files
		public GameObject prefab; // Prefab that can be used in scene
		public GameObject originalPrefab;
		public History history; // The current history of this file
		public List<SubModel> submodels = new List<SubModel>();

		/// <summary> Returns the save folder of the Model with the trailing '/' </summary>
		public string saveFolder
		{
			get
			{
				string path = AssetDatabase.GetAssetPath(this);
				int index = path.LastIndexOf('/');
				if (index == 0) throw new System.Exception("Path is not a valid folder path (no '/' found)");
				return path.Substring(0, index + 1);
			}
		}

		[OnOpenAssetAttribute(1)]
		public static bool OpenModel(int instanceID, int line)
		{
			Model model = EditorUtility.InstanceIDToObject(instanceID) as Model;
			if (model != null)
			{
				VRMController.singleton.LaunchPrefabMode(model);
				return true;
			}
			return false;
		}

		public static Model CreateModel(GameObject originalPrefab, bool createNewPrefab = true, bool createNewMeshes = true)
		{
			string savePath = EditorUtility.SaveFilePanelInProject("Create new VR Model", originalPrefab.name, "asset", "Create a new VR Model file"); // Get the save location for the new VR Model file
			if (savePath.Length == 0) return null; // Cancel if the path is invalid

			Model model = CreateInstance<Model>(); // Create a new Scriptable Object instance
			AssetDatabase.CreateAsset(model, savePath); // Create a new Asset out of it

			model.originalPrefab = originalPrefab;
			model.prefab = CreatePrefab(originalPrefab, model.saveFolder, originalPrefab.name);

			foreach (var transform in model.prefab.GetComponentsInChildren<Transform>())
			{
				if (transform.GetComponent<MeshFilter>() == null || transform.GetComponent<MeshRenderer>() == null) continue;
				Mesh mesh = transform.GetComponent<MeshFilter>().sharedMesh;

				SubModel submodel = null;
				foreach (var _submodel in model.submodels)
				{
					if (_submodel.mesh == mesh) submodel = _submodel;
				}

				if (submodel == null)
				{
					submodel = SubModel.Import(transform.gameObject, model, createNewMeshes);
					model.submodels.Add(submodel);
				}
			}

			AssetDatabase.SaveAssets();
			return model;
		}

		public static GameObject CreatePrefab(GameObject originalPrefab, string modelSaveFolder, string name)
		{
			// Validate the folder for the prefab
			if (!AssetDatabase.IsValidFolder(modelSaveFolder + "Prefab"))
			{
				AssetDatabase.CreateFolder(modelSaveFolder.TrimEnd('/'), "Prefab");
			}

			Object prefabInstance = PrefabUtility.InstantiatePrefab(originalPrefab); // Create a temporary instance
			GameObject newPrefab = PrefabUtility.SaveAsPrefabAsset(prefabInstance as GameObject, modelSaveFolder + "Prefab/" + name + ".prefab"); // Create the new prefab variant
			DestroyImmediate(prefabInstance); // Cleanup the temporary instance
			return newPrefab;
		}

		public void Recreate()
		{
			if (prefab != null) DestroyImmediate(prefab, true);
			for (int i = 0; i < submodels.Count; i++)
			{
				SubModel submodel = (SubModel)submodels[i];
				if (submodel.mesh != null) DestroyImmediate(submodel.mesh, true);
				AssetDatabase.RemoveObjectFromAsset(submodel);
			}
			submodels.Clear();

			if (history != null) DestroyImmediate(history, true);

			prefab = CreatePrefab(originalPrefab, saveFolder, name);

			foreach (var transform in prefab.GetComponentsInChildren<Transform>())
			{
				if (transform.GetComponent<MeshFilter>() == null || transform.GetComponent<MeshRenderer>() == null) continue;
				Mesh mesh = transform.GetComponent<MeshFilter>().sharedMesh;

				SubModel _submodel = null;
				foreach (var submodel in submodels)
				{
					if (submodel.mesh == mesh) _submodel = submodel;
				}

				if (_submodel == null)
				{
					_submodel = SubModel.Import(transform.gameObject, this);
					submodels.Add(_submodel);
				}
			}
		}


		public bool IsValid()
		{
			if (prefab == null) return false;
			return true;
		}
		#endregion

		#region Runtime only
		public ModelController modelController; // ModelController that holds all the controllers
		public GameObject instance;
		#endregion

		#region Load/Save
		public ModelController Load()
		{
			instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab); // Create an instance of the model prefab
			DisableBehaviourStates(); // Disable all behaviours that we do not want to run while editing

			modelController = ModelController.Create(this); // Create a modelController for editing

			// Create a new History if none is available
			if (history == null)
			{
				history = History.Create(saveFolder + "History/", this);
			}
			history.Load(); // Load the history

			modelController.Load(); // Load the controllers

			return modelController;
		}

		public void Save()
		{
			modelController.Save(); // Save the submodels

			// Cleanup the controller
			DestroyImmediate(modelController.gameObject);
			modelController = null;

			ResetBehaviourStates(); // Reset the states of all behaviours that were disabled at load

			PrefabUtility.ApplyPrefabInstance(instance, InteractionMode.AutomatedAction); // Apply all changes to the prefab of the model
			EditorUtility.SetDirty(prefab); // Not sure if this is necessary or if "ApplyPrefabInstance()" does this for us, so im just making it sure

			DestroyImmediate(instance); // Destroy the prefab instance for cleanup
			instance = null; // Reset the gameobject for cleanup

			AssetDatabase.SaveAssets(); // Save all Assets
		}

		public void ApplyToPrefab()
		{
			PrefabUtility.ApplyPrefabInstance(instance, InteractionMode.AutomatedAction); // Apply all changes to the prefab of the model
			EditorUtility.SetDirty(prefab); // Not sure if this is necessary or if "ApplyPrefabInstance()" does this for us, so im just making it sure
		}
		#endregion

		#region Behaviour States
		private List<BehaviourState> behaviourStates = new List<BehaviourState>();
		private void DisableBehaviourStates()
		{
			// Debug.Log("Disabled all Behaviours", gameObject);
			// Save all the behaviour states and then set them to false
			foreach (var behaviour in instance.GetComponentsInChildren<Behaviour>())
			{
				BehaviourState state = new BehaviourState(); // Create a new behaviourstate

				// Save the state
				state.behaviour = behaviour;
				state.enabled = behaviour.enabled;

				behaviour.enabled = false; // Disable the behaviour

				behaviourStates.Add(state); // Add it to the list
			}
		}

		private void ResetBehaviourStates()
		{
			// reset the states to the before-editing-state
			foreach (var state in behaviourStates)
			{
				state.behaviour.enabled = state.enabled;
			}
			behaviourStates.Clear(); // reset the list
		}
		#endregion
	}

	[System.Serializable]
	public struct BehaviourState
	{
		public Behaviour behaviour; // the behaviour (duh!)
		public bool enabled; // the state the behaviour had before editing
	}
}