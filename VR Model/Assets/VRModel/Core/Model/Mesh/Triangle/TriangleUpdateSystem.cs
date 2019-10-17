using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes.Triangles
{
	[UpdateInGroup(typeof(MeshUpdateGroup))]
	public class TriangleUpdateSystem : JobComponentSystem
	{
		public bool refreshAll = false;


		[BurstCompile]
		public struct UpdatePositionsJob : IJobForEach<TriangleData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<MeshVertexPosition> vertexPositions;
			public bool forceUpdate;

			public void Execute(ref TriangleData triangleData)
			{
				// For early exiting the loop
				bool updatedA = false;
				bool updatedB = false;
				bool updatedC = false;

				if (forceUpdate) triangleData.dirty = true; // Dirty it so that all triangles get updated

				if (triangleData.dirty)
				{
					for (int i = 0; i < vertexPositions.Length; i++)
					{
						var vertexPosition = vertexPositions[i];

						if (vertexPosition.address.meshIndex == triangleData.meshIndex)
						{
							if (triangleData.indexA == vertexPosition.address.vertexIndex)
							{
								triangleData.positionA = vertexPosition.globalPosition;
								updatedA = true;
							}
							else if (triangleData.indexB == vertexPosition.address.vertexIndex)
							{
								triangleData.positionB = vertexPosition.globalPosition;
								updatedB = true;
							}
							else if (triangleData.indexC == vertexPosition.address.vertexIndex)
							{
								triangleData.positionC = vertexPosition.globalPosition;
								updatedC = true;
							}

							// Check for early exit
							if (updatedA && updatedB && updatedC)
							{
								return;
							}
						}
					}
				}
			}
		}

		[BurstCompile]
		public struct UpdateTransformJob : IJobForEach<TriangleData, Translation, Rotation>
		{
			public void Execute(ref TriangleData triangleData, ref Translation translation, ref Rotation rotation)
			{
				if (triangleData.dirty)
				{
					#region Position
					float3 posA = triangleData.positionA;
					float3 posB = triangleData.positionB;
					float3 posC = triangleData.positionC;

					float3 center = (posA + posB + posC) / 3;
					translation.Value = center;
					triangleData.center = center;
					#endregion

					#region Rotation
					Vector3 lookDirection = Vector3.Cross(posB - posA, posC - posA);
					if (!lookDirection.Equals(Vector3.zero))
					{
						rotation.Value = Quaternion.LookRotation(lookDirection, Vector3.up);
					}
					#endregion
				}
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			#region Update Positions
			MeshVertexPosition[] meshVertexPositions;
			if (refreshAll)
			{
				meshVertexPositions = MeshController.GetMeshVertexPositions().ToArray();
			}
			else
			{
				meshVertexPositions = MeshController.GetDirtyMeshVertexPositions().ToArray();
			}

			NativeArray<MeshVertexPosition> meshVertexPositionArray = new NativeArray<MeshVertexPosition>(meshVertexPositions, Allocator.TempJob);
			UpdatePositionsJob positionsJob = new UpdatePositionsJob()
			{
				forceUpdate = refreshAll,
				vertexPositions = meshVertexPositionArray
			};
			var positionsJobHandle = positionsJob.Schedule(this, inputDeps);
			#endregion

			inputDeps = JobHandle.CombineDependencies(positionsJobHandle, inputDeps);

			#region Update Transform
			UpdateTransformJob transformJob = new UpdateTransformJob();

			var transformJobHandle = transformJob.Schedule(this, inputDeps);
			#endregion

			inputDeps = JobHandle.CombineDependencies(transformJobHandle, inputDeps);

			return inputDeps;
		}
	}
}