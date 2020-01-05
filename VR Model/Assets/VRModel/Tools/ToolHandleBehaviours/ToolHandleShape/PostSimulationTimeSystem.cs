using Unity.Entities;
using Unity.Physics.Systems;
using UnityEngine;

[UpdateAfter(typeof(ExportPhysicsWorld))]
public class PostSimulationTimeSystem : ComponentSystem
{
	protected override void OnCreate()
	{

	}
	protected override void OnUpdate()
	{
		UnityEngine.Time.timeScale = 0;
	}
}
