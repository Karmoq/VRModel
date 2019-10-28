#if UNITY_EDITOR
using UnityEditor;
#endif
using Unity.Entities;
using Unity.Transforms;
using Unity.Collections;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	public class VertexHandleManager : HandleManager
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
			GameObject vertexPrefab = Resources.Load<GameObject>("VertexHandle");
			if (vertexPrefab != null)
			{
				Vector3[] vertices = mesh.vertices;
				Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(vertexPrefab, World.Active);
				NativeArray<Entity> entities = new NativeArray<Entity>(vertices.Length, Allocator.Temp);

				manager.Instantiate(prefabEntity, entities);

				for (int i = 0; i < vertices.Length; i++)
				{
					Entity entity = entities[i];
					VertexHandleData vertexData = manager.GetComponentData<VertexHandleData>(entities[i]);
					vertexData.address = new VertexAddress(meshController.meshID, i);
					vertexData.globalPosition = vertices[i] + transform.position; // set the position in the vertex data to the global position of the vertex
					manager.SetComponentData(entity, vertexData);

					Translation translation = manager.GetComponentData<Translation>(entities[i]);
					translation.Value = vertices[i] + transform.position; // set the position of the entity to the global position of the vertex
					manager.SetComponentData(entity, translation);

					// NonUniformScale scale = manager.GetComponentData<NonUniformScale>(entities[i]);
					// scale.Value = VRModelConfig.singleton.vertexControllerSize;
					// manager.SetComponentData(entities[i], scale);

					manager.AddComponentData<NonUniformScale>(entity, new NonUniformScale());
					manager.SetName(entity, "VertexHandle " + i);
				}

				entities.Dispose();
				manager.DestroyEntity(prefabEntity);
			}
		}


		#region Editor
#if UNITY_EDITOR
		public void OnControlPanelUI()
		{
		}

#endif
		#endregion
	}
}