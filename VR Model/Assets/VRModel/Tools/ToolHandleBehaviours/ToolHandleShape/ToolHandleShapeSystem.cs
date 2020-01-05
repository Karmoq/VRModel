using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Systems;
using UnityEngine;
using static Unity.Physics.Systems.StepPhysicsWorld;

namespace KAR.VRModel.Tools
{
	[UpdateAfter(typeof(BuildPhysicsWorld))]
	[UpdateBefore(typeof(ExportPhysicsWorld))]
	[UpdateBefore(typeof(EndFramePhysicsSystem))]
	public class ToolHandleShapeSystem : JobComponentSystem
	{
		public static List<ToolHandleShape> toolHandles = new List<ToolHandleShape>();

		public BuildPhysicsWorld buildPhysicsWorld;
		public StepPhysicsWorld stepPhysicsWorld;

		private Stopwatch stopWatch = new Stopwatch();
		protected override void OnCreate()
		{
			buildPhysicsWorld = World.GetOrCreateSystem<BuildPhysicsWorld>();
			stepPhysicsWorld = World.GetOrCreateSystem<StepPhysicsWorld>();
			stopWatch.Start();
		}

		public struct CollisionJob : ICollisionEventsJob
		{
			[ReadOnly] public NativeArray<int> toolHandleIndices;
			[ReadOnly] public PhysicsWorld physicsWorld;
			public NativeMultiHashMap<int, int>.ParallelWriter toolHandleCollisions; // Key: toolHandleIndex, Value: collided rigidBodyIndex
			public void Execute(CollisionEvent collisionEvent)
			{
				UnityEngine.Debug.Log(collisionEvent.Normal);
				for (int i = 0; i < toolHandleIndices.Length; i++)
				{
					int toolHandleIndex = toolHandleIndices[i];

					if (collisionEvent.BodyIndices.BodyAIndex == toolHandleIndex)
					{
						toolHandleCollisions.Add(toolHandleIndex, collisionEvent.BodyIndices.BodyAIndex);
					}
					else if (collisionEvent.BodyIndices.BodyBIndex == toolHandleIndex)
					{
						toolHandleCollisions.Add(toolHandleIndex, collisionEvent.BodyIndices.BodyBIndex);
					}
				}
			}
		}

		public struct TriggerJob : ITriggerEventsJob
		{
			[ReadOnly] public NativeArray<int> toolHandleIndices;
			[ReadOnly] public PhysicsWorld physicsWorld;
			public NativeMultiHashMap<int, int>.ParallelWriter toolHandleCollisions; // Key: toolHandleIndex, Value: collided rigidBodyIndex

			public void Execute(TriggerEvent triggerEvent)
			{
				UnityEngine.Debug.Log(triggerEvent.ColliderKeys);
				for (int i = 0; i < toolHandleIndices.Length; i++)
				{
					int toolHandleIndex = toolHandleIndices[i];

					if (triggerEvent.BodyIndices.BodyAIndex == toolHandleIndex)
					{
						toolHandleCollisions.Add(toolHandleIndex, triggerEvent.BodyIndices.BodyAIndex);
					}
					else if (triggerEvent.BodyIndices.BodyBIndex == toolHandleIndex)
					{
						toolHandleCollisions.Add(toolHandleIndex, triggerEvent.BodyIndices.BodyBIndex);
					}
				}
			}
		}



		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			inputDeps = JobHandle.CombineDependencies(inputDeps, buildPhysicsWorld.FinalJobHandle);
			inputDeps = JobHandle.CombineDependencies(inputDeps, stepPhysicsWorld.FinalJobHandle);
			if (stopWatch.ElapsedMilliseconds > 20)
			{

				NativeArray<int> toolHandleIndices = new NativeArray<int>(toolHandles.Count, Allocator.TempJob);
				for (int i = 0; i < toolHandleIndices.Length; i++)
				{
					toolHandleIndices[i] = toolHandles[i].rigidbodyIndex;
				}

				NativeMultiHashMap<int, int> toolHandleCollisions = new NativeMultiHashMap<int, int>(8128, Allocator.TempJob);
				// CollisionJob collisionJob = new CollisionJob()
				// {
				// 	toolHandleIndices = toolHandleIndices,
				// 	toolHandleCollisions = toolHandleCollisions.AsParallelWriter(),
				// 	physicsWorld = buildPhysicsWorld.PhysicsWorld
				// };

				// JobHandle collisionJobHandle = collisionJob.Schedule(stepPhysicsWorld.Simulation, ref buildPhysicsWorld.PhysicsWorld, inputDeps);
				// collisionJobHandle.Complete();

				TriggerJob triggerJob = new TriggerJob()
				{
					toolHandleIndices = toolHandleIndices,
					toolHandleCollisions = toolHandleCollisions.AsParallelWriter(),
					physicsWorld = buildPhysicsWorld.PhysicsWorld,
				};

				// SimulationStepInput stepInput = new SimulationStepInput()
				// {
				// 	Gravity = float3.zero,
				// 	NumSolverIterations = 4,
				// 	World = buildPhysicsWorld.PhysicsWorld,
				// 	TimeStep = 0.1f,
				// 	ThreadCountHint = 4,
				// 	SynchronizeCollisionWorld = true,
				// };

				// buildPhysicsWorld.Update();
				// UnityEngine.Time.timeScale = 1;
				// stepPhysicsWorld.Simulation.Step(stepInput);
				// stepPhysicsWorld.Update();


				JobHandle triggerJobHandle = triggerJob.Schedule(stepPhysicsWorld.Simulation, ref buildPhysicsWorld.PhysicsWorld, inputDeps);
				triggerJobHandle.Complete();

				UnityEngine.Debug.Log(toolHandleCollisions.Length);

				toolHandleIndices.Dispose();
				toolHandleCollisions.Dispose();

				stopWatch.Restart();
				return triggerJobHandle;
			}
			return inputDeps;
		}
	}
}