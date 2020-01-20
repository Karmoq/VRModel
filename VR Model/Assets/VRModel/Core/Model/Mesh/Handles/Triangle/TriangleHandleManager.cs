using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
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
						_triangleHandlePrefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(triangleHandlePrefab, GameObjectConversionSettings.FromWorld(manager.World, new BlobAssetStore()));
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
				StartCoroutine(Load(transform));
			}
		}

		public override void Disable()
		{
		}

		#region Load
		public IEnumerator Load(Transform transform)
		{
			var triangleHandles = meshController.triangles;
			NativeArray<Entity> entityArray = new NativeArray<Entity>(triangleHandles.Count, Allocator.Temp);

			Stopwatch watch = new Stopwatch();
			watch.Start();
			manager.Instantiate(triangleHandlePrefabEntity, entityArray);

			Entity[] entities = entityArray.ToArray();
			entityArray.Dispose();

			if (watch.ElapsedMilliseconds >= maxLoadFrameTimer)
			{
				yield return null;
				watch.Restart();
			}
			for (int i = 0; i < triangleHandles.Count; i++)
			{
				Entity entity = entities[i];
				TriangleHandleData triangleHandle = triangleHandles[i];
				triangleHandle.entity = entity;
				triangleHandle.positionsDirty = true;
				manager.SetComponentData(entity, triangleHandle);
				manager.RemoveComponent<Prefab>(entity);
				manager.SetName(entity, $"TriangleHandleData [{triangleHandle.triangleID}]");
				if (watch.ElapsedMilliseconds >= maxLoadFrameTimer)
				{
					yield return null;
					watch.Restart();
				}
			}

			MeshUpdateSystem.SetMeshesDirty(meshController.meshID);
			yield return null;
			TriangleHandleUpdateSystem.RefreshAll();
		}
		#endregion


		#region Create
		public static TriangleHandleData Create(VertexHandleData vertexDataA, VertexHandleData vertexDataB, VertexHandleData vertexDataC)
		{

			Entity newEntity = manager.Instantiate(triangleHandlePrefabEntity);

			if (vertexDataA.meshID != vertexDataB.meshID || vertexDataA.meshID != vertexDataC.meshID || vertexDataB.meshID != vertexDataC.meshID)
			{
				UnityEngine.Debug.LogWarning($"Trying to create a Triangle with from vertices with mismatching mesh IDs!");
			}

			var bufferA = manager.GetBuffer<VertexAddressBufferElement>(vertexDataA.entity);
			var bufferB = manager.GetBuffer<VertexAddressBufferElement>(vertexDataB.entity);
			var bufferC = manager.GetBuffer<VertexAddressBufferElement>(vertexDataC.entity);

			MeshController meshController = MeshController.GetMeshControllerFromMeshID(vertexDataA.meshID);

			TriangleHandleData result = new TriangleHandleData()
			{
				entity = newEntity,
				positionsDirty = true,
				indicesDirty = true,
				meshID = vertexDataA.vertexID.meshID,
				triangleID = meshController.GetNewTriangleID(),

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

		public static List<TriangleHandleData> CreateEmpty(int count, int meshID)
		{
			List<TriangleHandleData> result = new List<TriangleHandleData>();

			NativeArray<Entity> entities = new NativeArray<Entity>(count, Allocator.TempJob);
			manager.Instantiate(triangleHandlePrefabEntity, entities);

			MeshController meshController = MeshController.GetMeshControllerFromMeshID(meshID);
			for (int i = 0; i < entities.Length; i++)
			{
				Entity entity = entities[i];
				TriangleHandleData triangleHandle = new TriangleHandleData()
				{
					entity = entity,
					meshID = meshID,
					triangleID = meshController.GetNewTriangleID(),
					indicesDirty = true,
					positionsDirty = true,
				};

				manager.SetComponentData(entity, triangleHandle);
				manager.RemoveComponent<Prefab>(entity);
				manager.SetName(entity, $"TriangleHandleData [{triangleHandle.triangleID}]");
				result.Add(triangleHandle);
			}
			entities.Dispose();
			return result;
		}

		public static TriangleHandleData CreateCopy(TriangleHandleData original)
		{

			Entity newEntity = manager.Instantiate(original.entity);

			MeshController meshController = MeshController.GetMeshControllerFromMeshID(original.meshID);

			TriangleHandleData result = new TriangleHandleData()
			{
				entity = newEntity,
				positionsDirty = true,
				indicesDirty = true,
				meshID = original.meshID,
				triangleID = meshController.GetNewTriangleID(),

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


		public static List<TriangleHandleData> GetAllTriangleHandles(int meshID)
		{
			List<TriangleHandleData> result = new List<TriangleHandleData>();

			var query = manager.CreateEntityQuery(typeof(TriangleHandleData));
			NativeArray<TriangleHandleData> triangleHandleArray = query.ToComponentDataArray<TriangleHandleData>(Allocator.TempJob);

			for (int i = 0; i < triangleHandleArray.Length; i++)
			{
				TriangleHandleData triangleHandle = triangleHandleArray[i];
				if (triangleHandle.meshID != meshID) continue; // Continue if the edge does not belong to this model
				result.Add(triangleHandle);
			}
			triangleHandleArray.Dispose();
			return result;
		}

		/// <summary> Returns a list of triangles that contain vertexID </summary>
		public static List<TriangleHandleData> GetTriangleHandleDatas(VertexID vertexID)
		{
			List<TriangleHandleData> result = new List<TriangleHandleData>();
			foreach (var triangle in GetAllTriangleHandles(vertexID.meshID))
			{
				if (triangle.vertexIDA == vertexID
				|| triangle.vertexIDB == vertexID
				|| triangle.vertexIDC == vertexID)
				{
					result.Add(triangle);
				}
			}
			return result;
		}

		public static List<TriangleHandleData> GetTriangleHandleDatas(VertexID vertexID1, VertexID vertexID2)
		{
			List<TriangleHandleData> result = new List<TriangleHandleData>();

			foreach (var triangle in GetAllTriangleHandles(vertexID1.meshID))
			{
				if (triangle.Contains(vertexID1) && triangle.Contains(vertexID2))
				{
					result.Add(triangle);
				}
			}
			return result;
		}
	}
}