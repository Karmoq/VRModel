using KAR.VRModel.Core.Meshes.Vertices;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Edges
{
	[UpdateInGroup(typeof(MeshUpdateGroup))]
	public class EdgeUpdateSystem : JobComponentSystem
	{
		public bool refreshAll = false; // Refreshes the positions of all edges

		[BurstCompile]
		public struct UpdatePositionsJob : IJobForEach<EdgeData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<MeshVertexPosition> vertexPositions;
			public bool forceUpdate;
			public void Execute(ref EdgeData edgeData)
			{
				bool updatedA = false;
				bool updatedB = false;
				if (forceUpdate) edgeData.dirty = true;
				if (edgeData.dirty)
				{
					for (int i = 0; i < vertexPositions.Length; i++)
					{
						var vertexPosition = vertexPositions[i];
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
		public struct UpdateTransformJob : IJobForEach<EdgeData, Translation, Rotation, NonUniformScale>
		{
			public float edgeHandleSize;
			public void Execute(ref EdgeData edgeData, ref Translation translation, ref Rotation rotation, ref NonUniformScale scale)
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
		public struct CleanJob : IJobForEach<EdgeData>
		{
			public void Execute(ref EdgeData edgeData)
			{
				edgeData.dirty = false;
			}
		}

		protected override JobHandle OnUpdate(JobHandle dependencies)
		{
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
				vertexPositions = meshVertexPositionArray
			};
			var positionJobHandle = positionsJob.Schedule(this, dependencies);
			#endregion

			dependencies = JobHandle.CombineDependencies(dependencies, positionJobHandle);

			#region Update Transform
			UpdateTransformJob transformJob = new UpdateTransformJob()
			{
				edgeHandleSize = VRModelConfig.singleton.edgeHandleSize
			};
			var transformJobHandle = transformJob.Schedule(this, dependencies);
			dependencies = JobHandle.CombineDependencies(dependencies, transformJobHandle);
			#endregion


			#region Clean
			var cleanJob = new CleanJob();
			var cleanJobHandle = cleanJob.Schedule(this, dependencies);
			dependencies = JobHandle.CombineDependencies(cleanJobHandle, dependencies);
			#endregion

			return dependencies;
		}
	}
}