using System.Collections;
using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Physics;
using Unity.Physics.Systems;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshCutTool : MeshTool
	{
		public GameObject physicsEntityPrefabObject;

		public static List<Vector3> GetCutPoints()
		{
			List<Vector3> result = new List<Vector3>();

			List<MeshEdge> allEdges = MeshUtility.GetAllEdgeHandles();

			List<Unity.Physics.RaycastHit> edgeHits = GetEdgeCastHits(allEdges);

			foreach (var hit in edgeHits)
			{
				// Debug.Log($"Hit position {hit.Position}");
			}

			return result;
		}


		public static void Cut()
		{



		}





		#region Raycasting
		[BurstCompile]
		public struct RaycastJob : IJobParallelFor
		{
			[ReadOnly] public CollisionWorld world;
			[ReadOnly] public NativeArray<RaycastInput> inputs;
			public NativeArray<Unity.Physics.RaycastHit> results;

			public unsafe void Execute(int index)
			{
				Unity.Physics.RaycastHit hit;
				world.CastRay(inputs[index], out hit);
				results[index] = hit;
			}
		}


		public static List<Unity.Physics.RaycastHit> GetEdgeCastHits(List<MeshEdge> edges)
		{
			List<Unity.Physics.RaycastHit> result = new List<Unity.Physics.RaycastHit>();

			var physicsWorldSystem = World.Active.GetExistingSystem<BuildPhysicsWorld>();
			var collisionWorld = physicsWorldSystem.PhysicsWorld.CollisionWorld;

			CollisionFilter filter = new CollisionFilter
			{
				BelongsTo = ~0u,
				CollidesWith = 64u, // The collision layer for tools
				GroupIndex = 0
			};


			NativeArray<RaycastInput> raycasts = new NativeArray<RaycastInput>(edges.Count, Allocator.TempJob);
			for (int i = 0; i < edges.Count; i++)
			{
				MeshEdge edge = edges[i];
				RaycastInput raycastInput = new RaycastInput();
				raycastInput.Start = edge.edgeHandle.positionA;
				raycastInput.End = edge.edgeHandle.positionB;
				raycastInput.Filter = filter;

				raycasts[i] = raycastInput;
			}

			NativeArray<Unity.Physics.RaycastHit> raycastHits = new NativeArray<Unity.Physics.RaycastHit>(raycasts.Length, Allocator.TempJob);
			RaycastJob raycastJob = new RaycastJob()
			{
				inputs = raycasts,
				world = collisionWorld,
				results = raycastHits
			};

			JobHandle handle = raycastJob.Schedule(raycasts.Length, 5);
			handle.Complete();

			result.AddRange(raycastHits);

			raycastHits.Dispose();
			raycasts.Dispose();

			return result;
		}
		#endregion
	}
}