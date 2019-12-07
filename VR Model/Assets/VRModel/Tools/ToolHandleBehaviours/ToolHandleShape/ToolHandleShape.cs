using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Tools.Meshes;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Extensions;
using Unity.Physics.Systems;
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
					_physicsEntityPrefab = GameObjectConversionUtility.ConvertGameObjectHierarchy(physicsPrefab, World.Active);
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
					_rigidbodyIndex = World.Active.GetExistingSystem<BuildPhysicsWorld>().PhysicsWorld.GetRigidBodyIndex(physicsEntity);
				}
				return _rigidbodyIndex;
			}
		}

		public MeshToolHandle meshToolHandle => toolHandle as MeshToolHandle;
		public EntityManager entityManager => World.Active.EntityManager;
		public HandleShape handleShape => meshToolHandle.tool.colliderSetting.GetSetting(inputSource).handleShape;
		public Mesh colliderMesh => meshToolHandle.tool.colliderSetting.GetSetting(inputSource).colliderMesh;
		public Color colliderColor => meshToolHandle.tool.color;

		private BlobAssetReference<Unity.Physics.Collider> ecsCollider; // The collider of this tool
		private float distQueryMaxRange = 1f; // The maxRange for distanceQueries


		#region Enums
		public enum HandleShape
		{
			Sphere,
			Cube,
			Quad,
			Custom,
		}

		[System.Flags]
		private enum CollisionMask
		{
			Vertices = 1, // 0000 0001
			Edges = 2, // 0000 0010
			Triangles = 4, // 0000 0100
			Quads = 8 // 0000 1000
		}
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
		}

		public unsafe List<Entity> GetEntitiesInCollider()
		{
			List<Entity> result = new List<Entity>();

			var physicsWorldSystem = World.Active.GetExistingSystem<Unity.Physics.Systems.BuildPhysicsWorld>();
			var collisionWorld = physicsWorldSystem.PhysicsWorld.CollisionWorld;


			ColliderDistanceInput input = new ColliderDistanceInput()
			{
				Collider = (Unity.Physics.Collider*)ecsCollider.GetUnsafePtr(),
				MaxDistance = distQueryMaxRange,
				Transform = new RigidTransform(transform.rotation, transform.position)
			};

			NativeList<DistanceHit> hitInfos = new NativeList<DistanceHit>(Allocator.Temp);

			physicsWorldSystem.PhysicsWorld.CalculateDistance(input, ref hitInfos);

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

			if (handleShape == HandleShape.Custom)
			{
				var vertices = colliderMesh.vertices;
				var triangles = colliderMesh.triangles;

				NativeArray<float3> vertexArray = new NativeArray<float3>(vertices.Length, Allocator.Temp);
				for (int i = 0; i < vertices.Length; i++)
				{
					Vector3 vertex = (Vector3)vertices[i];
					vertexArray[i] = vertex;
				}

				NativeArray<int> triangleArray = new NativeArray<int>(triangles, Allocator.Temp);

				result = Unity.Physics.MeshCollider.Create(vertexArray, triangleArray, filter);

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
				float3 vertex0 = new float3(-0.5f * transform.localScale.x, 0.5f * transform.localScale.y, 0);
				float3 vertex1 = new float3(0.5f * transform.localScale.x, 0.5f * transform.localScale.y, 0);
				float3 vertex2 = new float3(0.5f * transform.localScale.x, -0.5f * transform.localScale.y, 0);
				float3 vertex3 = new float3(-0.5f * transform.localScale.x, -0.5f * transform.localScale.y, 0);
				result = PolygonCollider.CreateQuad(vertex0, vertex1, vertex2, vertex3, filter);
				distQueryMaxRange = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y) * 0.7f;
			}
			else
			{
				Debug.LogError("Collider type not designated");
			}

			return result;
		}
	}
}