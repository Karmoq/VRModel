using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	[UpdateInGroup(typeof(HandleUpdateGroup))]
	[AlwaysUpdateSystem]
	public class EdgeHandleUpdateSystem : JobComponentSystem
	{
		private static bool refreshAll = false; // Refreshes the positions of all edges
		public static void RefreshAll()
		{
			refreshAll = true;
		}


		[BurstCompile]
		public struct UpdatePositionsJob : IJobForEach<EdgeHandleData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<VertexIDPosition> dirtyVertices;
			public bool forceUpdate;
			public void Execute(ref EdgeHandleData edgeData)
			{
				bool updatedA = false;
				bool updatedB = false;
				if (forceUpdate) edgeData.dirty = true;
				if (edgeData.dirty)
				{
					for (int i = 0; i < dirtyVertices.Length; i++)
					{
						var dirtyVertex = dirtyVertices[i];

						// Compare the two vertexIDs of the edge with the vertexID
						if (edgeData.vertexIDA == dirtyVertex.vertexID)
						{
							edgeData.positionA = dirtyVertex.globalPosition;
							updatedA = true;
						}
						else if (edgeData.vertexIDB == dirtyVertex.vertexID)
						{
							edgeData.positionB = dirtyVertex.globalPosition;
							updatedB = true;
						}

						// If both positions were updated, we can exit this job
						if (updatedA && updatedB)
						{
							return;
						}
					}
				}
			}
		}

		[BurstCompile]
		public struct UpdateTransformJob : IJobForEach<EdgeHandleData, Translation, Rotation, NonUniformScale>
		{
			public float edgeHandleSize;
			public float handleSizeMultiplier;
			public void Execute(ref EdgeHandleData edgeData, ref Translation translation, ref Rotation rotation, ref NonUniformScale scale)
			{
				if (edgeData.dirty)
				{
					// Position
					float3 center = (edgeData.positionA + edgeData.positionB) * 0.5f;
					translation.Value = center;
					edgeData.center = center;

					// Rotation
					Vector3 lookDirection = edgeData.positionB - edgeData.positionA;
					if (!lookDirection.Equals(Vector3.zero))
					{
						rotation.Value = Quaternion.LookRotation(lookDirection, Vector3.up);
					}

					// Scale
					float distance = Vector3.Distance(edgeData.positionA, edgeData.positionB);
					scale.Value = new float3(edgeHandleSize * handleSizeMultiplier, edgeHandleSize * handleSizeMultiplier, distance);
					edgeData.dirty = false;
				}
			}
		}

		[BurstCompile]
		public struct CleanJob : IJobForEach<EdgeHandleData>
		{
			public void Execute(ref EdgeHandleData edgeData)
			{
				edgeData.dirty = false;
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			// if (Handles.mode != HandleMode.Edges) return inputDeps;


			#region Update Positions
			VertexIDPosition[] meshVertexPositions;
			if (refreshAll)
			{
				meshVertexPositions = World.GetExistingSystem<VertexUpdateSystem>()?.GetAllVertexPositions().ToArray();
			}
			else
			{
				meshVertexPositions = World.GetExistingSystem<VertexUpdateSystem>()?.GetDirtyVertexPositions().ToArray();
			}

			NativeArray<VertexIDPosition> meshVertexPositionArray = new NativeArray<VertexIDPosition>(meshVertexPositions, Allocator.TempJob);
			UpdatePositionsJob positionsJob = new UpdatePositionsJob()
			{
				forceUpdate = refreshAll, // Force an update to refresh all positions
				dirtyVertices = meshVertexPositionArray
			};
			inputDeps = positionsJob.Schedule(this, inputDeps);
			#endregion

			#region Update Transform
			UpdateTransformJob transformJob = new UpdateTransformJob()
			{
				edgeHandleSize = VRModelConfig.singleton.edgeHandleSize,
				handleSizeMultiplier = HandleRenderSystem.handleSizeMultiplier,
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