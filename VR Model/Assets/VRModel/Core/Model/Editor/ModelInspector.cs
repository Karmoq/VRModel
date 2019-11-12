using System.Collections.Generic;
using KAR.Utility;
using KAR.VRModel.HistorySystem;
using UnityEditor;
using UnityEngine;


namespace KAR.VRModel.Core
{
#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(Model))]
	public class ModelEditor : Editor
	{
		public Model instance;
		public override void OnInspectorGUI()
		{
			instance = target as Model;

			using (var check = new EditorGUI.ChangeCheckScope())
			{
				EditorGUILayout.LabelField("VR Model - " + (instance.prefab != null ? instance.prefab.name : "Missing Prefab"));

				EditorGUILayout.LabelField("Files");
				using (new EditorGUILayout.VerticalScope())
				{
					using (new EditorGUI.IndentLevelScope())
					{
						instance.prefab = EditorGUILayout.ObjectField("Prefab", instance.prefab, typeof(GameObject), false) as GameObject;
						instance.history = EditorGUILayout.ObjectField("History File", instance.history, typeof(History), false) as History;

						EditorGUILayout.LabelField("Meshes");
						using (new EditorGUI.IndentLevelScope())
						{
							for (int i = 0; i < instance.meshes.Count; i++)
							{
								Mesh mesh = EditorGUILayout.ObjectField("Mesh " + instance.meshes[i].name, instance.meshes[i], typeof(Mesh), false) as Mesh;
								if (mesh != instance.meshes[i])
								{
									instance.meshes[i] = mesh;
								}
							}

							Mesh newMesh = EditorGUILayout.ObjectField("Add Mesh", null, typeof(Mesh), false) as Mesh;
							if (newMesh != null)
							{
								instance.meshes.Add(newMesh);
							}
						}
					}
				}


				if (EditorApplication.isPlaying)
				{
					using (new EditorGUILayout.VerticalScope())
					{
						EditorGUILayout.LabelField("Runtime Variables");

						EditorGUILayout.LabelField("Meshes (" + instance.meshes.Count + ")");
						using (new EditorGUI.IndentLevelScope())
						{
							foreach (var mesh in instance.meshes)
							{
								if (GUILayout.Button(mesh.name))
								{
									Selection.activeObject = mesh;
								}
							}

							if (instance.modelController != null && instance.modelController.subModelControllers != null)
							{
								foreach (var submodel in instance.modelController.subModelControllers)
								{
									submodel.OnInspectorGUI();
								}
							}
						}
					}
				}
				else
				{
					if (GUILayout.Button("Recreate"))
					{
						instance.Recreate();
						AssetDatabase.SaveAssets();
					}
				}


				if (check.changed)
				{
					EditorUtility.SetDirty(instance);
				}
			}
		}




		public void OnSceneGUI()
		{
		}
	}
#endif
}