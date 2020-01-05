using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using KAR.VRModel.Core;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Tools.Meshes;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Extensions;
using Unity.Physics.Systems;
using Unity.Rendering;
using Unity.Transforms;
using UnityEngine;

namespace KAR.VRModel.Tools
{
	public class ToolHandleShape : ToolHandleBehaviour
	{
		private static Entity _physicsEntityPrefab; // Cached entityPrefab for reuse in other toolHandleShapes
		/// <summary> Returns a physics entity automatically generated from the prefab </summary>
		public Entity physicsEntityPrefab
		{
			get
			{
				if (_physicsEntityPrefab == Entity.Null)
				{
					GameObject physicsPrefab = Resources.Load<GameObject>("ToolHandleShape");
					_physicsEntityPrefab = GameObjectConversionUtility.ConvertGameObjectHierarchy(physicsPrefab, GameObjectConversionSettings.FromWorld(entityManager.World, new BlobAssetStore()));
					if (!entityManager.HasComponent<NonUniformScale>(_physicsEntityPrefab))
					{
						entityManager.AddComponent<NonUniformScale>(_physicsEntityPrefab);
					}
				}
				return _physicsEntityPrefab;
			}
		}
		private Entity physicsEntity; // Cached entity of this toolHandle
		private UnityEngine.Material physicsEntityMaterial;

		private int _rigidbodyIndex = -1;
		public int rigidbodyIndex
		{
			get
			{
				if (_rigidbodyIndex == -1)
				{
					_rigidbodyIndex = World.DefaultGameObjectInjectionWorld.GetExistingSystem<BuildPhysicsWorld>().PhysicsWorld.GetRigidBodyIndex(physicsEntity);
				}
				return _rigidbodyIndex;
			}
		}

		public MeshToolHandle meshToolHandle => toolHandle as MeshToolHandle;
		public EntityManager entityManager => World.DefaultGameObjectInjectionWorld.EntityManager;
		public HandleShape handleShape => meshToolHandle.tool.colliderSetting.GetSetting(inputSource).handleShape;
		public Mesh colliderMesh => meshToolHandle.tool.colliderSetting.GetSetting(inputSource).colliderMesh;
		public Color colliderColor => meshToolHandle.tool.color;

		private BlobAssetReference<Unity.Physics.Collider> ecsCollider; // The collider of this tool
		private float distQueryMaxRange = 1f; // The maxRange for distanceQueries
		public float GetMaxRange() => distQueryMaxRange;

		#region Enums
		public enum HandleShape
		{
			Sphere, // Simple Sphere Collider
			Cube, // Simple Cube Collider
			Quad, // Simple Quad collider
			IcoSphere, // Same as the sphere, but uses a meshCollider

			Custom, // Uses colliderMesh for the collider
		}

		[System.Flags]
		private enum CollisionMask
		{
			Vertices = 1, // 0000 0001
			Edges = 2, // 0000 0010
			Triangles = 4, // 0000 0100
			Quads = 8 // 0000 1000
		}

		public static CollisionFilter Filter = new CollisionFilter
		{
			BelongsTo = ~0u,
			CollidesWith = 64u, // The collision layer for tools
			GroupIndex = 0
		};
		#endregion


		public void OnEnable()
		{
			if (physicsEntity == Entity.Null)
			{
				physicsEntity = entityManager.Instantiate(physicsEntityPrefab);
			}
		}

		public void OnDisable()
		{
			if (physicsEntity != Entity.Null)
			{
				entityManager.DestroyEntity(physicsEntity);
				physicsEntity = Entity.Null;
			}
		}

		public void Update()
		{
			entityManager.SetComponentData<Translation>(physicsEntity, new Translation()
			{
				Value = transform.position
			});

			entityManager.SetComponentData<Rotation>(physicsEntity, new Rotation()
			{
				Value = transform.rotation
			});

			entityManager.SetComponentData<NonUniformScale>(physicsEntity, new NonUniformScale()
			{
				Value = transform.lossyScale
			});

			ecsCollider = UpdateCollider();

			entityManager.SetComponentData<PhysicsCollider>(physicsEntity, new PhysicsCollider()
			{
				Value = ecsCollider
			});

			entityManager.SetComponentData(physicsEntity, new ToolHandleShapeData()
			{
				maxDistance = distQueryMaxRange,
			});

			RenderMesh renderMesh = entityManager.GetSharedComponentData<RenderMesh>(physicsEntity);
			renderMesh.mesh = GetMeshFromHandleShape(handleShape);
			entityManager.SetSharedComponentData<RenderMesh>(physicsEntity, renderMesh);
		}

