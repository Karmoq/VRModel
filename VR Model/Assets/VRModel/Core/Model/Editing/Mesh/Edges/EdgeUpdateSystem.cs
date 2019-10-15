using System.Collections;
using System.Collections.Generic;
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
	public class UpdaeEdgeSystem : JobComponentSystem
	{
		[BurstCompile]
		public struct UpdatePositionsJob : IJobForEach<EdgeData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<MeshVertexPosition> vertexPositions;
			public void Execute(ref EdgeData edgeData)
			{
				bool updatedA = false;
				bool updatedB = false;
				if (edgeData.dirty)
				{
					for (int i = 0; i < vertexPositions.Length; i++)
					{
						var vertexPosition = vertexPositions[i];
						// Compare the meshIndex of the edge with the meshIndex of the address
						if (vertexPosition.address.meshIndex == edgeData.meshIndex)
						{
							// Compare the two vertex indices of the edge with the vertex index of the address
							if (vertexPosition.address.vertexIndex == edgeData.indexA)
							{
								edgeData.positionA = vertexPosition.globalPosition;
								updatedA = true;
							}
							else if (vertexPosition.address.vertexIndex == edgeData.indexB)
							{
								edgeData.positionB = vertexPosition.globalPosition;
								updatedB = true;
							}

							// If both positions were updated, we can exit this job
							if (updatedA == true && updatedB == true)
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
			public bool forceUpdate;
			public void Execute(ref EdgeData edgeData, ref Translation translation, ref Rotation rotation, ref NonUniformScale scale)
			{
				if (edgeData.dirty || forceUpdate)
				{
					// Position
					float3 center = (edgeData.positionA + edgeData.positionB) * 0.5f;
					translation.Value = center;
					edgeData.center = center;

					// Rotation
					rotation.Value = Quaternion.LookRotation(edgeData.positionB - edgeData.positionA, Vector3.up);

					// Scale
					float distance = Vector3.Distance(edgeData.positionA, edgeData.positionB);
					scale.Value = new float3(edgeHandleSize, edgeHandleSize, distance);
					edgeData.dirty = false;
				}
			}
		}

		protected override JobHandle OnUpdate(JobHandle dependencies)
		{
			#region Update Positions
			var meshVertexPositionList = MeshController.GetMeshVertexPositions().ToArray();
			NativeArray<MeshVertexPosition> meshVertexPositionArray = new NativeArray<MeshVertexPosition>(meshVertexPositionList, Allocator.TempJob);
			UpdatePositionsJob positionsJob = new UpdatePositionsJob()
			{
				vertexPositions = meshVertexPositionArray
			};
			var positionJobHandle = positionsJob.Schedule(this, dependencies);
			#endregion

			dependencies = JobHandle.CombineDependencies(dependencies, positionJobHandle);

			#region Update Transform
			UpdateTransformJob transformJob = new UpdateTransformJob()
			{
				forceUpdate = true,
				edgeHandleSize = VRModelConfig.singleton.edgeHandleSize
			};
			var transformJobHandle = transformJob.Schedule(this, dependencies);
			dependencies = JobHandle.CombineDependencies(dependencies, transformJobHandle);
			#endregion

			return dependencies;
		}
	}
}