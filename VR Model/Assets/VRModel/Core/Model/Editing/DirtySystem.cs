using KAR.ECS.Colliders;
using KAR.VRModel.Core.Meshes.Edges;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes
{

	[UpdateAfter(typeof(Vertices.VertexUpdateSystem))]
	[UpdateBefore(typeof(MeshUpdateGroup))]
	public class DirtySystem : JobComponentSystem
	{
		private NativeList<int> dirtyMeshes;

		// This is the array that contains the index pairs of mesh Indices and vertex Indices
		private NativeList<int> indexCache;

		protected override void OnCreate()
		{
			dirtyMeshes = new NativeList<int>(1, Allocator.Persistent);
			indexCache = new NativeList<int>(100, Allocator.Persistent);
		}

		protected override void OnDestroy()
		{
			dirtyMeshes.Dispose();
			indexCache.Dispose();
		}

		[BurstCompile]
		public struct DirtyEdgesJob : IJobForEach<EdgeData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<VertexAddress> dirtyIndices;
			public void Execute(ref EdgeData edgeData)
			{
				if (!edgeData.dirty)
				{
					for (int i = 0; i < dirtyIndices.Length; i++)
					{
						var address = dirtyIndices[i];
						if (address.meshIndex == edgeData.meshIndex)
						{
							if (address.vertexIndex == edgeData.indexA
							|| address.vertexIndex == edgeData.indexB)
							{
								edgeData.dirty = true;
								return;
							}
						}
					}
				}
			}
		}

		// TODO: Add DirtyTriangles Job
		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			if (MeshController.showEdges)
			{
				var _dirtyIndices = MeshController.GetDirtyIndices();
				NativeArray<VertexAddress> dirtyIndexArray = new NativeArray<VertexAddress>(_dirtyIndices.ToArray(), Allocator.TempJob);
				var dirtyEdgesJob = new DirtyEdgesJob()
				{
					dirtyIndices = dirtyIndexArray
				};
				JobHandle dirtyEdgesHandle = dirtyEdgesJob.Schedule(this, inputDeps);
				inputDeps = JobHandle.CombineDependencies(inputDeps, dirtyEdgesHandle);
			}
			return inputDeps;
		}
	}
}