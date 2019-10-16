using System.Collections;
using System.Collections.Generic;
using KAR.VRModel;
using Unity.Burst;
using Unity.Entities;
using Unity.Jobs;
using Unity.Transforms;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes
{
	[UpdateInGroup(typeof(MeshUpdateGroup))]
	public class VertexUpdateTransformSystem : JobComponentSystem
	{
		[BurstCompile]
		public struct VertexUpdateJob : IJobForEach<VertexData, NonUniformScale>
		{
			public float vertexSize;
			public void Execute(ref VertexData vertexData, ref NonUniformScale scale)
			{
				scale.Value = Vector3.one * vertexSize;
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			VertexUpdateJob updateJob = new VertexUpdateJob()
			{
				vertexSize = VRModelConfig.singleton.vertexHandleSize
			};

			return updateJob.Schedule(this, inputDeps);
		}
	}
}