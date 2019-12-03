#if UNITY_EDITOR
using UnityEditor;
#endif
using Unity.Entities;
using Unity.Transforms;
using Unity.Collections;
using UnityEngine;
using Unity.Mathematics;
using System.Collections.Generic;

namespace KAR.VRModel.Core.Meshes.Handles
{
	public class VertexHandleManager : HandleManager
	{

		private static GameObject _vertexHandlePrefab;
		public static GameObject vertexHandlePrefab
		{
			get
			{
				if (_vertexHandlePrefab == null) _vertexHandlePrefab = Resources.Load<GameObject>("VertexHandle");
				return _vertexHandlePrefab;
			}
		}

		private static Entity _vertexHandlePrefabEntity = Entity.Null;
		public static Entity vertexHandlePrefabEntity
		{
			get
			{
				if (_vertexHandlePrefabEntity == Entity.Null)
				{
					if (vertexHandlePrefab != null)
					{
						_vertexHandlePrefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(vertexHandlePrefab, World.Active);
					}
				}
				return _vertexHandlePrefabEntity;
			}
		}

		public static Dictionary<int, VertexHandleManager> vertexHandleManagers = new Dictionary<int, VertexHandleManager>();
		protected void Awake()
		{
		}

		public override void Enable()
		{
			if (!loaded)
			{
				Load();
			}
			vertexHandleManagers.Add(meshID, this);
		}

		public override void Disable()
		{
			vertexHandleManagers.Remove(meshID);
		}

		#region Vertex ID Counter
		// Used to create unique vertexIDs
		private int nextVertexID;
		private int getNextVertexID() => nextVertexID++;

		public static int GetNextVertexID(int meshID)
		{
			foreach (var entry in vertexHandleManagers)
			{
				if (entry.Key == meshID)
				{
					return entry.Value.getNextVertexID();
				}
			}
			return -1;
		}
		#endregion

		#region Load
		/// <summary> Loads all vertices from the submodel and transforms them to match this instance </summary>
		public List<VertexHandleData> Load()
		{
			EntityManager manager = World.Active.EntityManager;
			var vertexHandles = submodel.vertices;
			NativeArray<Entity> entities = new NativeArray<Entity>(vertexHandles.Count, Allocator.Temp);
			List<VertexHandleData> result = new List<VertexHandleData>();

			manager.Instantiate(vertexHandlePrefabEntity, entities);
			int maxIndex = 0;
			for (int i = 0; i < entities.Length; i++)
			{
				Entity entity = entities[i];
				VertexHandleWithAddresses vertexHandle = vertexHandles[i];
				VertexHandleData vertexHandleData = vertexHandle.vertexHandleData;
				vertexHandleData.globalPosition = transform.localToWorldMatrix.MultiplyPoint(vertexHandleData.globalPosition);
				vertexHandleData.entity = entity;
				vertexHandleData.dirty = true;

				manager.SetComponentData(entity, vertexHandleData);
				var buffer = manager.AddBuffer<VertexAddressBufferElement>(entity);
				foreach (var address in vertexHandle.addresses)
				{
					buffer.Add(address);
					maxIndex = Mathf.Max(maxIndex, address.vertexIndex);
				}
				manager.AddComponentData<NonUniformScale>(entity, new NonUniformScale());
				manager.RemoveComponent<Prefab>(entity);
				manager.SetName(entity, $"VertexHandle {vertexHandleData.vertexID}");
				result.Add(vertexHandleData);
			}
			entities.Dispose();
			VertexHandleUpdateSystem.RefreshAll();
			nextVertexID = maxIndex + 1;
			return result;
		}
		#endregion

		#region Create
		public static VertexHandleData Create(Vector3 globalPosition, int meshID, params int[] vertexIndices)
		{
			EntityManager manager = World.Active.EntityManager;

			Entity newEntity = manager.Instantiate(vertexHandlePrefabEntity);

			VertexHandleData result = new VertexHandleData(
				newEntity,
				new VertexID(meshID, GetNextVertexID(meshID)),
				globalPosition,
				true
			);

			manager.SetComponentData(newEntity, result);

			var buffer = manager.AddBuffer<VertexAddressBufferElement>(newEntity);
			foreach (var index in vertexIndices)
			{
				buffer.Add(new VertexAddress(meshID, index));
			}
			manager.AddComponentData<NonUniformScale>(newEntity, new NonUniformScale());

			manager.SetName(newEntity, "Vertex Handle " + result.vertexID);
			return result;
		}

		/// <summary> Creates a new entity with a copy of the original component (except for vertexID and entity). </summary>
		public static VertexHandleData CreateCopy(VertexHandleWithAddresses original)
		{
			EntityManager manager = World.Active.EntityManager;

			Entity newEntity = manager.Instantiate(original.vertexHandleData.entity);

			VertexHandleData result = new VertexHandleData(
				newEntity,
				new VertexID(original.vertexHandleData.vertexID.meshID, GetNextVertexID(original.vertexHandleData.vertexID.meshID)),
				original.vertexHandleData.globalPosition,
				true
			);

			manager.SetComponentData(newEntity, result);

			var buffer = manager.GetBuffer<VertexAddressBufferElement>(newEntity);
			buffer.Clear();
			foreach (var address in original.addresses)
			{
				buffer.Add(address);
			}

			manager.AddComponentData<NonUniformScale>(newEntity, new NonUniformScale());
			manager.SetName(newEntity, "Vertex Handle [" + result.vertexID + "]");

			return result;
		}




		public static List<VertexHandleWithAddresses> CreateCopy(params VertexHandleWithAddresses[] originals)
		{
			List<VertexHandleWithAddresses> results = new List<VertexHandleWithAddresses>();
			EntityManager manager = World.Active.EntityManager;

			NativeArray<Entity> entities = new NativeArray<Entity>(originals.Length, Allocator.Temp); // Create a new Buffer array for the new entities
			manager.Instantiate(vertexHandlePrefabEntity, entities); // Instantiate / Copy the prefabEntity into every entitiy in entities
			for (int i = 0; i < entities.Length; i++)
			{
				VertexHandleWithAddresses original = originals[i];
				Entity newEntity = entities[i];

				VertexHandleData newData = new VertexHandleData(
					newEntity,
					new VertexID(original.vertexHandleData.vertexID.meshID, GetNextVertexID(original.vertexHandleData.vertexID.meshID)),
					original.vertexHandleData.globalPosition,
					true
				);

				manager.SetComponentData(newEntity, newData);

				var buffer = manager.AddBuffer<VertexAddressBufferElement>(newEntity);
				foreach (var address in original.addresses)
				{
					buffer.Add(address);
				}
				manager.AddComponentData<NonUniformScale>(newEntity, new NonUniformScale());
				manager.SetName(newEntity, "Vertex Handle [" + newData.vertexID + "]");

				results.Add(new VertexHandleWithAddresses(newData, new List<VertexAddress>(original.addresses)));
			}
			entities.Dispose();

			// Debug.Log("Created " + results.Count + " new VertexHandles");
			return results;
		}
		#endregion


		#region Editor
#if UNITY_EDITOR
		public void OnControlPanelUI()
		{
		}
#endif
		#endregion
	}


}