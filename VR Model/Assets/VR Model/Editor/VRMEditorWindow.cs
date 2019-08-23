using UnityEngine;
using UnityEditor;
using KAR.VRModel.Core;

namespace KAR.VRModel.Editor
{
	public class VRMEditorWindow : EditorWindow
	{

		public static VRMEditorWindow window;

		[MenuItem("VR Model/Controller")]
		public static void Open()
		{
			window = GetWindow<VRMEditorWindow>("VR Model");
		}

		public GameObject[] selection => Selection.gameObjects;

		public bool edit = false;
		public void OnGUI()
		{
			GUILayout.Label("VR Model");

			edit = EditorGUILayout.Toggle("Edit", edit);
			if (Selection.gameObjects.Length > 0)
			{
				if (GUILayout.Button("Edit in PlayMode"))
				{
					VRMController.Launch(selection);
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