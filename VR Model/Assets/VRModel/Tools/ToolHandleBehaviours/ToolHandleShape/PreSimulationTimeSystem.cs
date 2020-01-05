using Unity.Entities;
using Unity.Physics.Systems;
using UnityEngine;

[UpdateBefore(typeof(BuildPhysicsWorld))]
public class PreSimulationTimeSystem : ComponentSystem
{
	protected override void OnCreate()
	{

	}
	protected override void OnUpdate()
	{
		UnityEngine.Time.timeScale = 1;
	}
}
