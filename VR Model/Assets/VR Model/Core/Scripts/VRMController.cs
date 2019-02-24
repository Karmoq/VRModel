using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Formats.Fbx.Exporter;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.VRModel {

    public class VRMController : ScriptableObject
    {
        #region Singleton
        private static VRMController _singleton;
        public static VRMController singleton {
            get {
                if(_singleton == null) _singleton = Utility.ScriptableObjectUtility.Find<VRMController>("Assets/VR Model");
                if(_singleton == null) {
                    _singleton = CreateInstance<VRMController>();
                    AssetDatabase.CreateAsset(_singleton, "Assets/VR Model/VRM Controller.asset");
                    AssetDatabase.SaveAssets();
                    _singleton.name = "VRM Controller";
                    _singleton.hideFlags = HideFlags.None;

                }
                EditorApplication.playModeStateChanged -= OnPlayModeStateChange;
                EditorApplication.playModeStateChanged += OnPlayModeStateChange;
                return _singleton;
            }
        }
        #endregion
        
        #region Debug
        [SerializeField] private bool _debug = false;
        public static bool debug {
            get { return singleton._debug; }
            set { singleton._debug = value; }
        }
        #endregion
        
        /// <summary> For when the play mode changes </summary>
        public static void OnPlayModeStateChange(PlayModeStateChange state) {
            if(state == PlayModeStateChange.ExitingPlayMode) {
                singleton.CacheObject(singleton.objectToEditID);
            } else if (state == PlayModeStateChange.EnteredEditMode) {
                SaveHandler.SaveCachedObjects(singleton.cachedObjects);
            }
        }

        /// <summary> The ID of the currently selected object </summary>
        public int objectToEditID = 0;
        public List<CachedObject> cachedObjects = new List<CachedObject>();

        #region In edit mode
        /// <summary> Launch VR Model in play mode </summary>
        public static void Launch(GameObject objectToEdit) {
            #if UNITY_EDITOR
            _singleton.objectToEditID = objectToEdit.GetInstanceID();
            EditorApplication.isPlaying = true;
            #endif
        }
        
        #endregion



        #region In play mode
        /// <summary> Start after Launching </summary>
        private void LaunchPlayMode() {
            if(objectToEditID != 0) {
                singleton.LoadObject(objectToEditID);
            }
        }

        /// <summary> Load an object with given instanceID </summary>
        private void LoadObject(int instanceID) {
            GameObject objectToLoad = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
            if(objectToLoad == null) return;

            foreach(MeshRenderer renderer in objectToLoad.GetComponentsInChildren<MeshRenderer>()) {
                Model model = new Model(renderer, renderer.GetComponent<MeshFilter>());
                models.Add(model);
            }

            if(debug) Debug.Log("Loaded " + objectToLoad, objectToLoad);
        }

        private void CacheObject(int instanceID) {
            GameObject objectToCache = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
            if(objectToCache == null) return;

            GameObject cachedPrefab = PrefabUtility.SaveAsPrefabAsset(objectToCache, "Assets/VR Model/Cache/" + objectToCache.name + ".prefab");
            AssetDatabase.SaveAssets();
            if(cachedPrefab != null) {
                CachedObject cachedObject = new CachedObject(cachedPrefab, instanceID);
                cachedObjects.Add(cachedObject);
            }
        }
        #endregion


        #region Models
        /// <summary> The currently loaded Models </summary>        
        public List<Model> models = new List<Model>();
        #endregion
    }



    /// <summary> A Model represents a collection of a MeshRenderer, MeshFilter, the original mesh and a working copy mesh </summary>
    [System.Serializable]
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