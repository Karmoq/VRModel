using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.HistorySystem;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;


namespace KAR.VRModel.Core
{
	public class ModelController : MonoBehaviour
	{
		public Model model;
		public List<SubModelController> subModelControllers = new List<SubModelController>();
		public HistoryController historyController;
		public GameObject instance => model.instance;
		public static ModelController Create(Model _model)
		{
			ModelController result = new GameObject(_model.name + " - Controller").AddComponent<ModelController>();
			result.model = _model;
			return result;
		}

		public Vector3 preLoadPosition;
		public Quaternion preLoadRotation;
		public Vector3 preLoadScale;

		#region Save/Load
		public void Load()
		{
			// Cache the transform settings to prevent resizing when editing
			preLoadPosition = instance.transform.position;
			preLoadRotation = instance.transform.rotation;
			preLoadScale = instance.transform.localScale;


			#region Shrink object for editing
			Bounds bounds = new Bounds();
			foreach (var renderer in instance.GetComponentsInChildren<Renderer>())
			{
				bounds.Encapsulate(renderer.bounds);
			}

			float maxSize = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
			if (maxSize != 0)
			{
				instance.transform.localScale *= 1 / maxSize;
			}

			instance.transform.position = Vector3.up * 1;
			#endregion

			historyController = gameObject.AddComponent<HistoryController>();
			historyController.Load(model);

			#region Create SubmodelControllers
			foreach (var transform in instance.GetComponentsInChildren<Transform>())
			{
				if (transform.GetComponent<MeshFilter>() == null || transform.GetComponent<MeshRenderer>() == null) continue; // Skip if the child is not eligible for a submodel

				SubModelController subModel = SubModelController.Create(this, transform.gameObject);
				AddSubModelController(subModel);
			}

			// Load SubModels
			foreach (var subModel in subModelControllers)
			{
				subModel.Load();
			}
			#endregion
		}

		public void Save()
		{
			// Reapply the transform settings from before loading
			instance.transform.position = preLoadPosition;
			instance.transform.rotation = preLoadRotation;
			instance.transform.localScale = preLoadScale;

			foreach (var subModel in subModelControllers)
			{
				subModel.Save();
			}
		}
		#endregion


		#region SubModelControllers
		public void AddSubModelController(SubModelController controller)
		{
			subModelControllers.Add(controller);
			controller.transform.SetParent(transform);
		}
		#endregion

		[Button]
		public void ApplyToPrefab()
		{
			model.ApplyToPrefab();
			AssetDatabase.SaveAssets();
		}


		#region Editor
		public void OnControlPanelGUI()
		{
			EditorGUILayout.LabelField(model.name);
			using (new EditorGUI.IndentLevelScope())
			{
				foreach (var submodelController in subModelControllers)
				{
					submodelController.OnControlPanelGUI();
				}
			}
		}


		#endregion

	}
}