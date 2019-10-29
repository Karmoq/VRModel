using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;

namespace KAR.VRModel.Core.Meshes.Handles
{

	[UpdateAfter(typeof(VertexUpdateSystem))]
	[UpdateBefore(typeof(HandleUpdateGroup))]
	[AlwaysUpdateSystem]
	public class DirtyHandlesSystem : JobComponentSystem
	{
		private VertexUpdateSystem vertexUpdateSystem => World.Active.GetExistingSystem<VertexUpdateSystem>();

		protected override void OnStartRunning()
		{
			Handles.onChangeMode += OnHandleModeChange;
		}

		protected override void OnStopRunning()
		{
			Handles.onChangeMode -= OnHandleModeChange;
		}

		[BurstCompile]
		public struct DirtyVertexHandlesJob : IJobForEach<VertexHandleData>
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
		public struct DirtyEdgeHandlesJob : IJobForEach<EdgeHandleData>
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
		public struct DirtyTriangleHandlesJob : IJobForEach<TriangleHandleData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<VertexAddress> dirtyIndices;
			public void Execute(ref TriangleHandleData triangleHandle)
			{
				if (!triangleHandle.dirty)
				{
					for (int i = 0; i < dirtyIndices.Length; i++)
					{
						var address = dirtyIndices[i];
						if (address.meshID == triangleHandle.meshID)
						{
							if (address.vertexIndex == triangleHandle.indexA
							|| address.vertexIndex == triangleHandle.indexB
							|| address.vertexIndex == triangleHandle.indexC)
							{
								triangleHandle.dirty = true;
								return;
							}
						}
					}
					triangleHandle.dirty = false;
				}
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			var dirtyAddresses = vertexUpdateSystem?.GetDirtyAddresses();
			if (dirtyAddresses == null || dirtyAddresses.Count == 0) return inputDeps;

			if (Handles.mode == HandleMode.Vertices)
			{
				NativeArray<VertexAddress> dirtyAddressArray = new NativeArray<VertexAddress>(dirtyAddresses.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
				var dirtyVertexHandlesJob = new DirtyVertexHandlesJob()
				{
					dirtyAddresses = dirtyAddressArray
				};
				inputDeps = dirtyVertexHandlesJob.Schedule(this, inputDeps);
			}

			if (Handles.mode == HandleMode.Edges)
			{
				NativeArray<VertexAddress> dirtyAddressArray = new NativeArray<VertexAddress>(dirtyAddresses.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
				var dirtyEdgeHandlesJob = new DirtyEdgeHandlesJob()
				{
					dirtyAdresses = dirtyAddressArray
				};
				inputDeps = dirtyEdgeHandlesJob.Schedule(this, inputDeps);
			}

			if (Handles.mode == HandleMode.Triangles)
			{
				NativeArray<VertexAddress> dirtyAddressArray = new NativeArray<VertexAddress>(dirtyAddresses.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
				var dirtyTriangleHandlesJob = new DirtyTriangleHandlesJob()
				{
					dirtyIndices = dirtyAddressArray
				};
				inputDeps = dirtyTriangleHandlesJob.Schedule(this, inputDeps);
			}


			return inputDeps;
		}





		public static void OnHandleModeChange(HandleMode _mode)
		{
			switch (_mode)
			{
				case HandleMode.Vertices:
					VertexHandleUpdateSystem.RefreshAll();
					break;
				case HandleMode.Edges:
					EdgeHandleUpdateSystem.RefreshAll();
					break;
				case HandleMode.Triangles:
					TriangleHandleUpdateSystem.RefreshAll();
					break;
			}
		}

	}
}