using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Core
{
	public class ModelController : MonoBehaviour
	{
		public Model model { get; private set; }
		private MeshController meshController;
		public MeshController GetMeshController() => meshController;
		public GameObject instanceObject;

		public static ModelController Create(Model modelMesh, GameObject instance)
		{
			ModelController result = new GameObject().AddComponent<ModelController>();
			result.name = modelMesh.name;

			result.model = modelMesh;
			result.instanceObject = instance;

			result.meshController = MeshController.Create(result);

			return result;
		}

		private void Start()
		{
			Load();
		}

		public void Update()
		{
			transform.position = instanceObject.transform.position;
			transform.rotation = instanceObject.transform.rotation;
			transform.localScale = instanceObject.transform.localScale;
		}

		#region Load/Save
		public void Load()
		{
			meshController.Load();
		}

		public void Save()
		{
			SaveHandles();
		}

		private void SaveHandles()
		{
			SaveVertices();
			SaveEdges();
			SaveTriangles();
		}

		private void SaveVertices()
		{
			model.vertices.Clear();

			var vertices = VertexHandleManager.GetAllVertexHandlesWithAddresses(model.meshID); // Get all vertexhandles with their addresses

			for (int i = 0; i < vertices.Count; i++)
			{
				VertexHandleWithAddresses vertex = vertices[i];
				vertex.vertexHandleData.globalPosition = transform.worldToLocalMatrix.MultiplyPoint(vertex.vertexHandleData.globalPosition);
				vertex.vertexHandleData.entity = Entity.Null; // Set entity to null as it is a runtime variable and is not supposed to be serialized
				vertices[i] = vertex;
			}

			model.vertices.AddRange(vertices);
		}

		private void SaveEdges()
		{
			model.edges.Clear();
			model.edges.AddRange(EdgeHandleManager.GetAllEdgeHandles(model.meshID));
		}

		private void SaveTriangles()
		{
			model.triangles.Clear();
			model.triangles.AddRange(TriangleHandleManager.GetAllTriangleHandles(model.meshID));
		}
		#endregion
	}
}