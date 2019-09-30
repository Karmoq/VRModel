using System.Collections.Generic;
using System.IO;
using KAR.VRModel.Meshes.Vertices;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace KAR.VRModel.Core
{
    [System.Serializable]
    public class SubModelController : MonoBehaviour
    {
        #region General Information
        public Model model; // The model this submodel belongs to
        public GameObject instanceObject; // The gameObject instance that this submodel is editing
        public MeshRenderer meshRenderer; // The Mesh Renderer of this submodel
        public MeshFilter meshFilter; // The Mesh filter of this submodel
        public Mesh mesh; // The mesh that we can edit
        public bool isExternalMesh; // If the mesh that this meshRenderer currently is referencing is an external mesh (not save internally in the "Meshes" folder)
        public bool editedMesh = true; // Was the mesh edited (for checking if the mesh has to be saved)
        #endregion

        /// <summary> Creates a new SubModelController from a gameObject </summary>
        public static SubModelController Create(ModelController controller, GameObject gameObject)
        {
            SubModelController result = new GameObject(gameObject.name + " - Controller").AddComponent<SubModelController>();
            result.model = controller.model;
            result.instanceObject = gameObject;
            result.meshRenderer = gameObject.GetComponent<MeshRenderer>();
            result.meshFilter = gameObject.GetComponent<MeshFilter>();
            return result;
        }

        public void Update()
        {
            transform.position = instanceObject.transform.position;
            transform.rotation = instanceObject.transform.rotation;
            transform.localScale = instanceObject.transform.localScale;
        }

        #region Load & Save
        public void Load()
        {
            isExternalMesh = !model.meshes.Contains(meshFilter.sharedMesh);

            if (isExternalMesh)
            {
                mesh = Mesh.Instantiate(meshFilter.sharedMesh);
                meshFilter.sharedMesh = mesh;
            }
            else
            {
                mesh = meshFilter.sharedMesh;
            }

            LoadVertices();
        }

        public void Save()
        {
            if (editedMesh)
            {
                SaveMesh();
            }
        }

        public void SaveMesh()
        {
            string modelFolder = model.saveFolder + "Meshes/";

            if (!Directory.Exists(modelFolder)) Directory.CreateDirectory(modelFolder);

            if (isExternalMesh) // if the mesh we edited was external, we have to create a new asset for it
            {
                AssetDatabase.CreateAsset(mesh, modelFolder + mesh.name + ".mesh");
                model.meshes.Add(mesh);
            } // otherwise, AssetDatabase.SaveAssets should save the internal mesh
        }
        #endregion

        #region Editing
        #region Vertices
        public VertexManager vertexManager;
        /// <summary> The VertexControllers of this submodel </summary>
        private void LoadVertices()
        {
            if (vertexManager == null)
            {
                vertexManager = gameObject.AddComponent<VertexManager>();
                vertexManager.subModelController = this;
            }

            vertexManager.Load(mesh);
        }

        public void OnVertexEdit(VertexController controller)
        {
            List<Vector3> vertices = new List<Vector3>();
            mesh.GetVertices(vertices);

            foreach (int index in controller.indices)
            {
                vertices[index] = controller.GetLocalPosition(); // Apply the edit of the vertexController to the mesh
                Debug.Log("SetVertex at " + index);
            }
            mesh.SetVertices(vertices);
            editedMesh = true;
        }
        #endregion


        #region Other
        [Button]
        public void RecalculateNormals()
        {
            mesh.RecalculateNormals();
        }
        #endregion
        #endregion




        #region Editor
#if UNITY_EDITOR
        public void OnGUI()
        {
            EditorGUILayout.LabelField(instanceObject.name);
            using (new EditorGUI.IndentLevelScope())
            {
                using (new EditorGUILayout.HorizontalScope()) // Game Object
                {
                    if (GUILayout.Button(instanceObject.name))
                    {
                        Selection.activeObject = instanceObject;
                    }
                }

                using (new EditorGUILayout.HorizontalScope()) // Mesh
                {
                    if (GUILayout.Button(mesh.name))
                    {
                        EditorGUIUtility.PingObject(mesh);
                    }
                    if (GUILayout.Button("Select", GUILayout.MaxWidth(100)))
                    {
                        Selection.activeObject = mesh;
                    }
                }
            }
        }
#endif
        #endregion
    }
}