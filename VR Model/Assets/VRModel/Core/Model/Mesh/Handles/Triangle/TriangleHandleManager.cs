using System;
using System.Collections.Generic;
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
				Load(transform);
			}
		}

		public override void Disable()
		{
		}

		#region Load
		public List<TriangleHandleData> Load(Transform transform)
		{
			EntityManager manager = World.Active.EntityManager;
			List<TriangleHandleData> result = new List<TriangleHandleData>();
			var triangleHandles = submodel.triangles;
			NativeArray<Entity> entities = new NativeArray<Entity>(triangleHandles.Count, Allocator.Temp);

			manager.Instantiate(triangleHandlePrefabEntity, entities);
			for (int i = 0; i < triangleHandles.Count; i++)
			{
				Entity entity = entities[i];
				TriangleHandleData triangleHandle = triangleHandles[i];
				triangleHandle.entity = entity;
				triangleHandle.positionsDirty = true;
				manager.SetComponentData(entity, triangleHandle);
				manager.RemoveComponent<Prefab>(entity);
				manager.SetName(entity, $"TriangleHandleData {triangleHandle.triangleID}");
				result.Add(triangleHandle);
			}
			entities.Dispose();
			MeshUpdateSystem.SetTrianglesDirty();
			MeshUpdateSystem.SetVerticesDirty();
			TriangleHandleUpdateSystem.RefreshAll();
			return result;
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
				meshID = vertexDataA.vertexID.meshID,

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