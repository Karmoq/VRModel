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
            
            edit = EditorGUILayout.Toggle(edit);
            if(Selection.activeGameObject != null) {
                if(GUILayout.Button("Edit in VR...")) {
                    VRMController.Launch(Selection.activeGameObject);
                }
            }


            if(VRMController.singleton != null) {
                


                foreach(Model model in VRMController.singleton.models) {
                    if(edit)
                        model.workingMesh.name = EditorGUILayout.TextField("Mesh", model.workingMesh.name);
                    else
                        GUILayout.Label("Mesh \t" + model.workingMesh.name);
                }
            }
        }

        public void OnInspectorUpdate() {
            Repaint();
        }
    }
}