		public static Mesh GetMeshFromHandleShape(HandleShape handleShape)
		{
			switch (handleShape)
			{
				case HandleShape.Cube:
					return Primitives.Cube;
				case HandleShape.Sphere:
					return Primitives.Sphere;
				case HandleShape.IcoSphere:
					return Primitives.IcoSphere;
				case HandleShape.Quad:
					return Primitives.Quad;
			}
			return null;
		}


		[BurstCompile]
		public unsafe struct GatherEntitiesJob : IJob
		{
			[ReadOnly] public PhysicsWorld physicsWorld;

			[ReadOnly] public NativeArray<BlobAssetReference<Unity.Physics.Collider>> collider;
			[ReadOnly] public float maxDistance;
			[ReadOnly] public RigidTransform transform;
			public NativeList<DistanceHit> distanceHits;
			public void Execute()
			{
				ColliderDistanceInput input = new ColliderDistanceInput()
				{
					Collider = (Unity.Physics.Collider*)collider[0].GetUnsafePtr(),
					MaxDistance = maxDistance,
					Transform = transform
				};

				physicsWorld.CalculateDistance(input, ref distanceHits);
			}
		}

		public unsafe List<Entity> GetEntitiesInCollider()
		{
			List<Entity> result = new List<Entity>();

			Stopwatch watch = new Stopwatch();
			watch.Start();

			var physicsWorldSystem = World.DefaultGameObjectInjectionWorld.GetExistingSystem<Unity.Physics.Systems.BuildPhysicsWorld>();
			var collisionWorld = physicsWorldSystem.PhysicsWorld.CollisionWorld;

			NativeList<DistanceHit> hitInfos = new NativeList<DistanceHit>(Allocator.TempJob);

			NativeArray<BlobAssetReference<Unity.Physics.Collider>> collider = new NativeArray<BlobAssetReference<Unity.Physics.Collider>>(1, Allocator.TempJob);
			collider[0] = ecsCollider;

			GatherEntitiesJob gatherJob = new GatherEntitiesJob()
			{
				transform = new RigidTransform(transform.rotation, transform.position),
				maxDistance = distQueryMaxRange,
				distanceHits = hitInfos,
				physicsWorld = physicsWorldSystem.PhysicsWorld,
				collider = collider,
			};

			var handle = gatherJob.Schedule();
			handle.Complete();
			collider.Dispose();

			long gather = watch.ElapsedTicks;
			watch.Restart();

			foreach (var hitInfo in hitInfos.ToArray())
			{
				if (hitInfo.Distance <= 0)
				{
					Entity entity = physicsWorldSystem.PhysicsWorld.Bodies[hitInfo.RigidBodyIndex].Entity;

					if (Handles.mode == HandleMode.Vertices && entityManager.HasComponent<VertexHandleData>(entity))
					{
						result.Add(entity);
					}
					else if (Handles.mode == HandleMode.Edges && entityManager.HasComponent<EdgeHandleData>(entity))
					{
						result.Add(entity);
					}
					else if (Handles.mode == HandleMode.Triangles && entityManager.HasComponent<TriangleHandleData>(entity))
					{
						result.Add(entity);
					}
				}
			}

			UnityEngine.Debug.Log($"Gathering: {gather} ticks \n Analysing : {watch.ElapsedTicks}");

			hitInfos.Dispose();
			return result;
		}

		private CollisionMask GetCollisionMask()
		{
			CollisionMask collisionMask = CollisionMask.Vertices;
			switch (Handles.mode)
			{
				case HandleMode.Vertices:
					collisionMask = CollisionMask.Vertices;
					break;
				case HandleMode.Edges:
					collisionMask = CollisionMask.Edges;
					break;
				case HandleMode.Triangles:
					collisionMask = CollisionMask.Triangles;
					break;
				default:
					collisionMask = CollisionMask.Vertices;
					break;
			}
			return collisionMask;
		}

