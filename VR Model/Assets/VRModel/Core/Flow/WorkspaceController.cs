using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace KAR.VRModel.Core
{
	public class WorkspaceController
	{
		public static string workspacePath = "VRModel Workspace";
		public static List<Model> loadedModels = new List<Model>();
		public static List<Model> GetAllModels()
		{
			List<Model> result = new List<Model>();
			string[] allModelPaths = AssetDatabase.FindAssets($"t:{typeof(Model).ToString()}");

			foreach (var path in allModelPaths)
			{
				Model model = AssetDatabase.LoadAssetAtPath<Model>(path);
				if (model != null)
				{
					result.Add(model);
					if (!loadedModels.Contains(model))
					{
						loadedModels.Add(model);
					}
				}
			}

			result.AddRange(loadedModels);
			result = result.Distinct().ToList();

			return result;
		}

		public static Model GetModel(MeshRenderer meshRenderer)
		{
			MeshFilter meshFilter = meshRenderer.GetComponent<MeshFilter>();
			foreach (var model in GetAllModels())
			{
				if (model.meshID == meshFilter.sharedMesh.GetInstanceID())
				{
					return model;
				}
			}
			Model newModel = Model.Create(meshRenderer, true);
			loadedModels.Add(newModel);
			return newModel;
		}

		public static Model GetModel(int meshID)
		{
			foreach (var model in GetAllModels())
			{
				if (model.meshID == meshID)
				{
					return model;
				}
			}
			return null;
		}
	}
}