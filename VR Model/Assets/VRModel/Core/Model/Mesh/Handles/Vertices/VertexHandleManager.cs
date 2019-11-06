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
				Load(subModelController.meshController);
			}
		}

		public override void Disable()
		{
		}

		protected override void Load(MeshController meshController)
		{
			Mesh mesh = meshController.GetMesh();
			GameObject vertexPrefab = Resources.Load<GameObject>("VertexHandle");

			if (vertexPrefab == null) return;
			var manager = World.Active.EntityManager;
			EntityQuery loadQuery = manager.CreateEntityQuery(typeof(VertexData), typeof(VertexAddressBufferElement));

			Vector3[] vertices = mesh.vertices;
			Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(vertexPrefab, World.Active);

			NativeArray<Entity> handleEntities = new NativeArray<Entity>(loadQuery.CalculateEntityCount(), Allocator.Temp);
			manager.Instantiate(prefabEntity, handleEntities);

			NativeArray<VertexData> vertexDataArray = loadQuery.ToComponentDataArray<VertexData>(Allocator.TempJob);
			for (int i = 0; i < vertexDataArray.Length; i++)
			{
				VertexData vertexData = vertexDataArray[i];

				manager.SetComponentData(handleEntities[i], new VertexHandleData
				{
					vertexID = vertexData.vertexID,
					globalPosition = vertexData.globalPosition,
					dirty = true
				});

				manager.SetComponentData(handleEntities[i], new Translation
				{
					Value = vertexData.globalPosition
				});

				manager.AddComponentData<NonUniformScale>(handleEntities[i], new NonUniformScale());
				manager.SetName(handleEntities[i], "Vertex Handle " + vertexData.vertexID);
			}

			vertexDataArray.Dispose();

			handleEntities.Dispose();

			manager.DestroyEntity(prefabEntity);
			loaded = true;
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