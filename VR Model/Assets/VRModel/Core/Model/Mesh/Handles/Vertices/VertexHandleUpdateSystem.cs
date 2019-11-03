using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Transforms;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes.Handles
{

	// Updates the vertexhandles
	[UpdateInGroup(typeof(HandleUpdateGroup))]
	[AlwaysUpdateSystem]
	public class VertexHandleUpdateSystem : JobComponentSystem
	{

		private static bool refreshAll = false;

		public static void RefreshAll()
		{
			refreshAll = true;
		}

		[BurstCompile]
		public struct UpdatePositionJob : IJobForEach<VertexHandleData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<MeshVertexPosition> dirtyPositions;
			public bool forceUpdate;
			public void Execute(ref VertexHandleData vertexHandle)
			{
				if (forceUpdate) vertexHandle.dirty = true;
				if (vertexHandle.dirty)
				{
					for (int i = 0; i < dirtyPositions.Length; i++)
					{
						var dirtyPosition = dirtyPositions[i];
						if (dirtyPosition.address == vertexHandle.address)
						{
							vertexHandle.globalPosition = dirtyPosition.globalPosition;
							return;
						}
					}
				}
			}
		}

		[BurstCompile]
		public struct UpdateTransformJob : IJobForEach<VertexHandleData, Translation, NonUniformScale>
		{
			public float handleSize;
			public void Execute(ref VertexHandleData vertexHandle, ref Translation translation, ref NonUniformScale scale)
			{
				scale.Value = Vector3.one * handleSize;
				translation.Value = vertexHandle.globalPosition;
			}
		}


		[BurstCompile]
		public struct CleanJob : IJobForEach<VertexHandleData>
		{
			public void Execute(ref VertexHandleData vertexHandle)
			{
				vertexHandle.dirty = false;
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			// if (Handles.mode != HandleMode.Vertices) return inputDeps;


			#region Update Positions
			MeshVertexPosition[] meshVertexPositions;
			if (refreshAll)
			{
				meshVertexPositions = MeshController.GetMeshVertexPositions().ToArray();
			}
			else
			{
				meshVertexPositions = World.Active.GetExistingSystem<VertexUpdateSystem>()?.GetDirtyVertices().ToArray();
			}

			NativeArray<MeshVertexPosition> meshVertexPositionArray = new NativeArray<MeshVertexPosition>(meshVertexPositions, Allocator.TempJob);
			var positionJob = new UpdatePositionJob()
			{
				forceUpdate = refreshAll,
				dirtyPositions = meshVertexPositionArray
			};

			inputDeps = positionJob.Schedule(this, inputDeps);
			#endregion

			#region Update Transform
			var transformJob = new UpdateTransformJob()
			{
				handleSize = VRModelConfig.singleton.vertexHandleSize
			};
			inputDeps = transformJob.Schedule(this, inputDeps);
			#endregion

			#region Clean
			var cleanJob = new CleanJob();
			inputDeps = cleanJob.Schedule(this, inputDeps);
			#endregion

			refreshAll = false;

			return inputDeps;
		}
	}
}