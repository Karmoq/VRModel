using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using KAR.VRModel.Core;

namespace KAR.VRModel.Editor
{
	public class VRMEditorWindow : EditorWindow
	{

		public static VRMEditorWindow window;

		[MenuItem("VR Model/Editor...")]
		public static void Open()
		{
			window = GetWindow<VRMEditorWindow>("VR Model");
		}


		public bool edit = false;
		public void OnGUI()
		{
			GUILayout.Label("VR Model");


			edit = EditorGUILayout.Toggle("Edit", edit);
			VRMController.debug = EditorGUILayout.Toggle("Debug", VRMController.debug);
			if (Selection.gameObjects.Length > 0)
			{
				if (GUILayout.Button("Edit in VR..."))
				{
					VRMController.Launch(Selection.gameObjects);
				}
			}

			foreach (GameObject objectToEdit in Selection.gameObjects)
			{
				EditorGUILayout.LabelField(objectToEdit.name);
				EditorGUILayout.LabelField("Renderers: \t" + objectToEdit.GetComponentsInChildren<MeshRenderer>().Length);
			}

			foreach (Model model in VRMController.singleton.models)
			{
				if (edit)
					model.workingMesh.name = EditorGUILayout.TextField("Mesh", model.workingMesh.name);
				else
					GUILayout.Label("Mesh \t" + model.workingMesh.name);
			}
		}

		public void OnInspectorUpdate()
		{
			Repaint();
		}
	}
}