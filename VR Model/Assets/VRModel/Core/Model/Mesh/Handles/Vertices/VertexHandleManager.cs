#if UNITY_EDITOR
using UnityEditor;
#endif
using Unity.Entities;
using Unity.Transforms;
using Unity.Collections;
using UnityEngine;
using Unity.Mathematics;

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
		}

		public override void Disable()
		{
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

					float3 position = transform.localToWorldMatrix.MultiplyPoint(vertices[i]);

					manager.SetComponentData(entity, new VertexHandleData()
					{
						address = new VertexAddress(meshController.meshID, i),
						globalPosition = position,
						dirty = true,
					});

					manager.SetComponentData(entity, new Translation()
					{
						Value = position
					});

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