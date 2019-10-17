#if UNITY_EDITOR
using UnityEditor;
#endif
using Unity.Entities;
using Unity.Transforms;
using Unity.Collections;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Vertices
{
	public class VertexManager : HandleManager
	{
		public override void Enable()
		{
			if (!loaded)
			{
				Load(subModelController.mesh);
			}
			MeshController.showVertices = true;
		}

		public override void Disable()
		{
			MeshController.showVertices = false;
		}

		protected override void Load(Mesh mesh)
		{
			GameObject vertexPrefab = Resources.Load<GameObject>("Vertex");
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
					manager.SetName(entity, "Vertex " + i);
				}

				entities.Dispose();
				manager.DestroyEntity(prefabEntity);
			}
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