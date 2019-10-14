using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Edges
{
	[UpdateBefore(typeof(MeshUpdateGroup))]
	public class EdgeUpdateTransformSystem : JobComponentSystem
	{
		public struct UpdateTransformJob : IJobForEach<EdgeData, Translation, Rotation, NonUniformScale>
		{
			public void Execute([ReadOnly] ref EdgeData edgeData, ref Translation translation, ref Rotation rotation, ref NonUniformScale scale)
			{
				if (edgeData.dirty)
				{
					float3 posA = edgeData.positionA;
					float3 posB = edgeData.positionB;

					float3 center = (posA + posB) * 0.5f;
					translation.Value = center;
					rotation.Value = Quaternion.LookRotation(posB - posA, Vector3.up);

					float distance = Vector3.Distance(posA, posB);
					scale.Value = new float3(0.01f, 0.01f, distance);
					edgeData.dirty = false;
				}
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			UpdateTransformJob updateTransformJob = new UpdateTransformJob();

			return updateTransformJob.Schedule(this, inputDeps);
		}
	}
}