		public BlobAssetReference<Unity.Physics.Collider> UpdateCollider()
		{
			BlobAssetReference<Unity.Physics.Collider> result;

			CollisionFilter filter = new CollisionFilter()
			{
				BelongsTo = 64u,
				CollidesWith = (uint)GetCollisionMask(),
				GroupIndex = 0
			};

			if (handleShape == HandleShape.Custom || handleShape == HandleShape.IcoSphere)
			{
				Vector3[] vertices;
				int[] triangles;
				if (handleShape == HandleShape.IcoSphere)
				{
					vertices = Primitives.IcoSphere.vertices;
					triangles = Primitives.IcoSphere.triangles;
				}
				else
				{
					vertices = colliderMesh.vertices;
					triangles = colliderMesh.triangles;
				}



				NativeArray<float3> vertexArray = new NativeArray<float3>(vertices.Length, Allocator.TempJob);
				for (int i = 0; i < vertices.Length; i++)
				{
					Vector3 vertex = (Vector3)vertices[i];
					vertex.x *= transform.lossyScale.x;
					vertex.y *= transform.lossyScale.y;
					vertex.z *= transform.lossyScale.z;
					vertexArray[i] = vertex;
				}

				NativeArray<int> triangleArray = new NativeArray<int>(triangles, Allocator.Temp);

				ConvexHullGenerationParameters convexGen = new ConvexHullGenerationParameters()
				{
					BevelRadius = 0.1f,
					MinimumAngle = 0,
					SimplificationTolerance = 0
				};

				NativeArray<BlobAssetReference<Unity.Physics.Collider>> colliders = new NativeArray<BlobAssetReference<Unity.Physics.Collider>>(1, Allocator.TempJob);
				var convexJob = new CreateConvexColliderJob()
				{
					collider = colliders,
					vertexArray = vertexArray,
					convexGenParams = convexGen,
					filter = filter,
				};
				var convexJobHandle = convexJob.Schedule();
				convexJobHandle.Complete();
				result = convexJob.collider[0];

				// result = Unity.Physics.MeshCollider.Create(vertexArray, triangleArray, filter);

				colliders.Dispose();
				vertexArray.Dispose();
				triangleArray.Dispose();

				float3 extents = result.Value.CalculateAabb().Extents;
				distQueryMaxRange = Mathf.Max(extents.x, extents.y, extents.z);
			}
			else if (handleShape == HandleShape.Sphere)
			{
				SphereGeometry sphereGeometry = new SphereGeometry()
				{
					Center = Vector3.zero,
					Radius = transform.lossyScale.x * 0.5f
				};
				result = Unity.Physics.SphereCollider.Create(sphereGeometry, filter);
				distQueryMaxRange = sphereGeometry.Radius * 1.05f;
			}
			else if (handleShape == HandleShape.Quad)
			{
				float3 vertex0 = new float3(-0.5f * transform.lossyScale.x, 0.5f * transform.lossyScale.y, 0);
				float3 vertex1 = new float3(0.5f * transform.lossyScale.x, 0.5f * transform.lossyScale.y, 0);
				float3 vertex2 = new float3(0.5f * transform.lossyScale.x, -0.5f * transform.lossyScale.y, 0);
				float3 vertex3 = new float3(-0.5f * transform.lossyScale.x, -0.5f * transform.lossyScale.y, 0);
				result = PolygonCollider.CreateQuad(vertex0, vertex1, vertex2, vertex3, filter);
				distQueryMaxRange = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y) * 0.7f;
			}
			else if (handleShape == HandleShape.Cube)
			{
				BoxGeometry geometry = new BoxGeometry()
				{
					Center = Vector3.zero,
					Orientation = Quaternion.identity,
					Size = transform.lossyScale,
					BevelRadius = 0
				};
				result = Unity.Physics.BoxCollider.Create(geometry, filter);
				distQueryMaxRange = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z) * 1.5f;
			}
			else
			{
				UnityEngine.Debug.LogError("Collider type not designated");
			}
			return result;
		}

		[BurstCompile]
		public struct CreateConvexColliderJob : IJob
		{
			public NativeArray<BlobAssetReference<Unity.Physics.Collider>> collider;
			public NativeArray<float3> vertexArray;
			public ConvexHullGenerationParameters convexGenParams;
			public CollisionFilter filter;
			public void Execute()
			{
				collider[0] = Unity.Physics.ConvexCollider.Create(vertexArray, convexGenParams, filter);
			}
		}

		public void OnTriggerEnter(UnityEngine.Collider other)
		{
			ToolHandleShapeSelector selector = other.GetComponent<ToolHandleShapeSelector>();
			if (selector != null)
			{
				meshToolHandle.tool.colliderSetting.GetSetting(inputSource).handleShape = selector.shape;
			}
		}

		public void SetName(string name)
		{
			World.DefaultGameObjectInjectionWorld.EntityManager.SetName(physicsEntity, name);
		}
	}
}