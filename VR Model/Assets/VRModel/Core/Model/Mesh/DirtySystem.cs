using KAR.VRModel.Core.Meshes.Edges;
using KAR.VRModel.Core.Meshes.Triangles;
using KAR.VRModel.Core.Meshes.Vertices;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;

namespace KAR.VRModel.Core.Meshes
{

	[UpdateAfter(typeof(Vertices.VertexUpdateSystem))]
	[UpdateBefore(typeof(MeshUpdateGroup))]
	public class DirtySystem : JobComponentSystem
	{
		private VertexUpdateSystem vertexUpdateSystem => World.Active.GetExistingSystem<VertexUpdateSystem>();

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
						if (address.meshID == edgeData.meshID)
						{
							if (address.vertexIndex == edgeData.indexA
							|| address.vertexIndex == edgeData.indexB)
							{
								edgeData.dirty = true;
								return;
							}
						}
					}
					edgeData.dirty = false;
				}
			}
		}

		public struct DirtyTrianglesJob : IJobForEach<TriangleData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<VertexAddress> dirtyIndices;
			public void Execute(ref TriangleData triangleData)
			{
				if (!triangleData.dirty)
				{
					for (int i = 0; i < dirtyIndices.Length; i++)
					{
						var address = dirtyIndices[i];
						if (address.meshID == triangleData.meshID)
						{
							if (address.vertexIndex == triangleData.indexA
							|| address.vertexIndex == triangleData.indexB
							|| address.vertexIndex == triangleData.indexC)
							{
								triangleData.dirty = true;
								return;
							}
						}
					}
					triangleData.dirty = false;
				}
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			var dirtyAddresses = vertexUpdateSystem.GetDirtyAddresses();

			if (MeshController.showEdges)
			{
				NativeArray<VertexAddress> dirtyIndexArray = new NativeArray<VertexAddress>(dirtyAddresses.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
				var dirtyEdgesJob = new DirtyEdgesJob()
				{
					dirtyIndices = dirtyIndexArray
				};
				JobHandle dirtyEdgesHandle = dirtyEdgesJob.Schedule(this, inputDeps);
				inputDeps = JobHandle.CombineDependencies(inputDeps, dirtyEdgesHandle);
			}
			if (MeshController.showTriangles)
			{
				NativeArray<VertexAddress> dirtyIndexArray = new NativeArray<VertexAddress>(dirtyAddresses.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
				var dirtyTrianglesJob = new DirtyTrianglesJob()
				{
					dirtyIndices = dirtyIndexArray
				};
				JobHandle dirtyTrianglesHandle = dirtyTrianglesJob.Schedule(this, inputDeps);
				inputDeps = JobHandle.CombineDependencies(inputDeps, dirtyTrianglesHandle);
			}
			return inputDeps;
		}
	}
}