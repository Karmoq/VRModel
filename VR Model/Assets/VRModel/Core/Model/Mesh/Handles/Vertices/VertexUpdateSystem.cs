using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;


namespace KAR.VRModel.Core.Meshes
{
	public class VertexUpdateSystem : JobComponentSystem
	{

		#region DOTS
		public struct UpdatePositionJob : IJobForEach<VertexData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<MeshVertexPosition> dirtyPositions;
			public void Execute(ref VertexData vertexData)
			{
				for (int i = 0; i < dirtyPositions.Length; i++)
				{
					MeshVertexPosition position = dirtyPositions[i];

					if (position.address == vertexData.address)
					{
						vertexData.globalPosition = position.globalPosition;
						vertexData.dirty = true;
						return; // We can exit here because the address was already found and there should be no duplicates
					}
				}
			}
		}


		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			NativeArray<MeshVertexPosition> positions = new NativeArray<MeshVertexPosition>(positionCache.ToArray(), Allocator.TempJob);
			UpdatePositionJob positionJob = new UpdatePositionJob()
			{
				dirtyPositions = positions
			};
			var positionJobHandle = positionJob.Schedule(this, inputDeps);
			UnityEngine.Debug.Log(positionCache.Count);
			return positionJobHandle;
		}
		#endregion


		#region Position Caches
		/// <summary> The cache of all the dirty vertices (Gets cleared in MeshUpdateSystem) </summary>
		private List<MeshVertexPosition> positionCache = new List<MeshVertexPosition>();

		/// <summary> The cache of all addresses of dirty vertices (Gets cleared in MeshUpdateSystem) </summary>
		private List<VertexAddress> addressCache = new List<VertexAddress>();

		/// <summary> Adds a position to the positionCache and the addresscache </summary>
		public void SetVertexPositions(params MeshVertexPosition[] meshVertexPositions)
		{
			foreach (var position in meshVertexPositions)
			{
				if (!addressCache.Contains(position.address)) // Check so there are no duplicates to prevent jittering
				{
					addressCache.Add(position.address);
					positionCache.Add(position);
				}
			}
		}

		/// <summary> Returns the addresses of all dirty Vertices </summary>
		public List<VertexAddress> GetDirtyAddresses()
		{
			return addressCache;
		}

		/// <summary> Returns all dirty MeshVertexPositions </summary>
		public List<MeshVertexPosition> GetDirtyVertices()
		{
			return positionCache;
		}

		/// <summary> Clears the positionCache and the addressCache </summary>
		public void ClearCache()
		{
			positionCache.Clear();
			addressCache.Clear();
		}
		#endregion
	}
}