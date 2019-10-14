using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.HistorySystem;
using KAR.VRModel.Core.Meshes.Vertices;
using Unity.Collections;
#if ECS
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
#endif
using UnityEngine;


namespace KAR.VRModel.Tools
{
	public class MoveVertex : Tool
	{
#if ECS
		public List<Entity> vertexEntities = new List<Entity>(); // The vertices to be moved (when inactive, all vertices inside the collider, when active, the vertices that were inside the collider when starting the action)
#else
		public List<VertexController> controllers = new List<VertexController>();
#endif
		public MoveVertexAction currentAction;
		public new UnityEngine.Collider collider;

		public bool active = false;

		private Vector3 positionLastFrame;

		private void Awake()
		{
			collider = GetComponent<UnityEngine.Collider>();
		}
		private void Update()
		{
			if (active)
			{
#if ECS
				foreach (var entity in vertexEntities)
				{
					VertexData data = World.Active.EntityManager.GetComponentData<VertexData>(entity);
					data.position += (Unity.Mathematics.float3)(transform.position - positionLastFrame);
					World.Active.EntityManager.SetComponentData(entity, data);
				}
#else
				foreach (var controller in controllers)
				{
					controller.Move(transform.position - positionLastFrame);
				}
#endif
			}
			positionLastFrame = transform.position;

			UpdateScale();

			if (!active) vertexEntities = GetVerticesInCollider(); // Update all the entities in the collider
		}


		#region Action
		public override void OnBeginAction()
		{
			// find the mesh we are editing
			active = true;

			if (currentAction == null)
			{
				currentAction = Action.CreateInstance<MoveVertexAction>();
			}

#if ECS

			// Add them to the current action pre status
			foreach (var entity in vertexEntities)
			{
				VertexData vertexData = World.Active.EntityManager.GetComponentData<VertexData>(entity);
				Mesh mesh = MeshController.GetMeshController(vertexData.meshIndex).GetMesh();
				currentAction.prePositions.Add(new VertexPosition(mesh, vertexData.index, vertexData.position));
			}

#else
			foreach (var controller in controllers)
			{
				foreach (int index in controller.indices)
				{
					currentAction.prePositions.Add(new VertexPosition(controller.subModel.mesh, index, controller.GetLocalPosition()));
				}
			}
#endif
		}
		public override void OnCompleteAction()
		{
			active = false;


#if ECS
			foreach (var entity in vertexEntities)
			{
				// Add the positions to the current action
				VertexData vertexData = World.Active.EntityManager.GetComponentData<VertexData>(entity);
				Mesh mesh = MeshController.GetMeshController(vertexData.meshIndex).GetMesh();
				currentAction.postPositions.Add(new VertexPosition(mesh, vertexData.index, vertexData.position));
			}

			if (vertexEntities.Count > 0)
			{
				currentAction.name = "Moved " + vertexEntities.Count + " vertices";

			}
#else
			foreach (var controller in controllers)
			{
				foreach (int index in controller.indices)
				{
					currentAction.postPositions.Add(new VertexPosition(controller.subModel.mesh, index, controller.GetLocalPosition()));
				}
			}

			if (controllers.Count > 0)
			{
				currentAction.name = "Moved " + controllers.Count + " vertices";
				controllers[0]?.subModel?.model?.history?.mainStream?.AddAction(currentAction);
			}
			DestroyImmediate(currentAction);
			currentAction = null;
			controllers.Clear();
#endif
		}
		#endregion


		#region Input
		public float currentAxis = 0;
		public override void OnAxisChange(Vector2 position, Vector2 delta)
		{
			currentAxis = position.y;
		}

		private void UpdateScale()
		{
			if (Mathf.Abs(currentAxis) <= 0.2f) return; // Prevent stick idle position output
			float scale = transform.localScale.x;
			scale += (currentAxis * (scale * 0.1f));
			scale = Mathf.Clamp(scale, 0.01f, 10);
			transform.localScale = Vector3.one * scale;
		}

		public override void OnAxisPress(bool newState)
		{

		}

		#endregion

