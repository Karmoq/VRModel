using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.VRModel.Core
{
	public class VRMController : ScriptableObject
	{
		#region Singleton
		private static VRMController _singleton;
		public static VRMController singleton
		{
			get
			{
				if (_singleton == null) _singleton = Utility.ScriptableObjectUtility.Find<VRMController>("Assets/VR Model");
				if (_singleton == null)
				{
					_singleton = CreateInstance<VRMController>();
					AssetDatabase.CreateAsset(_singleton, "Assets/VR Model/VRM Controller.asset");
					AssetDatabase.SaveAssets();
					_singleton.name = "VRM Controller";
					_singleton.hideFlags = HideFlags.None;
				}
				EditorApplication.playModeStateChanged -= OnPlayModeStateChange;
				EditorApplication.playModeStateChanged += OnPlayModeStateChange;
				return _singleton;
			}
		}
		#endregion

		/// <summary> Checks Play mode changes and triggers accordingly </summary>
		public static void OnPlayModeStateChange(PlayModeStateChange state)
		{
			if (state == PlayModeStateChange.ExitingPlayMode)
			{
				CacheHandler.CacheObjects(singleton.selectionIDs.ToArray());
			}
			else if (state == PlayModeStateChange.EnteredEditMode)
			{
				if (CacheHandler.cachedObjects.Count > 0)
				{
					SaveHandler.SaveCachedObjects(CacheHandler.cachedObjects);
					CacheHandler.Clear();
				}
			}
		}

		/// <summary> The ID of the currently selected object </summary>
		public List<int> selectionIDs = new List<int>();



		/// <summary> Launch VR Model in play mode </summary>
		public static void Launch(params GameObject[] gameObjects)
		{
#if UNITY_EDITOR
			_singleton.selectionIDs.Clear();
			foreach (GameObject gameObject in gameObjects)
			{
				_singleton.selectionIDs.Add(gameObject.GetInstanceID());
			}
			EditorApplication.isPlaying = true;
#endif
		}

		/// <summary> Go into playmode and load the selected objects </summary>
		private void LaunchPlayMode()
		{
			foreach (int gameObjectID in selectionIDs)
			{
				singleton.LoadObject(gameObjectID);
			}
		}

		/// <summary> Load an object with given instanceID </summary>
		private void LoadObject(int instanceID)
		{
			GameObject objectToLoad = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
			if (objectToLoad == null) return;

			foreach (MeshRenderer renderer in objectToLoad.GetComponentsInChildren<MeshRenderer>())
			{
				Model model = new Model(renderer, renderer.GetComponent<MeshFilter>());
				models.Add(model);
			}

			Debug.Log("VRMController: Loaded " + objectToLoad, objectToLoad);
		}



		/// <summary> The currently loaded Models </summary>
		public List<Model> models = new List<Model>();
	}



	/// <summary> A Model represents a collection of a MeshRenderer, MeshFilter, the original mesh and a working copy mesh </summary>
	[System.Serializable]
	public class Model
	{
		public Model(MeshRenderer meshRenderer, MeshFilter meshFilter)
		{
			renderer = meshRenderer;
			filter = meshFilter;
			originalMesh = filter.sharedMesh;
			workingMesh = MeshUtility.Copy(originalMesh, originalMesh.name + " - working copy");
		}
		public MeshRenderer renderer;
		public MeshFilter filter;
		public readonly Mesh originalMesh;
		public Mesh workingMesh;
	}
}