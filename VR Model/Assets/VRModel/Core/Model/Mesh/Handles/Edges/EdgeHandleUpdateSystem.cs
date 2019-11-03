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
			public NativeArray<MeshVertexPosition> dirtyPositions;
			public bool forceUpdate;
			public void Execute(ref EdgeHandleData edgeData)
			{
				bool updatedA = false;
				bool updatedB = false;
				if (forceUpdate) edgeData.dirty = true;
				if (edgeData.dirty)
				{
					for (int i = 0; i < dirtyPositions.Length; i++)
					{
						var vertexPosition = dirtyPositions[i];
						// Compare the meshIndex of the edge with the meshIndex of the address
						if (vertexPosition.address.meshID == edgeData.meshID)
						{
							// Compare the two vertex indices of the edge with the vertex index of the address
							if (edgeData.indexA == vertexPosition.address.vertexIndex)
							{
								edgeData.positionA = vertexPosition.globalPosition;
								updatedA = true;
							}
							else if (edgeData.indexB == vertexPosition.address.vertexIndex)
							{
								edgeData.positionB = vertexPosition.globalPosition;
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
		}

		[BurstCompile]
		public struct UpdateTransformJob : IJobForEach<EdgeHandleData, Translation, Rotation, NonUniformScale>
		{
			public float edgeHandleSize;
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
					scale.Value = new float3(edgeHandleSize, edgeHandleSize, distance);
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
			UpdatePositionsJob positionsJob = new UpdatePositionsJob()
			{
				forceUpdate = refreshAll, // Force an update to refresh all positions
				dirtyPositions = meshVertexPositionArray
			};
			inputDeps = positionsJob.Schedule(this, inputDeps);
			#endregion

			#region Update Transform
			UpdateTransformJob transformJob = new UpdateTransformJob()
			{
				edgeHandleSize = VRModelConfig.singleton.edgeHandleSize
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