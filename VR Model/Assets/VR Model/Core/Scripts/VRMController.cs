using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.VRModel {
    public class VRMController
    {
        #region Singleton
        private static VRMController _singleton;
        public static VRMController singleton {
            get {
                if(_singleton == null) _singleton = new VRMController();
                return _singleton;
            }
        }
        #endregion


        /// <summary> Launch VR Model in play mode </summary>
        public static void Launch(GameObject objectToEdit) {
            #if UNITY_EDITOR
            EditorApplication.isPlaying = true;
            EditorApplication.playModeStateChanged += OnPlayModeStateChange;


            if(objectToEdit != null)
                singleton.LoadObject(objectToEdit);
            #endif
        }

        /// <summary> Load an object </summary>
        private void LoadObject(GameObject objectToLoad) {
            foreach(MeshRenderer renderer in objectToLoad.GetComponentsInChildren<MeshRenderer>()) {
                Model model = new Model(renderer, renderer.GetComponent<MeshFilter>());
                models.Add(model);
            }
        }

        /// <summary> The currently loaded Models </summary>        
        public List<Model> models = new List<Model>();

        public static void OnPlayModeStateChange(PlayModeStateChange state) {

        }
    }



    /// <summary> A Model represents a collection of a MeshRenderer, MeshFilter, the original mesh and a working copy mesh </summary>
    public struct Model {
        public Model(MeshRenderer meshRenderer, MeshFilter meshFilter) {
            renderer = meshRenderer;
            filter = meshFilter;
            originalMesh = filter.sharedMesh;
            workingMesh = MeshUtility.Copy(originalMesh, originalMesh.name + " - working copy");
        }

        public MeshRenderer renderer;
        public MeshFilter filter;
        public readonly Mesh originalMesh;
        public Mesh workingMesh;
    }
}