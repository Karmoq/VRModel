using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes
{
	public class VertexUpdateSystem : JobComponentSystem
	{
		#region DOTS
		public struct UpdatePositionJob : IJobForEach<VertexData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<VertexIDPosition> dirtyIDPositions;
			public void Execute(ref VertexData vertexData)
			{
				for (int i = 0; i < dirtyIDPositions.Length; i++)
				{
					var dirtyIDPosition = dirtyIDPositions[i];

					if (dirtyIDPosition.vertexID == vertexData.vertexID)
					{
						vertexData.globalPosition = dirtyIDPosition.globalPosition;
						vertexData.dirty = true;
						return; // We can exit here because the address was already found and there should be no duplicates
					}
				}
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			NativeArray<VertexIDPosition> positions = new NativeArray<VertexIDPosition>(dirtyPositionCache.ToArray(), Allocator.TempJob);
			UpdatePositionJob positionJob = new UpdatePositionJob()
			{
				dirtyIDPositions = positions
			};
			var positionJobHandle = positionJob.Schedule(this, inputDeps);
			return positionJobHandle;
		}
		#endregion


		#region Utility Functions
		public static VertexData GetVertexDataFromVertexAddress(VertexAddress address)
		{
			var entityQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexData), typeof(VertexAddressBufferElement));
			if (entityQuery == null) return VertexData.Null;

			NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexData> vertexDataArray = entityQuery.ToComponentDataArray<VertexData>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexData vertexData = vertexDataArray[i];
				if (vertexData.meshID == address.meshID)
				{
					var addressBuffer = World.Active.EntityManager.GetBuffer<VertexAddressBufferElement>(entity);
					foreach (var entry in addressBuffer)
					{
						if (entry.address == address)
						{
							entityArray.Dispose(); // Dispose here because we want to exit early
							vertexDataArray.Dispose();
							return vertexData;
						}
					}
				}
			}

			entityArray.Dispose();
			vertexDataArray.Dispose();
			return VertexData.Null;
		}

		// TODO: Convert into a job to profit from Burst
		public static int GetVertexIDFromVertexAddress(VertexAddress address)
		{
			var vertexData = GetVertexDataFromVertexAddress(address);
			if (vertexData != VertexData.Null)
			{
				return vertexData.vertexID;
			}
			return -1;
		}

		public static Vector3 GetVertexPositionFromVertexAddress(VertexAddress address)
		{
			var vertexData = GetVertexDataFromVertexAddress(address);
			if (vertexData != VertexData.Null)
			{
				return vertexData.globalPosition;
			}
			return Vector3.zero;
		}

		public static VertexData GetVertexDataFromVertexID(int vertexID)
		{
			var entityQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexData), typeof(VertexAddressBufferElement));
			if (entityQuery == null) return VertexData.Null;

			NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexData> vertexDataArray = entityQuery.ToComponentDataArray<VertexData>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexData vertexData = vertexDataArray[i];
				if (vertexData.vertexID == vertexID)
				{
					entityArray.Dispose();
					vertexDataArray.Dispose();
					return vertexData;
				}
			}
			entityArray.Dispose();
			vertexDataArray.Dispose();
			return VertexData.Null;
		}

		public static List<VertexData> GetVertexDataFromVertexID(params int[] vertexIDs)
		{
			var entityQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexData), typeof(VertexAddressBufferElement));
			if (entityQuery == null) return null;

			List<VertexData> result = new List<VertexData>();


			NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexData> vertexDataArray = entityQuery.ToComponentDataArray<VertexData>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexData vertexData = vertexDataArray[i];

				for (int j = 0; j < vertexIDs.Length; j++)
				{
					if (vertexData.vertexID == vertexIDs[j])
					{
						result.Add(vertexData);
						continue;
					}
				}
			}
			entityArray.Dispose();
			vertexDataArray.Dispose();

			return result;
		}

		public static Vector3 GetVertexPositionFromVertexID(int vertexID)
		{
			var vertexData = GetVertexDataFromVertexID(vertexID);
			if (vertexData != VertexData.Null)
			{
				return vertexData.globalPosition;
			}
			return Vector3.zero;
		}
		#endregion

		#region Position Caches
		/// <summary> The cache of all the dirty vertex positions (Gets cleared in MeshUpdateSystem) </summary>
		private List<VertexIDPosition> dirtyPositionCache = new List<VertexIDPosition>();

		/// <summary> The cache of all addresses of dirty vertices (Gets cleared in MeshUpdateSystem) </summary>
		private List<int> dirtyIDCache = new List<int>();

		/// <summary> Adds a position to the positionCache and the addresscache </summary>
		public void SetVertexPositions(params VertexIDPosition[] changedVertexPositions)
		{
			foreach (var changedVertexPosition in changedVertexPositions)
			{
				if (!dirtyIDCache.Contains(changedVertexPosition.vertexID)) // Check so there are no duplicates to prevent jittering
				{
					dirtyIDCache.Add(changedVertexPosition.vertexID);
					dirtyPositionCache.Add(changedVertexPosition);
				}
			}

			MeshUpdateSystem.SetVerticesDirty();
		}

		/// <summary> Returns the addresses of all dirty Vertices </summary>
		public List<int> GetDirtyVertexIDs()
		{
			return dirtyIDCache;
		}

		/// <summary> Returns all dirty vertex positions </summary>
		public List<VertexIDPosition> GetDirtyVertexPositions()
		{
			return dirtyPositionCache;
		}

		/// <summary> Returns all vertex positions </summary>
		public List<VertexIDPosition> GetAllVertexPositions()
		{
			List<VertexIDPosition> result = new List<VertexIDPosition>();
			var vertexDataArray = EntityManager.CreateEntityQuery(typeof(VertexData), typeof(VertexAddressBufferElement)).ToComponentDataArray<VertexData>(Allocator.TempJob);
			foreach (var vertexData in vertexDataArray)
			{
				result.Add(new VertexIDPosition()
				{
					vertexID = vertexData.vertexID,
					globalPosition = vertexData.globalPosition
				});
			}
			vertexDataArray.Dispose();
			return result;
		}

		/// <summary> Clears the position cache the dirtyIDCache </summary>
		public void ClearCache()
		{
			dirtyPositionCache.Clear();
			dirtyIDCache.Clear();
		}
		#endregion


		#region Load
		private static int nextVertexID = 1;
		public static int GetNextVertexID() => nextVertexID++;
		public static void LoadVertices(MeshController meshController)
		{
			EntityManager manager = World.Active.EntityManager;

			Vector3[] vertices = meshController.GetMesh().vertices;

			// The vertices sorted in position groups
			Dictionary<Vector3, List<int>> vertexGroups = new Dictionary<Vector3, List<int>>();

			#region Pregrouping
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


			#region Prefab Entity
			Entity prefabEntity = manager.CreateEntity();
			manager.AddComponentData<VertexData>(prefabEntity, new VertexData());
			manager.AddBuffer<VertexAddressBufferElement>(prefabEntity);
			#endregion


			NativeArray<Entity> entities = new NativeArray<Entity>(vertexGroups.Count, Allocator.Temp);
			manager.Instantiate(prefabEntity, entities);

			int e = 0;
			foreach (var group in vertexGroups)
			{
				Entity entity = entities[e];

				manager.SetComponentData<VertexData>(entity, new VertexData()
				{
					vertexID = GetNextVertexID(),
					meshID = meshController.meshID,
					globalPosition = group.Key
				});

				var indexBuffer = manager.GetBuffer<VertexAddressBufferElement>(entity);
				foreach (int index in group.Value)
				{
					indexBuffer.Add(new VertexAddress(meshController.meshID, index));
				}

				manager.SetName(entity, "VertexData [" + e + "]");
				e++;
			}
			entities.Dispose();

			manager.DestroyEntity(prefabEntity);
			Debug.Log("Loaded " + vertexGroups.Count + " VertexGroups for Mesh " + meshController.meshID);
		}
		#endregion

		#region Create
		public VertexDataPair DuplicateVertexData(Entity originalEntity)
		{
			VertexData originalVertexData = EntityManager.GetComponentData<VertexData>(originalEntity);

			Entity newVertexEntity = EntityManager.CreateEntity();

			#region VertexData
			VertexData newVertexData = new VertexData()
			{
				vertexID = GetNextVertexID(),
				globalPosition = originalVertexData.globalPosition,
				meshID = originalVertexData.meshID
			};

			EntityManager.AddComponentData<VertexData>(newVertexEntity, newVertexData);
			#endregion

			#region Address Buffer
			MeshController meshController = MeshController.GetMeshController(originalVertexData.meshID);

			var newBuffer = EntityManager.AddBuffer<VertexAddressBufferElement>(newVertexEntity);
			var originalBuffer = EntityManager.GetBuffer<VertexAddressBufferElement>(originalEntity);

			VertexDataPair result = new VertexDataPair(originalVertexData, newVertexData);

			foreach (var element in originalBuffer)
			{
				int newIndex = 0;
				newBuffer.Add(new VertexAddress(meshController.meshID, newIndex));

				result.indicesA.Add(element.address);
				result.indicesB.Add(new VertexAddress(meshController.meshID, newIndex));
			}
			#endregion
			return result;
		}

		public struct VertexDataPair
		{
			public VertexData vertexDataA;
			public VertexData vertexDataB;
			public List<VertexAddress> indicesA;
			public List<VertexAddress> indicesB;

			public VertexDataPair(VertexData vertexDataA, VertexData vertexDataB)
			{
				this.vertexDataA = vertexDataA;
				this.vertexDataB = vertexDataB;
				this.indicesA = new List<VertexAddress>();
				this.indicesB = new List<VertexAddress>();
			}
		}

		#endregion

	}
}
