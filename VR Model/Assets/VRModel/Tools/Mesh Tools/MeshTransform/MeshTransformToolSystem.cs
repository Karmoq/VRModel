using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Jobs;


namespace KAR.VRModel.Tools.Meshes
{
	[UpdateInGroup(typeof(ToolSystemGroup))]
	public class MeshTransformToolSystem : JobComponentSystem
	{


		protected override void OnCreate()
		{

		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			return inputDeps;
		}
	}
}