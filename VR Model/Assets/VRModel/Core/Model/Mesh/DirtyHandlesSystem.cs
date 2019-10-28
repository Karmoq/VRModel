using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;

namespace KAR.VRModel.Core.Meshes.Handles
{

	[UpdateAfter(typeof(VertexUpdateSystem))]
	[UpdateBefore(typeof(HandleUpdateGroup))]
	public class DirtyHandlesSystem : JobComponentSystem
	{
		private VertexUpdateSystem vertexUpdateSystem => World.Active.GetExistingSystem<VertexUpdateSystem>();


		[BurstCompile]
		public struct DirtyVerticesJob : IJobForEach<VertexHandleData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<VertexAddress> dirtyAddresses;

			public void Execute(ref VertexHandleData vertexHandle)
			{
				if (!vertexHandle.dirty)
				{
					for (int i = 0; i < dirtyAddresses.Length; i++)
					{
						var address = dirtyAddresses[i];
						if (address == vertexHandle.address)
						{
							vertexHandle.dirty = true;
							return;
						}
					}
				}
			}
		}

		[BurstCompile]
		public struct DirtyEdgesJob : IJobForEach<EdgeHandleData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<VertexAddress> dirtyAdresses;
			public void Execute(ref EdgeHandleData edgeHandle)
			{
				if (!edgeHandle.dirty)
				{
					for (int i = 0; i < dirtyAdresses.Length; i++)
					{
						var address = dirtyAdresses[i];
						if (address.meshID == edgeHandle.meshID)
						{
							if (address.vertexIndex == edgeHandle.indexA
							|| address.vertexIndex == edgeHandle.indexB)
							{
								edgeHandle.dirty = true;
								return;
							}
						}
					}
				}
			}
		}

		[BurstCompile]
		public struct DirtyTrianglesJob : IJobForEach<TriangleHandleData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<VertexAddress> dirtyIndices;
			public void Execute(ref TriangleHandleData triangleData)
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
			var dirtyAddresses = vertexUpdateSystem?.GetDirtyAddresses();
			if (dirtyAddresses == null || dirtyAddresses.Count == 0) return inputDeps;

			if (MeshController.showVertices)
			{
				NativeArray<VertexAddress> dirtyAddressArray = new NativeArray<VertexAddress>(dirtyAddresses.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
				var dirtyVerticesJob = new DirtyVerticesJob()
				{
					dirtyAddresses = dirtyAddressArray
				};
				inputDeps = dirtyVerticesJob.Schedule(this, inputDeps);
			}

			if (MeshController.showEdges)
			{
				NativeArray<VertexAddress> dirtyAddressArray = new NativeArray<VertexAddress>(dirtyAddresses.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
				var dirtyEdgesJob = new DirtyEdgesJob()
				{
					dirtyAdresses = dirtyAddressArray
				};
				inputDeps = dirtyEdgesJob.Schedule(this, inputDeps);
			}

			if (MeshController.showTriangles)
			{
				NativeArray<VertexAddress> dirtyAddressArray = new NativeArray<VertexAddress>(dirtyAddresses.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
				var dirtyTrianglesJob = new DirtyTrianglesJob()
				{
					dirtyIndices = dirtyAddressArray
				};
				inputDeps = dirtyTrianglesJob.Schedule(this, inputDeps);
			}
			return inputDeps;
		}
	}
}