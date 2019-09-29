using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using UnityEngine;


namespace KAR.VRModel.Meshes.Vertices
{
	public class VertexManager : MonoBehaviour
	{
		public SubModelController subModelController;
		public List<VertexController> vertexControllers = new List<VertexController>();


		public static VertexManager Create(SubModelController _subModelController)
		{
			VertexManager result = _subModelController.gameObject.AddComponent<VertexManager>();
			result.subModelController = _subModelController;
			return result;
		}

		public void Load(Mesh mesh)
		{
			StartCoroutine(LoadCo(mesh));
		}

		public IEnumerator LoadCo(Mesh mesh)
		{
			for (int i = 0; i < mesh.vertices.Length; i++)
			{
				Vector3 vertexPosition = (Vector3)mesh.vertices[i];

				// Search for duplicates
				// TODO: Optimize this! Loading a model with 60k vertices takes minutes because of the exponential time needed

				VertexController controller = null;
				if (mesh.vertices.Length < 10000) controller = GetControllerFromPosition(vertexPosition);
				if (controller == null)
				{
					controller = GameObject.Instantiate(VRModelConfig.singleton.vertexControllerPrefab).GetComponent<VertexController>(); // Create a new VertexController
					controller.name = "Vertex"; // Set the name of the vertexController
					controller.manager = this;
				}

				controller.AddVertex(i); // Set the index of the vertexController
				controller.SetGlobalPosition(vertexPosition);
				AddVertexController(controller); // Add the vertexcontroller to the manager

				if (i % 100 == 0)
				{
					yield return null;
				}
			}
		}

		public void AddVertexController(VertexController controller)
		{
			// if (vertexControllers.Contains(controller)) return;
			vertexControllers.Add(controller);
			controller.transform.SetParent(transform);
		}

		public VertexController GetControllerFromPosition(Vector3 position)
		{
			foreach (var controller in vertexControllers)
			{
				if (controller.transform.position == position)
				{
					return controller;
				}
			}
			return null;
		}

		public void Update()
		{
			// Synchronize the position of the vertexmanager with the submodel
			transform.position = subModelController.instanceObject.transform.position;
			transform.rotation = subModelController.instanceObject.transform.rotation;
			transform.localScale = subModelController.instanceObject.transform.lossyScale;
		}
	}
}