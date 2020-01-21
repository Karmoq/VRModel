using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KAR.VRModel.Core
{
	public class SceneModeController : ModeController
	{
		#region [Singleton]
		private static SceneModeController _singleton;
		public static SceneModeController singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<SceneModeController>();
				return _singleton;
			}
		}
		#endregion

		private static Dictionary<int, GameObject> gameObjectInstanceIDs = new Dictionary<int, GameObject>();

		#region Static
		public static void Launch(SceneAsset sceneAsset)
		{
			OpenScene(sceneAsset);

			GameObject controllerPrefab = Resources.Load<GameObject>("VRModel SceneModeController");

			var controller = GameObject.Instantiate(controllerPrefab).GetComponent<SceneModeController>();

			EditorApplication.isPlaying = true;
		}


		public static void OnEnterEditMode() // Triggered when going back to editmode
		{
			if (singleton != null)
			{
				DestroyImmediate(singleton.gameObject);
			}

			ApplyCachedObjects();

			// ResetToPreviousScenes();
		}

		#region Apply Changes
		public static void ApplyCachedObjects()
		{
			LoadGameObjectInstanceIDs();

			foreach (var cachedGameObject in VRModelCache.singleton.cachedObjects)
			{
				GameObject sceneObject = GetSceneObjectWithInstanceID(cachedGameObject.instanceID);
				if (sceneObject != null)
				{
					ApplyCachedObject(cachedGameObject, sceneObject);
				}
				else
				{
					Debug.LogWarning($"Scene Object with instance ID {cachedGameObject.instanceID} not found");
				}
			}

			foreach (var cachedGameObject in VRModelCache.singleton.cachedObjects)
			{
				AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(cachedGameObject.prefab));
			}

			VRModelCache.singleton.cachedObjects.Clear();
			AssetDatabase.SaveAssets();
		}

		private static void ApplyCachedObject(SceneChangeUtility.CachedGameObject cachedGameObject, GameObject instance)
		{
			Undo.RecordObjects(new UnityEngine.Object[] { instance.transform, instance.GetComponent<MeshFilter>(), instance.GetComponent<MeshRenderer>() }, "Before Apply of  VRModel Scene Edit");

			#region Transform
			instance.transform.localPosition = cachedGameObject.prefab.transform.localPosition;
			instance.transform.localRotation = cachedGameObject.prefab.transform.localRotation;
			instance.transform.localScale = cachedGameObject.prefab.transform.localScale;
			#endregion

			#region MeshFilter
			var prefabMeshFilter = cachedGameObject.prefab.GetComponent<MeshFilter>();
			if (prefabMeshFilter != null)
			{
				var instanceMeshFilter = instance.GetComponent<MeshFilter>();
				if (instanceMeshFilter == null)
				{
					instanceMeshFilter = instance.AddComponent<MeshFilter>();
				}
				instanceMeshFilter.mesh = prefabMeshFilter.sharedMesh;
			}
			#endregion

			#region MeshRenderer
			var prefabMeshRenderer = cachedGameObject.prefab.GetComponent<MeshRenderer>();
			if (prefabMeshRenderer != null)
			{
				var instanceMeshRenderer = instance.GetComponent<MeshRenderer>();
				if (instanceMeshRenderer == null)
				{
					instanceMeshRenderer = instance.AddComponent<MeshRenderer>();
				}
				instanceMeshRenderer.materials = prefabMeshRenderer.sharedMaterials;
			}
			#endregion

			if (PrefabUtility.IsPartOfPrefabInstance(instance))
			{
				PrefabUtility.RecordPrefabInstancePropertyModifications(instance);
			}
		}

		private static void LoadGameObjectInstanceIDs()
		{
			gameObjectInstanceIDs.Clear();
			foreach (var root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
			{
				foreach (var transform in root.GetComponentsInChildren<Transform>())
				{
					gameObjectInstanceIDs.Add(transform.gameObject.GetInstanceID(), transform.gameObject);
				}
			}
		}

		private static GameObject GetSceneObjectWithInstanceID(int instanceID)
		{
			if (gameObjectInstanceIDs.ContainsKey(instanceID))
			{
				return gameObjectInstanceIDs[instanceID];
			}
			return null;
		}
		#endregion
		#endregion

		public Camera rigCamera;
		public float physicsStep = 0.1f;
		public DateTime nextPhysicsStep = DateTime.Now;

		public List<Model> models = new List<Model>();
		private List<ModelController> modelControllers = new List<ModelController>(); // The currently loaded modelcontrollers

		public void Start()
		{
			Time.timeScale = 0;
			Physics.autoSimulation = false;

			if (rigCamera == null)
			{
				rigCamera = GetComponentsInChildren<Camera>().First();
			}
			DisableCameras();
		}

		private void Update()
		{
			if (DateTime.Now > nextPhysicsStep)
			{
				Physics.Simulate(physicsStep);
				nextPhysicsStep = DateTime.Now.AddSeconds(physicsStep);
			}
		}

		public void Quit()
		{
			EditorApplication.isPlaying = false;
		}

		private void DisableCameras()
		{
			foreach (var camera in FindObjectsOfType<Camera>())
			{
				if (camera != rigCamera)
				{
					camera.gameObject.SetActive(false);
				}
			}
		}

		public ModelController LoadModel(MeshRenderer meshRenderer)
		{
			Model model = WorkspaceController.GetModel(meshRenderer);

			models.Add(model);

			ModelController modelController = ModelController.Create(model, meshRenderer.gameObject);
			modelControllers.Add(modelController);
			return modelController;
		}

		public ModelController GetModelController(int meshID)
		{
			foreach (var controller in modelControllers)
			{
				if (controller.model.meshID == meshID) return controller;
			}
			return null;
		}

		public List<ModelController> GetLoadedModelControllers() => modelControllers;
	}
}