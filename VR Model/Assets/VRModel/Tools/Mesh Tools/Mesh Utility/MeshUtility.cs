using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Physics.Systems;
using UnityEngine;
using Unity.Collections;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Core.Meshes;
using Unity.Physics;
using Unity.Jobs;
using Unity.Burst;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshUtility
	{
		public static EntityManager manager => World.Active.EntityManager;


		#region Queries
		public static EntityQuery VertexQuery => World.Active.EntityManager.CreateEntityQuery(typeof(VertexHandleData));
		public static EntityQuery EdgeQuery => World.Active.EntityManager.CreateEntityQuery(typeof(EdgeHandleData));
		public static EntityQuery TriangleQuery => World.Active.EntityManager.CreateEntityQuery(typeof(TriangleHandleData));
		#endregion


		#region Edgecasting
		/// <summary> Casts a ray along the given edgehandle in the edgecastInput </summary>
		[BurstCompile]
		public struct EdgecastJob : IJobParallelFor
		{
			[ReadOnly] public CollisionWorld world;
			[ReadOnly] public NativeArray<EdgecastInput> inputs;
			public NativeArray<EdgecastHit> results;
			public CollisionFilter filter;

			public unsafe void Execute(int index)
			{
				EdgeHandleData edgeHandle = inputs[index].edgeHandleData;

				RaycastInput raycastInput = new RaycastInput();
				raycastInput.Start = edgeHandle.positionA;
				raycastInput.End = edgeHandle.positionB;
				raycastInput.Filter = filter;

				Unity.Physics.RaycastHit hit;
				bool isHit = world.CastRay(raycastInput, out hit);

				results[index] = new EdgecastHit(isHit, edgeHandle, hit);
			}
		}

		public static List<EdgecastHit> GetEdgeCastHits(List<MeshEdge> edges)
		{
			List<EdgecastHit> result = new List<EdgecastHit>();

			var physicsWorldSystem = World.Active.GetExistingSystem<BuildPhysicsWorld>();
			var collisionWorld = physicsWorldSystem.PhysicsWorld.CollisionWorld;

			CollisionFilter filter = new CollisionFilter
			{
				BelongsTo = ~0u,
				CollidesWith = 64u, // The collision layer for tools
				GroupIndex = 0
			};

			NativeArray<EdgecastInput> edgecastInputs = new NativeArray<EdgecastInput>(edges.Count, Allocator.TempJob);
			for (int i = 0; i < edges.Count; i++)
			{
				edgecastInputs[i] = new EdgecastInput(edges[i].edgeHandle);
			}

			NativeArray<EdgecastHit> edgecastHits = new NativeArray<EdgecastHit>(edgecastInputs.Length, Allocator.TempJob);
			EdgecastJob raycastJob = new EdgecastJob()
			{
				inputs = edgecastInputs,
				world = collisionWorld,
				results = edgecastHits,
				filter = filter
			};

			JobHandle handle = raycastJob.Schedule(edgecastInputs.Length, 5);
			handle.Complete();

			result.AddRange(edgecastHits);

			edgecastHits.Dispose();
			edgecastInputs.Dispose();

			return result;
		}

		#endregion
	}

	/// <summary> Input data for edge casting </summary>
	public struct EdgecastInput
	{
		public EdgeHandleData edgeHandleData;

		public EdgecastInput(EdgeHandleData edgeHandleData)
		{
			this.edgeHandleData = edgeHandleData;
		}
	}

	/// <summary> The result information from an edge cast </summary>
	public struct EdgecastHit
	{
		public bool isHit;
		public EdgeHandleData edgeHandle;
		public Unity.Physics.RaycastHit hitInfo;

		public EdgecastHit(bool isHit, EdgeHandleData edgeHandle, Unity.Physics.RaycastHit hitInfo)
		{
			this.isHit = isHit;
			this.edgeHandle = edgeHandle;
			this.hitInfo = hitInfo;
		}
	}
}