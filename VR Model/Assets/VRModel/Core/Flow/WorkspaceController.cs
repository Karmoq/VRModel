using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KAR.VRModel.Core
{
	public class WorkspaceController
	{
		public static string workspacePath = "VRModel Workspace";
		public static List<Model> GetAllModels()
		{
			List<Model> result = new List<Model>();
			string[] allModelPaths = AssetDatabase.FindAssets("t:KAR.VRModel.VRModelMesh");
			foreach (var path in allModelPaths)
			{
				result.Add(AssetDatabase.LoadAssetAtPath<Model>(path));
			}
			return result;
		}

		public static Model GetModelMesh(MeshRenderer meshRenderer)
		{
			MeshFilter meshFilter = meshRenderer.GetComponent<MeshFilter>();
			foreach (var modelMesh in GetAllModels())
			{
				if (modelMesh.meshID == meshFilter.sharedMesh.GetInstanceID())
				{
					return modelMesh;
				}
			}
			return Model.Create(meshRenderer, true);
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