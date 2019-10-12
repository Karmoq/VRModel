using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Jobs;
using Unity.Physics;
using Unity.Physics.Systems;
using UnityEngine;


[UpdateAfter(typeof(StepPhysicsWorld)), UpdateBefore(typeof(EndFramePhysicsSystem))]
public class TriggerEventSystem : JobComponentSystem
{

	BuildPhysicsWorld buildPhysicsWorldSystem;
	StepPhysicsWorld stepPhysicsWorldSystem;
	EndFramePhysicsSystem endFramePhysicsSystem;

	EndSimulationEntityCommandBufferSystem commandBufferSystem;

	protected override void OnCreate()
	{
		buildPhysicsWorldSystem = World.GetOrCreateSystem<BuildPhysicsWorld>();
		stepPhysicsWorldSystem = World.GetOrCreateSystem<StepPhysicsWorld>();
		endFramePhysicsSystem = World.GetOrCreateSystem<EndFramePhysicsSystem>();
		commandBufferSystem = World.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();
	}

	protected override JobHandle OnUpdate(JobHandle inputDeps)
	{
		inputDeps = JobHandle.CombineDependencies(
			inputDeps,
			buildPhysicsWorldSystem.FinalJobHandle,
			stepPhysicsWorldSystem.FinalSimulationJobHandle);


		TriggerEventJob triggerEventJob = new TriggerEventJob()
		{
			commandBuffer = commandBufferSystem.CreateCommandBuffer()
		};

		JobHandle triggerEventJobHandle = triggerEventJob.Schedule(
			stepPhysicsWorldSystem.Simulation,
			ref buildPhysicsWorldSystem.PhysicsWorld,
			inputDeps
		);

		endFramePhysicsSystem.HandlesToWaitFor.Add(triggerEventJobHandle);

		commandBufferSystem.AddJobHandleForProducer(triggerEventJobHandle);
		return triggerEventJobHandle;
	}

	protected unsafe struct TriggerEventJob : ITriggerEventsJob
	{
		public EntityCommandBuffer commandBuffer;
		public void Execute(TriggerEvent triggerEvent)
		{
			Debug.Log("Triggered: " + triggerEvent.BodyIndices.BodyAIndex + " - " + triggerEvent.BodyIndices.BodyBIndex);

			commandBuffer.RemoveComponent<TriggerData>(triggerEvent.Entities.EntityA);
			commandBuffer.AddComponent<TriggerData>(triggerEvent.Entities.EntityA, new TriggerData());
		}
	}
}
