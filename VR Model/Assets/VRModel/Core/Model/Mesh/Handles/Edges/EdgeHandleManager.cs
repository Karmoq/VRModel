using UnityEngine;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;
using System.Collections.Generic;
using System.Diagnostics;
using System.Collections;

namespace KAR.VRModel.Core.Meshes.Handles
{
	public class EdgeHandleManager : HandleManager
	{

		#region Prefab
		private static GameObject _edgeHandlePrefab;
		public static GameObject edgeHandlePrefab
		{
			get
			{
				if (_edgeHandlePrefab == null) _edgeHandlePrefab = Resources.Load<GameObject>("EdgeHandle");
				return _edgeHandlePrefab;
			}
		}

		private static Entity _edgeHandlePrefabEntity = Entity.Null;
		public static Entity edgeHandlePrefabEntity
		{
			get
			{
				if (_edgeHandlePrefabEntity == Entity.Null)
				{
					if (edgeHandlePrefab != null)
					{
						_edgeHandlePrefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(edgeHandlePrefab, GameObjectConversionSettings.FromWorld(manager.World, new BlobAssetStore()));
					}
				}
				return _edgeHandlePrefabEntity;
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
		/// <summary> Loads all edgeHandles with new entities. Returns the updated edgehandledatas with their new entities </summary>
		public IEnumerator Load(Transform transform)
		{
			var edgeHandles = meshController.edges;

			NativeArray<Entity> entityArray = new NativeArray<Entity>(edgeHandles.Count, Allocator.Temp);

			Stopwatch watch = new Stopwatch();
			watch.Start();
			manager.Instantiate(edgeHandlePrefabEntity, entityArray);

			Entity[] entities = entityArray.ToArray();
			entityArray.Dispose();

			if (watch.ElapsedMilliseconds >= maxLoadFrameTimer)
			{
				yield return null;
				watch.Restart();
			}

			for (int i = 0; i < entities.Length; i++)
			{
				Entity entity = entities[i];
				EdgeHandleData edgeHandle = edgeHandles[i];
				edgeHandle.entity = entity;
				edgeHandle.dirty = true;
				manager.SetComponentData(entity, edgeHandle);
				manager.AddComponentData<NonUniformScale>(entity, new NonUniformScale());
				manager.SetName(entity, $"EdgeHandle [{edgeHandle.edgeID}]");

				if (watch.ElapsedMilliseconds >= maxLoadFrameTimer)
				{
					yield return null;
					watch.Restart();
				}
			}
			EdgeHandleUpdateSystem.RefreshAll();
		}
		#endregion

		#region Create
		/// <summary> Creates a new empty edgehandle entity </summary>
		public static EdgeHandleData CreateEmpty(int meshID)
		{
			Entity newEntity = manager.Instantiate(edgeHandlePrefabEntity);
			EdgeHandleData edgeHandleData = new EdgeHandleData()
			{
				entity = newEntity,
				meshID = meshID,
				dirty = true,
			};
			manager.SetComponentData(newEntity, edgeHandleData);

			manager.AddComponent<NonUniformScale>(newEntity);
			manager.SetName(newEntity, "New Edge Handle [" + edgeHandleData.vertexIDA + ", " + edgeHandleData.vertexIDB + "]");
			return edgeHandleData;
		}

		public static List<EdgeHandleData> CreateEmpty(int count, int meshID)
		{
			List<EdgeHandleData> result = new List<EdgeHandleData>();

			NativeArray<Entity> entities = new NativeArray<Entity>(count, Allocator.Temp);
			manager.Instantiate(edgeHandlePrefabEntity, entities);

			MeshController meshController = MeshController.GetMeshControllerFromMeshID(meshID);

			for (int i = 0; i < entities.Length; i++)
			{
				Entity entity = entities[i];
				EdgeHandleData edgeHandleData = new EdgeHandleData()
				{
					entity = entity,
					meshID = meshID,
					edgeID = meshController.GetNewEdgeID(),
					dirty = true,
				};
				manager.SetComponentData(entity, edgeHandleData);

				manager.AddComponent<NonUniformScale>(entity);
				manager.SetName(entity, "New Edge Handle [" + edgeHandleData.vertexIDA + ", " + edgeHandleData.vertexIDB + "]");

				result.Add(edgeHandleData);
			}
			entities.Dispose();
			return result;
		}

		/// <summary> Creates a new EdgeHandle Entity between vertexHandleA and vertexHandleB </summary>
		public static EdgeHandleData Create(VertexHandleData vertexHandleA, VertexHandleData vertexHandleB)
		{
			Entity newEntity = manager.Instantiate(edgeHandlePrefabEntity);

			MeshController meshController = MeshController.GetMeshControllerFromMeshID(vertexHandleA.meshID);

			EdgeHandleData edgeHandleData = new EdgeHandleData()
			{
				entity = newEntity,
				meshID = vertexHandleA.meshID,
				edgeID = meshController.GetNewEdgeID(),
				positionA = vertexHandleA.globalPosition,
				positionB = vertexHandleB.globalPosition,
				vertexIDA = vertexHandleA.vertexID,
				vertexIDB = vertexHandleB.vertexID,
				dirty = true,
			};
			manager.SetComponentData(newEntity, edgeHandleData);

			manager.AddComponent<NonUniformScale>(newEntity);
			manager.SetName(newEntity, "New Edge Handle [" + edgeHandleData.vertexIDA + ", " + edgeHandleData.vertexIDB + "]");
			return edgeHandleData;
		}


		/// <summary> Creates a new entity with a copy of the original component </summary>
		public static EdgeHandleData CreateCopy(EdgeHandleData original)
		{
			Entity newEntity = manager.Instantiate(original.entity);
			MeshController meshController = MeshController.GetMeshControllerFromMeshID(original.meshID);

			EdgeHandleData result = new EdgeHandleData()
			{
				entity = newEntity,
				meshID = original.meshID,
				edgeID = meshController.GetNewEdgeID(),
				positionA = original.positionA,
				positionB = original.positionB,
				vertexIDA = original.vertexIDA,
				vertexIDB = original.vertexIDB,
				center = original.center,
				dirty = true
			};

			manager.SetComponentData(newEntity, result);
			manager.SetName(newEntity, "EdgeHandle [" + result.vertexIDA + "," + result.vertexIDB + "]");

			return result;
		}

		/// <summary> Creates a new entity for every data in originals[] </summary>
		public static List<EdgeHandleData> CreateCopy(params EdgeHandleData[] originals)
		{
			List<EdgeHandleData> results = new List<EdgeHandleData>();

			NativeArray<Entity> entities = new NativeArray<Entity>(originals.Length, Allocator.Temp);
			manager.Instantiate(edgeHandlePrefabEntity, entities);
			for (int i = 0; i < entities.Length; i++)
			{
				EdgeHandleData originalData = originals[i];
				Entity newEntity = entities[i];
				MeshController meshController = MeshController.GetMeshControllerFromMeshID(originalData.meshID);

				EdgeHandleData newData = new EdgeHandleData()
				{
					entity = newEntity,
					meshID = originalData.meshID,
					edgeID = meshController.GetNewEdgeID(),
					positionA = originalData.positionA,
					positionB = originalData.positionB,
					vertexIDA = originalData.vertexIDA,
					vertexIDB = originalData.vertexIDB,
					center = originalData.center,
					dirty = true
				};

				manager.SetComponentData(newEntity, newData);
				manager.AddComponentData<NonUniformScale>(newEntity, new NonUniformScale());
				manager.SetName(newEntity, "EdgeHandle [" + newData.vertexIDA + "," + newData.vertexIDB + "]");

				results.Add(newData);
			}
			entities.Dispose();

			// Debug.Log("Created " + results.Count + " new EdgeHandles");
			return results;
		}

		#endregion

		public static List<EdgeHandleData> GetAllEdgeHandles(int meshID)
		{
			List<EdgeHandleData> result = new List<EdgeHandleData>();
			var query = manager.CreateEntityQuery(typeof(EdgeHandleData));
			NativeArray<EdgeHandleData> edgeHandleArray = query.ToComponentDataArray<EdgeHandleData>(Allocator.TempJob);
			for (int i = 0; i < edgeHandleArray.Length; i++)
			{
				EdgeHandleData edgeHandle = edgeHandleArray[i];
				if (edgeHandle.meshID != meshID) continue; // Continue if the edge does not belong to this submodel
				result.Add(edgeHandle);
			}
			edgeHandleArray.Dispose();
			return result;
		}

		public static List<EdgeHandleData> GetEdgeHandles(VertexID vertexID)
		{
			List<EdgeHandleData> result = new List<EdgeHandleData>();

			foreach (var edge in GetAllEdgeHandles(vertexID.meshID))
			{
				if (edge.vertexIDA == vertexID || edge.vertexIDB == vertexID)
				{
					result.Add(edge);
				}
			}
			return result;
		}
	}
}