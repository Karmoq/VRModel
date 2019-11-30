using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes
{
	public class VertexUpdateSystem : JobComponentSystem
	{
		// #region DOTS
		// public struct UpdatePositionJob : IJobForEach<VertexData>
		// {
		// 	[ReadOnly]
		// 	[DeallocateOnJobCompletion]
		// 	public NativeArray<VertexIDPosition> dirtyIDPositions;
		// 	public void Execute(ref VertexData vertexData)
		// 	{
		// 		for (int i = 0; i < dirtyIDPositions.Length; i++)
		// 		{
		// 			var dirtyIDPosition = dirtyIDPositions[i];

		// 			if (dirtyIDPosition.vertexID == vertexData.vertexID)
		// 			{
		// 				vertexData.globalPosition = dirtyIDPosition.globalPosition;
		// 				vertexData.dirty = true;
		// 				return; // We can exit here because the address was already found and there should be no duplicates
		// 			}
		// 		}
		// 	}
		// }

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			// NativeArray<VertexIDPosition> positions = new NativeArray<VertexIDPosition>(dirtyPositionCache.ToArray(), Allocator.TempJob);
			// UpdatePositionJob positionJob = new UpdatePositionJob()
			// {
			// 	dirtyIDPositions = positions
			// };
			// inputDeps = positionJob.Schedule(this, inputDeps);
			return inputDeps;
		}
		// #endregion



		#region Utility Functions
		public static VertexHandleData GetVertexDataFromVertexAddress(VertexAddress address)
		{
			var entityQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexHandleData), typeof(VertexAddressBufferElement));
			if (entityQuery == null) return VertexHandleData.Null;

			NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexHandleData> vertexDataArray = entityQuery.ToComponentDataArray<VertexHandleData>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexHandleData vertexData = vertexDataArray[i];
				if (vertexData.vertexID.meshID == address.meshID)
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
			return VertexHandleData.Null;
		}

		// TODO: Convert this into a paralleljob
		public static Dictionary<VertexAddress, VertexHandleData> GetVertexDatasFromVertexAddresses(List<VertexAddress> addresses)
		{
			var entityQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexHandleData), typeof(VertexAddressBufferElement));
			if (entityQuery == null) return null;

			Dictionary<VertexAddress, VertexHandleData> result = new Dictionary<VertexAddress, VertexHandleData>();

			NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexHandleData> vertexDataArray = entityQuery.ToComponentDataArray<VertexHandleData>(Allocator.TempJob);

			for (int b = 0; b < addresses.Count; b++)
			{
				VertexAddress address = addresses[b];
				bool found = false;
				for (int a = 0; a < entityArray.Length; a++)
				{
					Entity entity = entityArray[a];
					VertexHandleData vertexData = vertexDataArray[a];
					if (vertexData.meshID == address.meshID)
					{
						var addressBuffer = World.Active.EntityManager.GetBuffer<VertexAddressBufferElement>(entity);
						foreach (var entry in addressBuffer)
						{
							if (entry.address == address)
							{
								result.Add(address, vertexData);
								found = true; // Used for breaking out of the vertexHandle loop
								break;
							}
						}
					}
					if (found)
					{
						found = false;
						break;
					}
				}
			}

			entityArray.Dispose();
			vertexDataArray.Dispose();
			return result;
		}

		// TODO: Convert into a job to profit from Burst
		public static VertexID GetVertexIDFromVertexAddress(VertexAddress address)
		{
			var vertexHandleData = GetVertexDataFromVertexAddress(address);
			if (vertexHandleData != VertexHandleData.Null)
			{
				return vertexHandleData.vertexID;
			}
			return VertexID.Null;
		}

		public static Vector3 GetVertexPositionFromVertexAddress(VertexAddress address)
		{
			var vertexHandleData = GetVertexDataFromVertexAddress(address);
			if (vertexHandleData != VertexHandleData.Null)
			{
				return vertexHandleData.globalPosition;
			}
			return Vector3.zero;
		}

		public static VertexHandleData GetVertexDataFromVertexID(VertexID vertexID)
		{
			var entityQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexHandleData), typeof(VertexAddressBufferElement));
			if (entityQuery == null) return VertexHandleData.Null;

			NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexHandleData> vertexHandleDataArray = entityQuery.ToComponentDataArray<VertexHandleData>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexHandleData vertexHandleData = vertexHandleDataArray[i];
				if (vertexHandleData.vertexID == vertexID)
				{
					entityArray.Dispose();
					vertexHandleDataArray.Dispose();
					return vertexHandleData;
				}
			}
			entityArray.Dispose();
			vertexHandleDataArray.Dispose();
			return VertexHandleData.Null;
		}

		public static List<VertexHandleData> GetVertexDataFromVertexID(params VertexID[] vertexIDs)
		{
			var entityQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexHandleData), typeof(VertexAddressBufferElement));
			if (entityQuery == null) return null;

			List<VertexHandleData> result = new List<VertexHandleData>();

			NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexHandleData> vertexHandleDataArray = entityQuery.ToComponentDataArray<VertexHandleData>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexHandleData vertexHandleData = vertexHandleDataArray[i];

				for (int j = 0; j < vertexIDs.Length; j++)
				{
					if (vertexHandleData.vertexID == vertexIDs[j])
					{
						result.Add(vertexHandleData);
						continue;
					}
				}
			}
			entityArray.Dispose();
			vertexHandleDataArray.Dispose();

			return result;
		}

		public static Vector3 GetVertexPositionFromVertexID(VertexID vertexID)
		{
			var vertexHandleData = GetVertexDataFromVertexID(vertexID);
			if (vertexHandleData != VertexHandleData.Null)
			{
				return vertexHandleData.globalPosition;
			}
			return Vector3.zero;
		}
		#endregion

		#region Position Caches
		/// <summary> The cache of all the dirty vertex positions (Gets cleared in MeshUpdateSystem) </summary>
		private List<VertexIDPosition> dirtyPositionCache = new List<VertexIDPosition>();

		/// <summary> The cache of all addresses of dirty vertices (Gets cleared in MeshUpdateSystem) </summary>
		private List<VertexID> dirtyIDCache = new List<VertexID>();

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
		public List<VertexID> GetDirtyVertexIDs()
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
			var vertexHandleDataArray = EntityManager.CreateEntityQuery(typeof(VertexHandleData), typeof(VertexAddressBufferElement)).ToComponentDataArray<VertexHandleData>(Allocator.TempJob);
			foreach (var vertexHandleData in vertexHandleDataArray)
			{
				result.Add(new VertexIDPosition()
				{
					vertexID = vertexHandleData.vertexID,
					globalPosition = vertexHandleData.globalPosition
				});
			}
			vertexHandleDataArray.Dispose();
			return result;
		}

		/// <summary> Clears the position cache the dirtyIDCache </summary>
		public void ClearCache()
		{
			dirtyPositionCache.Clear();
			dirtyIDCache.Clear();
		}
		#endregion

	}
}