using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;

namespace KAR.VRModel.Core.Meshes.Vertices
{

	// Caches the MeshVertexPositions and applies them to the vertexData components
	public class VertexUpdateSystem : JobComponentSystem
	{
		/// <summary> The cache of all the dirty vertices (Gets cleared in MeshUpdateSystem) </summary>
		private List<MeshVertexPosition> positionCache = new List<MeshVertexPosition>();

		/// <summary> The cache of all addresses of dirty vertices (Gets cleared in MeshUpdateSystem) </summary>
		private List<VertexAddress> addressCache = new List<VertexAddress>();

		public struct UpdatePositionJob : IJobForEach<VertexData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<MeshVertexPosition> meshVertexPositions;
			public void Execute(ref VertexData vertexData)
			{
				for (int i = 0; i < meshVertexPositions.Length; i++)
				{
					MeshVertexPosition position = meshVertexPositions[i];

					if (position.address == vertexData.address)
					{
						vertexData.globalPosition = position.globalPosition;
						vertexData.dirty = true;
						return; // We can exit here because the address was already found and there should be no duplicates
					}
				}
			}
		}

		public void SetVertexPositions(params MeshVertexPosition[] meshVertexPositions)
		{
			positionCache.AddRange(meshVertexPositions);

			foreach (var position in meshVertexPositions)
			{
				addressCache.Add(position.address);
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

		public void ClearCache()
		{
			positionCache.Clear();
			addressCache.Clear();
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			NativeArray<MeshVertexPosition> positions = new NativeArray<MeshVertexPosition>(positionCache.ToArray(), Allocator.TempJob);
			UpdatePositionJob positionJob = new UpdatePositionJob()
			{
				meshVertexPositions = positions
			};
			var positionJobHandle = positionJob.Schedule(this, inputDeps);

			return positionJobHandle;
		}
	}
}