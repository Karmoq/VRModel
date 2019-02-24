using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace KAR.VRModel.Editor {
    public class VRMEditorWindow : EditorWindow
    {
        
        public static VRMEditorWindow window;

        [MenuItem("VR Model/Editor...")]
        public static void Open() {
            window = GetWindow<VRMEditorWindow>("VR Model");
        }


        public bool edit = false;
        public void OnGUI() {
            GUILayout.Label("VR Model");
            

            edit = EditorGUILayout.Toggle("Edit", edit);
            VRMController.debug = EditorGUILayout.Toggle("Debug", VRMController.debug);
            if(Selection.activeGameObject != null) {
                if(GUILayout.Button("Edit in VR...")) {
                    VRMController.Launch(Selection.activeGameObject);
                }
            }

            GameObject objectToEdit = EditorUtility.InstanceIDToObject(VRMController.singleton.objectToEditID) as GameObject;
            if(objectToEdit != null) {
                EditorGUILayout.LabelField(objectToEdit.name);
                EditorGUILayout.LabelField("Renderers: \t" + objectToEdit.GetComponentsInChildren<MeshRenderer>().Length);
            }

            foreach(Model model in VRMController.singleton.models) {
                if(edit)
                    model.workingMesh.name = EditorGUILayout.TextField("Mesh", model.workingMesh.name);
                else
                    GUILayout.Label("Mesh \t" + model.workingMesh.name);
            }
        }

        public void OnInspectorUpdate() {

            if(Selection.activeGameObject != null) {
                VRMController.singleton.objectToEditID = Selection.activeGameObject.GetInstanceID();
            } else {
                VRMController.singleton.objectToEditID = 0;
            }
            Repaint();
        }
    }
}