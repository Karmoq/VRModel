using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Collections;
using Unity.Entities;
using UnityEditor;
using UnityEngine;

namespace KAR.VRModel.Core
{
	/// <summary>
	/// This class is responsible for the runtime management of the instanced submodel.
	/// It handles the meshController and loading and saving of the submodel.
	/// It synchronizes its transform with the instance gameObject.

	/// </summary>
	[System.Serializable]
	public class SubModelController : MonoBehaviour
	{
		#region General Information
		public SubModel submodel; // The submodel this controller belongs to
		public GameObject instanceObject; // The gameObject instance that this submodel is editing

		#endregion

		#region Controllers & Managers
		public MeshController meshController; // Controls all the edits done to the mesh

		#endregion

		#region Prefab States
		// This is a collection of states that should be tracked to prevent unwanted state changes in the prefab
		public bool meshRendererEnabled = true;
		#endregion

		/// <summary> Creates a new SubModelController from a gameObject </summary>
		public static SubModelController Create(ModelController controller, GameObject submodelObject)
		{
			SubModelController result = new GameObject(submodelObject.name + " - Controller").AddComponent<SubModelController>();
			Mesh mesh = submodelObject.GetComponent<MeshFilter>().sharedMesh;
			foreach (var submodel in controller.model.submodels)
			{
				if (submodel.mesh == mesh)
				{
					result.submodel = submodel;
				}
			}

			if (result.submodel == null)
			{
				result.submodel = SubModel.Import(submodelObject, controller.model);
			}

			result.instanceObject = submodelObject;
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
			meshController = MeshController.Create(this);
			meshController.Load();
		}

		public void Save()
		{
			SaveHandles();

			meshController.EnableRenderer(meshRendererEnabled); // Reset the state of the meshrenderer
			meshController.Save(); // We need to get the old meshID to apply it to the handles
		}

		public void SaveHandles()
		{
			SaveVertices();
			SaveEdges();
			SaveTriangles();
		}

		private void SaveVertices()
		{
			submodel.vertices.Clear();

			var vertices = VertexHandleManager.GetAllVertexHandlesWithAddresses(submodel.meshID); // Get all vertexhandles with their addresses

			for (int i = 0; i < vertices.Count; i++)
			{
				VertexHandleWithAddresses vertex = vertices[i];
				vertex.vertexHandleData.globalPosition = transform.worldToLocalMatrix.MultiplyPoint(vertex.vertexHandleData.globalPosition);
				vertex.vertexHandleData.entity = Entity.Null; // Set entity to null as it is a runtime variable and is not supposed to be serialized
				vertices[i] = vertex;
			}

			submodel.vertices.AddRange(vertices);
		}

		private void SaveEdges()
		{
			submodel.edges.Clear();
			submodel.edges.AddRange(EdgeHandleManager.GetAllEdgeHandles(submodel.meshID));
		}

		private void SaveTriangles()
		{
			submodel.triangles.Clear();
			submodel.triangles.AddRange(TriangleHandleManager.GetAllTriangleHandles(submodel.meshID));
		}
		#endregion

		#region Editing



		private static int _nextVertexID = 1;
		public static int GetNextVertexID() => _nextVertexID++;


		#endregion





		#region Editor
#if UNITY_EDITOR
		public void OnInspectorGUI()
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

				// TODO:Move this to meshcontroller
				// using (new EditorGUILayout.HorizontalScope()) // Mesh
				// {
				// 	if (GUILayout.Button(mesh.name))
				// 	{
				// 		EditorGUIUtility.PingObject(mesh);
				// 	}
				// 	if (GUILayout.Button("Select", GUILayout.MaxWidth(100)))
				// 	{
				// 		Selection.activeObject = mesh;
				// 	}
				// }
			}
		}

		public void OnControlPanelGUI()
		{
			using (new EditorGUI.IndentLevelScope())
			{

			}
		}
#endif
		#endregion
	}
}