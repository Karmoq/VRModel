using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Tools;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Transforms;
using UnityEngine;

namespace KAR.VRModel.Tools
{
	[UpdateAfter(typeof(StepPhysicsWorld))]
	[UpdateBefore(typeof(TransformSystemGroup))]
	public class ToolHandleShapeUpdateSystem : JobComponentSystem
	{
		public BuildPhysicsWorld buildPhysicsWorld;
		protected override void OnCreate()
		{
			buildPhysicsWorld = World.GetOrCreateSystem<BuildPhysicsWorld>();
		}

		[BurstCompile]
		[RequireComponentTag(typeof(HandleEntityBufferElement))]
		public unsafe struct GatherEntitiesJob : IJobForEachWithEntity<ToolHandleShapeData, Translation, Rotation, PhysicsCollider>
		{
			[ReadOnly] public PhysicsWorld physicsWorld;

			[NativeDisableParallelForRestriction]
			public BufferFromEntity<HandleEntityBufferElement> handleEntityBuffer;
			public void Execute(Entity entity, int index, ref ToolHandleShapeData toolHandleShapeData, [ReadOnly] ref Translation translation, [ReadOnly] ref Rotation rotation, [ReadOnly] ref PhysicsCollider physicsCollider)
			{
				ColliderDistanceInput input = new ColliderDistanceInput()
				{
					Collider = (Unity.Physics.Collider*)physicsCollider.Value.GetUnsafePtr(),
					MaxDistance = toolHandleShapeData.maxDistance,
					Transform = new RigidTransform(rotation.Value, translation.Value),
				};

				NativeList<DistanceHit> distanceHits = new NativeList<DistanceHit>(Allocator.Temp);
				physicsWorld.CalculateDistance(input, ref distanceHits);

				var buffer = handleEntityBuffer[entity];
				buffer.Clear();

				for (int i = 0; i < distanceHits.Length; i++)
				{
					DistanceHit hitInfo = distanceHits[i];

					if (hitInfo.Distance <= 0)
					{
						Entity hitEntity = physicsWorld.CollisionWorld.Bodies[hitInfo.RigidBodyIndex].Entity;
						var handleEntityElement = new HandleEntityBufferElement(hitEntity, hitInfo.RigidBodyIndex);
						buffer.Add(handleEntityElement);
					}
				}
				distanceHits.Dispose();
			}
		}
		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			GatherEntitiesJob gatherJob = new GatherEntitiesJob()
			{
				physicsWorld = buildPhysicsWorld.PhysicsWorld,
				handleEntityBuffer = GetBufferFromEntity<HandleEntityBufferElement>(false)
			};

			inputDeps = gatherJob.Schedule(this, inputDeps);
			return inputDeps;
		}
	}

	public struct HandleEntityBufferElement : IBufferElementData
	{
		public Entity entity;
		public int rigidBodyIndex;

		public HandleEntityBufferElement(Entity entity, int rigidBodyIndex)
		{
			this.entity = entity;
			this.rigidBodyIndex = rigidBodyIndex;
		}

		public static implicit operator Entity(HandleEntityBufferElement e) { return e.entity; }
	}
}