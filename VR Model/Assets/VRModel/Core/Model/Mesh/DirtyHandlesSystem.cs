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
			public NativeArray<VertexID> dirtyVertexIDs;

			public void Execute(ref VertexHandleData vertexHandle)
			{
				if (!vertexHandle.dirty)
				{
					for (int i = 0; i < dirtyVertexIDs.Length; i++)
					{
						var dirtyVertexID = dirtyVertexIDs[i];
						if (dirtyVertexID == vertexHandle.vertexID)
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
			public NativeArray<VertexID> dirtyVertexIDs;

			public void Execute(ref EdgeHandleData edgeHandle)
			{
				if (!edgeHandle.dirty)
				{
					for (int i = 0; i < dirtyVertexIDs.Length; i++)
					{
						var dirtyVertexID = dirtyVertexIDs[i];

						if (dirtyVertexID == edgeHandle.vertexIDA
						|| dirtyVertexID == edgeHandle.vertexIDB)
						{
							edgeHandle.dirty = true;
							return;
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
			public NativeArray<VertexID> dirtyVertexIDs;
			public void Execute(ref TriangleHandleData triangleHandle)
			{
				if (!triangleHandle.positionsDirty)
				{
					for (int i = 0; i < dirtyVertexIDs.Length; i++)
					{
						var dirtyVertexID = dirtyVertexIDs[i];

						if (dirtyVertexID == triangleHandle.vertexIDA
						|| dirtyVertexID == triangleHandle.vertexIDB
						|| dirtyVertexID == triangleHandle.vertexIDC)
						{
							triangleHandle.positionsDirty = true;
							return;
						}
					}
				}
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			var dirtyVertexIDs = vertexUpdateSystem?.GetDirtyVertexIDs();
			if (dirtyVertexIDs == null || dirtyVertexIDs.Count == 0) return inputDeps;

			#region Vertices
			NativeArray<VertexID> dirtyVertexIDArrayVert = new NativeArray<VertexID>(dirtyVertexIDs.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
			var dirtyVertexHandlesJob = new DirtyVertexHandlesJob()
			{
				dirtyVertexIDs = dirtyVertexIDArrayVert
			};
			inputDeps = dirtyVertexHandlesJob.Schedule(this, inputDeps);
			#endregion


			#region Edges
			NativeArray<VertexID> dirtyVertexIDArrayEdge = new NativeArray<VertexID>(dirtyVertexIDs.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
			var dirtyEdgeHandlesJob = new DirtyEdgeHandlesJob()
			{
				dirtyVertexIDs = dirtyVertexIDArrayEdge
			};
			inputDeps = dirtyEdgeHandlesJob.Schedule(this, inputDeps);
			#endregion


			#region Triangles
			NativeArray<VertexID> dirtyVertexIDArrayTri = new NativeArray<VertexID>(dirtyVertexIDs.ToArray(), Allocator.TempJob); // Gets deallocated after the respective job
			var dirtyTriangleHandlesJob = new DirtyTriangleHandlesJob()
			{
				dirtyVertexIDs = dirtyVertexIDArrayTri
			};
			inputDeps = dirtyTriangleHandlesJob.Schedule(this, inputDeps);
			#endregion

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