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

		protected void Awake()
		{
		}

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

		#region Vertex ID Counter
		// Used to create unique vertexIDs
		private static int nextVertexID = 1;
		public static int GetNextVertexID() => nextVertexID++;
		#endregion

		#region Load
		protected override void LoadHandles(MeshController meshController)
		{
			if (vertexHandlePrefab == null) return;

			Mesh mesh = meshController.GetMesh();
			if (mesh == null) return;

			var manager = World.Active.EntityManager;

			Vector3[] vertices = mesh.vertices;

			#region Pregrouping
			// Merge all vertices with the same positions together into groups
			Dictionary<Vector3, List<int>> vertexGroups = new Dictionary<Vector3, List<int>>();
			for (int i = 0; i < vertices.Length; i++)
			{
				Vector3 position = meshController.transform.localToWorldMatrix.MultiplyPoint(vertices[i]);
				if (vertexGroups.ContainsKey(position))
				{
					vertexGroups[position].Add(i);
				}
				else
				{
					vertexGroups.Add(position, new List<int> { i });
				}
			}
			#endregion

			// Create a prefab entity for cloning

			// Create Entities
			NativeArray<Entity> vertexHandleEntityArray = new NativeArray<Entity>(vertexGroups.Count, Allocator.Temp);
			manager.Instantiate(vertexHandlePrefabEntity, vertexHandleEntityArray);

			int e = 0;
			foreach (var group in vertexGroups)
			{
				Entity entity = vertexHandleEntityArray[e];

				VertexHandleData vertexHandleData = new VertexHandleData();

				manager.SetComponentData(vertexHandleEntityArray[e], new VertexHandleData
				{
					entity = entity,
					vertexID = GetNextVertexID(),
					meshID = meshController.meshID,
					globalPosition = group.Key,
					dirty = true
				});

				manager.SetComponentData(entity, new Translation
				{
					Value = vertexHandleData.globalPosition
				});

				var indexBuffer = manager.AddBuffer<VertexAddressBufferElement>(entity);
				foreach (var index in group.Value)
				{
					indexBuffer.Add(new VertexAddress(meshController.meshID, index));
				}

				manager.AddComponentData<NonUniformScale>(entity, new NonUniformScale());
				manager.SetName(entity, "Vertex Handle " + vertexHandleData.vertexID);
				e++;
			}


			vertexHandleEntityArray.Dispose();

			loaded = true;

			// Debug.Log("Loaded " + vertexGroups.Count + " VertexHandles");
		}
		#endregion

		#region Create

		public static VertexHandleData Create(Vector3 globalPosition, int meshID, params int[] vertexIndices)
		{
			EntityManager manager = World.Active.EntityManager;

			Entity newEntity = manager.Instantiate(vertexHandlePrefabEntity);

			VertexHandleData result = new VertexHandleData(
				newEntity,
				GetNextVertexID(),
				meshID,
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
				GetNextVertexID(),
				original.vertexHandleData.meshID,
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

		/// <summary> A vertexHandle with a list of its addresses </summary>
		public struct VertexHandleWithAddresses
		{
			public VertexHandleData vertexHandleData;
			public List<VertexAddress> addresses;

			public VertexHandleWithAddresses(VertexHandleData vertexHandleData, List<VertexAddress> addresses)
			{
				this.vertexHandleData = vertexHandleData;
				this.addresses = addresses;
			}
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
					GetNextVertexID(),
					original.vertexHandleData.meshID,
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