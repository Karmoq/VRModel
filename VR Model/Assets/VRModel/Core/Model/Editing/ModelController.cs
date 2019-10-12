using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;


namespace KAR.VRModel.Core
{
	public class ModelController : MonoBehaviour
	{
		public Model model;
		public List<SubModelController> subModelControllers = new List<SubModelController>();
		public GameObject instance => model.instance;
		public static ModelController Create(Model _model)
		{
			ModelController result = new GameObject(_model.name + " - Controller").AddComponent<ModelController>();
			result.model = _model;
			return result;
		}

		#region Save/Load
		public void Load()
		{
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
		}

		public void Save()
		{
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