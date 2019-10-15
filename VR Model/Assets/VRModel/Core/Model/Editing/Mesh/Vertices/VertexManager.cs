using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using Unity.Transforms;
#if UNITY_EDITOR
using UnityEditor;
#endif
#if ECS
using Unity.Entities;
using Unity.Mathematics;
using Unity.Collections;
#endif
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Vertices
{
	public class VertexManager : MonoBehaviour
	{
		public SubModelController subModelController;
		public MeshController meshController => subModelController.meshController;
		public List<VertexController> vertexControllers = new List<VertexController>();

		[Sirenix.OdinInspector.ReadOnly] public bool loaded = false;

		public static VertexManager Create(SubModelController _subModelController)
		{
			VertexManager result = _subModelController.gameObject.AddComponent<VertexManager>();
			result.subModelController = _subModelController;
			return result;
		}

		public void Enable()
		{
			if (!loaded)
			{
				Load(subModelController.mesh);
			}
			MeshController.showVertices = true;
		}

		public void Disable()
		{
			MeshController.showVertices = false;
		}

		private void Load(Mesh mesh)
		{
#if !ECS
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
				controller.transform.localPosition = vertexPosition;
				AddVertexController(controller); // Add the vertexcontroller to the manager
			}

#else
			GameObject vertexPrefab = Resources.Load<GameObject>("Vertex");
			EntityManager manager = World.Active.EntityManager;
			if (vertexPrefab != null)
			{
				Vector3[] vertices = mesh.vertices;
				Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(vertexPrefab, World.Active);
				NativeArray<Entity> entities = new NativeArray<Entity>(vertices.Length, Allocator.Temp);

				manager.Instantiate(prefabEntity, entities);

				for (int i = 0; i < vertices.Length; i++)
				{
					Entity entity = entities[i];
					VertexData vertexData = manager.GetComponentData<VertexData>(entities[i]);
					vertexData.index = i;
					vertexData.meshIndex = meshController.meshIndex;
					vertexData.position = vertices[i] + transform.position; // set the position in the vertex data to the global position of the vertex
					manager.SetComponentData(entity, vertexData);

					Translation translation = manager.GetComponentData<Translation>(entities[i]);
					translation.Value = vertices[i] + transform.position; // set the position of the entity to the global position of the vertex
					manager.SetComponentData(entity, translation);

					// NonUniformScale scale = manager.GetComponentData<NonUniformScale>(entities[i]);
					// scale.Value = VRModelConfig.singleton.vertexControllerSize;
					// manager.SetComponentData(entities[i], scale);

					manager.AddComponentData<NonUniformScale>(entity, new NonUniformScale());
				}

				entities.Dispose();
				manager.DestroyEntity(prefabEntity);
			}
#endif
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



		#region Editor
#if UNITY_EDITOR
		public void OnControlPanelUI()
		{
			ShowSetPosition();
		}

		#region SetPosition
		private bool showSetPosition;
		private int setIndex;
		private Vector3 setPosition;
		private void ShowSetPosition()
		{
			showSetPosition = EditorGUILayout.Foldout(showSetPosition, "Set Position");
			if (showSetPosition)
			{
				using (new EditorGUILayout.VerticalScope())
				{
					setIndex = EditorGUILayout.IntField("Index", setIndex);
					setPosition = EditorGUILayout.Vector3Field("Position", setPosition);
					if (GUILayout.Button("Set Position"))
					{
						VertexUpdateSystem.SetVertexPosition(setIndex, setPosition);
					}
				}
			}
		}
		#endregion
#endif
		#endregion
	}
}