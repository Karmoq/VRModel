using System;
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
		public List<SubModelController> submodelControllers = new List<SubModelController>();
		public GameObject instanceObject => model.instance;
		public static ModelController Create(Model _model)
		{
			ModelController result = new GameObject(_model.name + " - Controller").AddComponent<ModelController>();
			result.model = _model;
			return result;
		}


		#region Save/Load
		public void Load()
		{
			#region Create SubmodelControllers
			foreach (var transform in instanceObject.GetComponentsInChildren<Transform>())
			{
				if (transform.GetComponent<MeshFilter>() == null || transform.GetComponent<MeshRenderer>() == null) continue; // Skip if the child is not eligible for a submodel

				SubModelController subModel = SubModelController.Create(this, transform.gameObject);
				AddSubModelController(subModel);
			}

			// Load SubModels
			foreach (var subModel in submodelControllers)
			{
				subModel.Load();
			}
			#endregion
		}

		public void Save()
		{
			foreach (var submodelController in submodelControllers)
			{
				submodelController.Save();
			}
		}

		public Bounds GetBounds()
		{
			Bounds bounds = new Bounds();
			if (instanceObject != null)
			{
				foreach (var renderer in instanceObject.GetComponentsInChildren<MeshRenderer>())
				{
					bounds.Encapsulate(renderer.bounds);
				}
			}
			return bounds;
		}
		#endregion


		#region SubModelControllers
		public void AddSubModelController(SubModelController controller)
		{
			submodelControllers.Add(controller);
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
				foreach (var submodelController in submodelControllers)
				{
					submodelController.OnControlPanelGUI();
				}
			}
		}


		#endregion

	}
}