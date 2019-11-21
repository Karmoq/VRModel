using System;
using KAR.ECS.Colliders;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes.Handles
{
	public class TriangleHandleManager : HandleManager
	{
		#region Prefabs
		private static GameObject _triangleHandlePrefab;
		public static GameObject triangleHandlePrefab
		{
			get
			{
				if (_triangleHandlePrefab == null) _triangleHandlePrefab = Resources.Load<GameObject>("TriangleHandle");
				return _triangleHandlePrefab;
			}
		}

		private static Entity _triangleHandlePrefabEntity = Entity.Null;
		public static Entity triangleHandlePrefabEntity
		{
			get
			{
				if (_triangleHandlePrefabEntity == Entity.Null)
				{
					if (triangleHandlePrefab != null)
					{
						_triangleHandlePrefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(triangleHandlePrefab, World.Active);
					}
				}
				return _triangleHandlePrefabEntity;
			}
		}
		#endregion



		public override void Enable()
		{
			if (!loaded)
			{
				LoadHandles(meshController);
			}
		}

		public override void Disable()
		{
		}

		#region Load
		protected override void LoadHandles(MeshController meshController)
		{
			Mesh mesh = meshController.GetMesh();
			if (mesh == null) return;
			if (triangleHandlePrefab == null) return;


			Vector3[] vertices = mesh.vertices;
			int[] triangles = mesh.triangles;

			#region Entity Creation
			NativeArray<Entity> entities = new NativeArray<Entity>((int)(triangles.Length / 3), Allocator.Temp);
			manager.Instantiate(triangleHandlePrefabEntity, entities);

			for (int i = 0; i < triangles.Length; i += 3)
			{
				int entityIndex = (int)(i / 3);
				Entity entity = entities[entityIndex];

				VertexAddress addressA = new VertexAddress(meshController.meshID, triangles[i]);
				VertexAddress addressB = new VertexAddress(meshController.meshID, triangles[i + 1]);
				VertexAddress addressC = new VertexAddress(meshController.meshID, triangles[i + 2]);

				int vertexA = VertexUpdateSystem.GetVertexIDFromVertexAddress(addressA);
				int vertexB = VertexUpdateSystem.GetVertexIDFromVertexAddress(addressB);
				int vertexC = VertexUpdateSystem.GetVertexIDFromVertexAddress(addressC);

				manager.SetComponentData(entity, new TriangleHandleData()
				{
					entity = entity,
					positionsDirty = true,
					indicesDirty = true,
					meshID = meshController.meshID,
					vertexIDA = vertexA,
					vertexIndexA = addressA.vertexIndex,
					vertexIDB = vertexB,
					vertexIndexB = addressB.vertexIndex,
					vertexIDC = vertexC,
					vertexIndexC = addressC.vertexIndex
				});

				manager.SetName(entity, "TriangleHandle " + vertexA + "," + vertexB + "," + vertexC);
			}

			entities.Dispose();
			#endregion

			TriangleHandleUpdateSystem.RefreshAll();
			loaded = true;
		}
		#endregion


		#region Create
		public static TriangleHandleData Create(VertexHandleData vertexDataA, VertexHandleData vertexDataB, VertexHandleData vertexDataC)
		{
			EntityManager manager = World.Active.EntityManager;

			Entity newEntity = manager.Instantiate(triangleHandlePrefabEntity);

			var bufferA = manager.GetBuffer<VertexAddressBufferElement>(vertexDataA.entity);
			var bufferB = manager.GetBuffer<VertexAddressBufferElement>(vertexDataB.entity);
			var bufferC = manager.GetBuffer<VertexAddressBufferElement>(vertexDataC.entity);

			TriangleHandleData result = new TriangleHandleData()
			{
				entity = newEntity,
				positionsDirty = true,
				indicesDirty = true,
				meshID = vertexDataA.meshID,

				vertexIDA = vertexDataA.vertexID,
				vertexIndexA = bufferA[0].address.vertexIndex,
				positionA = vertexDataA.globalPosition,

				vertexIDB = vertexDataB.vertexID,
				vertexIndexB = bufferB[0].address.vertexIndex,
				positionB = vertexDataB.globalPosition,

				vertexIDC = vertexDataC.vertexID,
				vertexIndexC = bufferC[0].address.vertexIndex,
				positionC = vertexDataC.globalPosition
			};

			manager.SetComponentData(newEntity, result);
			manager.RemoveComponent<Prefab>(newEntity);
			manager.SetName(newEntity, "New TriangleHandleData [" + vertexDataA.vertexID + "," + vertexDataB.vertexID + "," + vertexDataC.vertexID + "]");
			return result;
		}

		public static TriangleHandleData CreateCopy(TriangleHandleData original)
		{
			EntityManager manager = World.Active.EntityManager;

			Entity newEntity = manager.Instantiate(original.entity);

			TriangleHandleData result = new TriangleHandleData()
			{
				entity = newEntity,
				positionsDirty = true,
				indicesDirty = true,
				meshID = original.meshID,

				vertexIDA = original.vertexIDA,
				vertexIDB = original.vertexIDB,
				vertexIDC = original.vertexIDC,

				vertexIndexA = original.vertexIndexA,
				vertexIndexB = original.vertexIndexB,
				vertexIndexC = original.vertexIndexC,

				positionA = original.positionA,
				positionB = original.positionB,
				positionC = original.positionC,

				center = original.center,
			};

			manager.SetComponentData(newEntity, result);
			manager.SetName(newEntity, "New TriangleHandleData [" + result.vertexIDA + "," + result.vertexIDB + "," + result.vertexIDC + "]");

			return result;
		}
		#endregion
	}
}