		#region Physics
		#region Trigger Enter/Exit
#if !ECS
		private void OnTriggerEnter(Collider other)
		{
			if (active) return; // We dont want to change the vertices in the group while the tool is active

			VertexController controller = other.GetComponent<VertexController>();
			if (controller == null) return;
			if (!controllers.Contains(controller))
			{
				controllers.Add(controller);
			}
		}

		private void OnTriggerExit(Collider other)
		{
			if (active) return; // We dont want to change the vertices in the group while the tool is active

			VertexController controller = other.GetComponent<VertexController>();
			if (controller == null) return;
			if (controllers.Contains(controller))
			{
				controllers.Remove(controller);
			}
		}
#endif
		#endregion


		#region Collider Cast (ECS)
#if ECS
		private BlobAssetReference<Unity.Physics.Collider> ecsCollider; // The collider of this tool
		private float maxRange = 1; // The maximum range for the distance measuring
		public unsafe List<Entity> GetVerticesInCollider()
		{
			List<Entity> result = new List<Entity>();

			var physicsWorldSystem = World.Active.GetExistingSystem<Unity.Physics.Systems.BuildPhysicsWorld>();
			var collisionWorld = physicsWorldSystem.PhysicsWorld.CollisionWorld;

			ecsCollider = CreateCollider();

			ColliderDistanceInput input = new ColliderDistanceInput()
			{
				Collider = (Unity.Physics.Collider*)ecsCollider.GetUnsafePtr(),
				MaxDistance = maxRange,
				Transform = new RigidTransform(transform.rotation, transform.position)
			};

			NativeList<DistanceHit> hitInfos = new NativeList<DistanceHit>(Allocator.Temp);
			physicsWorldSystem.PhysicsWorld.CalculateDistance(input, ref hitInfos);

			foreach (var hitInfo in hitInfos.ToArray())
			{
				if (hitInfo.Distance <= 0)
				{
					Entity entity = physicsWorldSystem.PhysicsWorld.Bodies[hitInfo.RigidBodyIndex].Entity;
					if (World.Active.EntityManager.HasComponent<VertexData>(entity))
					{
						result.Add(entity);
					}
				}
			}

			hitInfos.Dispose();
			return result;
		}

		private BlobAssetReference<Unity.Physics.Collider> CreateCollider()
		{
			BlobAssetReference<Unity.Physics.Collider> result;

			CollisionFilter filter = new CollisionFilter()
			{
				BelongsTo = ~0u,
				CollidesWith = ~0u,
				GroupIndex = 0
			};



			if (collider is UnityEngine.MeshCollider)
			{
				var meshCollider = collider as UnityEngine.MeshCollider;
				var vertices = meshCollider.sharedMesh.vertices;
				var triangles = meshCollider.sharedMesh.triangles;

				NativeArray<float3> vertexArray = new NativeArray<float3>(vertices.Length, Allocator.Temp);
				for (int i = 0; i < meshCollider.sharedMesh.vertices.Length; i++)
				{
					Vector3 vertex = (Vector3)meshCollider.sharedMesh.vertices[i];
					vertexArray[i] = vertex;
				}

				NativeArray<int> triangleArray = new NativeArray<int>(triangles, Allocator.Temp);

				result = Unity.Physics.MeshCollider.Create(vertexArray, triangleArray, filter);

				vertexArray.Dispose();
				triangleArray.Dispose();
			}
			else if (collider is UnityEngine.SphereCollider)
			{
				var sphereCollider = collider as UnityEngine.SphereCollider;

				SphereGeometry sphereGeometry = new SphereGeometry()
				{
					Center = sphereCollider.center,
					Radius = sphereCollider.radius * transform.localScale.y
				};
				result = Unity.Physics.SphereCollider.Create(sphereGeometry, filter);
			}
			else
			{
				Debug.LogError("Collider type not designated");
			}
			float3 extents = result.Value.CalculateAabb().Extents;
			float maxExtent = Mathf.Max(extents.x, extents.y, extents.z);
			float castingRange = maxExtent;
			return result;
		}

#endif
		#endregion
		#endregion

	}
}