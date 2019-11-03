using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.HistorySystem;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;

namespace KAR.VRModel.Tools
{

	/// <summary> Moves handles in a zone, depending on the mode </summary>
	public class MoveTool : MeshTool
	{
		public MoveAction currentAction;
		public new UnityEngine.Collider collider;
		public EntityManager manager => World.Active.EntityManager;

		private VertexUpdateSystem vertexUpdateSystem => World.Active.GetExistingSystem<VertexUpdateSystem>();

		/// <summary> Depending on the HandleMode, this list contains all handles that are in the zone. It gets only updated while the tool is inactive, as the list should not change while the tool is active. </summary>
		public List<Entity> selectedEntities = new List<Entity>();

		private Vector3 positionLastFrame; // The position of the tool last frame

		private void Awake()
		{
			collider = GetComponent<UnityEngine.Collider>();
		}

		private void Update()
		{
			if (active)
			{
				UpdatePosition();
			}
			else
			{
				UpdateHovered();
			}
			positionLastFrame = transform.position;
		}

		private void UpdatePosition()
		{
			float3 delta = (Unity.Mathematics.float3)(transform.position - positionLastFrame);
			List<MeshVertexPosition> positions = new List<MeshVertexPosition>();

			if (Handles.mode == HandleMode.Vertices)
			{
				foreach (var entity in selectedEntities)
				{
					VertexHandleData data = manager.GetComponentData<VertexHandleData>(entity);
					positions.Add(new MeshVertexPosition(data.address, data.globalPosition + delta));
				}
			}
			else if (Handles.mode == HandleMode.Edges)
			{
				foreach (var entity in selectedEntities)
				{
					EdgeHandleData data = manager.GetComponentData<EdgeHandleData>(entity);

					VertexAddress addressA = new VertexAddress(data.meshID, data.indexA);
					positions.Add(new MeshVertexPosition(addressA, data.positionA + delta));

					VertexAddress addressB = new VertexAddress(data.meshID, data.indexB);
					positions.Add(new MeshVertexPosition(addressB, data.positionB + delta));
				}
			}
			else if (Handles.mode == HandleMode.Triangles)
			{
				foreach (var entity in selectedEntities)
				{
					TriangleHandleData data = manager.GetComponentData<TriangleHandleData>(entity);
					VertexAddress addressA = new VertexAddress(data.meshID, data.indexA);
					positions.Add(new MeshVertexPosition(addressA, data.positionA + delta));

					VertexAddress addressB = new VertexAddress(data.meshID, data.indexB);
					positions.Add(new MeshVertexPosition(addressB, data.positionB + delta));

					VertexAddress addressC = new VertexAddress(data.meshID, data.indexC);
					positions.Add(new MeshVertexPosition(addressC, data.positionC + delta));
				}
			}

			vertexUpdateSystem?.SetVertexPositions(positions.ToArray());
		}

		private void UpdateHovered()
		{
			// This is using two lists that are compared to each other to prevent a huge amount of data accessing on the entities (only changing entities get updated)
			// TODO: Check if this is actually more performant

			var lastFrameEntities = new List<Entity>(selectedEntities); // all entities that were in the collider last frame
			selectedEntities = GetEntitiesInCollider(); // Update the entities that are hovered this frame

			// Step 1: Find the common entities
			foreach (var entity in selectedEntities)
			{
				if (lastFrameEntities.Contains(entity))
				{
					lastFrameEntities.Remove(entity); // Remove the entity from the lastFrameEntities so they are not iterated in the next step and the data does not need to be accessed
				}
				else
				{
					// If the entity was not selected last frame, we need to update the state to hovered (since it is probably None or Selected)
					manager.SetComponentData(entity, new SelectableData()
					{
						state = SelectState.Hovered
					});
				}
			}

			// Step 2: Clean up and reset the state on the uncommon entities between the lists
			foreach (var entity in lastFrameEntities)
			{
				// Reset the entity to be not hovered anymore
				manager.SetComponentData(entity, new SelectableData()
				{
					state = SelectState.None
				});
			}

		}
		#region Action
		protected override void OnBeginAction()
		{
			// find the mesh we are editing
			active = true;

			if (currentAction == null)
			{
				currentAction = Action.CreateInstance<MoveAction>();
			}

			foreach (var entity in selectedEntities)
			{
				manager.SetComponentData(entity, new SelectableData()
				{
					state = SelectState.Selected
				});
			}


			#region Add Prepositions
			foreach (var entity in selectedEntities)
			{
				if (Handles.mode == HandleMode.Vertices)
				{
					VertexHandleData vertexData = manager.GetComponentData<VertexHandleData>(entity);
					Vector3 localPosition = MeshController.GetLocalPositionOfVertex(vertexData);
					currentAction.AddPrePosition(vertexData.address, localPosition);

					if (!manager.HasComponent<SelectableData>(entity))
					{
						manager.AddComponentData(entity, new SelectableData());
					}
				}
				else if (Handles.mode == HandleMode.Edges)
				{
					EdgeHandleData edgeData = manager.GetComponentData<EdgeHandleData>(entity);

					Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionA);
					Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionB);

					currentAction.AddPrePosition(new VertexAddress(edgeData.meshID, edgeData.indexA), localPositionA);
					currentAction.AddPrePosition(new VertexAddress(edgeData.meshID, edgeData.indexB), localPositionB);


					if (!manager.HasComponent<SelectableData>(entity))
					{
						manager.AddComponentData(entity, new SelectableData());
					}
				}
				else if (Handles.mode == HandleMode.Triangles)
				{
					TriangleHandleData triangleData = manager.GetComponentData<TriangleHandleData>(entity);

					Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionA);
					Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionB);
					Vector3 localPositionC = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionC);

					currentAction.AddPrePosition(new VertexAddress(triangleData.meshID, triangleData.indexA), localPositionA);
					currentAction.AddPrePosition(new VertexAddress(triangleData.meshID, triangleData.indexB), localPositionB);
					currentAction.AddPrePosition(new VertexAddress(triangleData.meshID, triangleData.indexC), localPositionC);


					if (!manager.HasComponent<SelectableData>(entity))
					{
						manager.AddComponentData(entity, new SelectableData());
					}
				}
			}
			#endregion
		}
		protected override void OnCompleteAction()
		{
			active = false;

			#region Add Postpositions
			foreach (var entity in selectedEntities)
			{
				if (Handles.mode == HandleMode.Vertices)
				{
					VertexHandleData vertexData = manager.GetComponentData<VertexHandleData>(entity);
					Vector3 localPosition = MeshController.GetLocalPositionOfVertex(vertexData);
					currentAction.AddPostPosition(vertexData.address, localPosition);
				}
				else if (Handles.mode == HandleMode.Edges)
				{
					EdgeHandleData edgeData = manager.GetComponentData<EdgeHandleData>(entity);

					Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionA);
					Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionB);

					currentAction.AddPostPosition(new VertexAddress(edgeData.meshID, edgeData.indexA), localPositionA);
					currentAction.AddPostPosition(new VertexAddress(edgeData.meshID, edgeData.indexB), localPositionB);
				}
				else if (Handles.mode == HandleMode.Triangles)
				{
					TriangleHandleData triangleData = manager.GetComponentData<TriangleHandleData>(entity);

					Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionA);
					Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionB);
					Vector3 localPositionC = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionC);

					currentAction.AddPostPosition(new VertexAddress(triangleData.meshID, triangleData.indexA), localPositionA);
					currentAction.AddPostPosition(new VertexAddress(triangleData.meshID, triangleData.indexB), localPositionB);
					currentAction.AddPostPosition(new VertexAddress(triangleData.meshID, triangleData.indexC), localPositionC);
				}

				// Cleanup selected Entitities
				manager.SetComponentData(entity, new SelectableData()
				{
					state = SelectState.None
				});
			}
			#endregion

			if (selectedEntities.Count > 0)
			{
				currentAction.name = "Moved " + selectedEntities.Count + " handles";
			}

			selectedEntities.Clear(); // Clear selectedEntities so that they get refreshed next frame
		}
		#endregion

		#region Physics
		#region Collider Cast (ECS)
		private BlobAssetReference<Unity.Physics.Collider> ecsCollider; // The collider of this tool
		public float maxRange = 1; // The maximum range for the distance measuring
		public unsafe List<Entity> GetEntitiesInCollider()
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

					if (Handles.mode == HandleMode.Vertices && manager.HasComponent<VertexHandleData>(entity))
					{
						result.Add(entity);
					}
					else if (Handles.mode == HandleMode.Edges && manager.HasComponent<EdgeHandleData>(entity))
					{
						result.Add(entity);
					}
					else if (Handles.mode == HandleMode.Triangles && manager.HasComponent<TriangleHandleData>(entity))
					{
						result.Add(entity);
					}
				}
			}

			Debug.Log(hitInfos.Length);

			hitInfos.Dispose();
			return result;
		}

		[System.Flags]
		private enum CollisionMask
		{
			Vertices = 1, // 0000 0001
			Edges = 2, // 0000 0010
			Triangles = 4, // 0000 0100
			Quads = 8 // 0000 1000
		}

		private BlobAssetReference<Unity.Physics.Collider> CreateCollider()
		{
			BlobAssetReference<Unity.Physics.Collider> result;

			CollisionMask collisionMask;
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

			CollisionFilter filter = new CollisionFilter()
			{
				BelongsTo = 64u,
				CollidesWith = (uint)collisionMask,
				GroupIndex = 0
			};
			Debug.Log((uint)collisionMask);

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

				float3 extents = result.Value.CalculateAabb().Extents;
				maxRange = Mathf.Max(extents.x, extents.y, extents.z);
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
				maxRange = sphereGeometry.Radius * 1.05f;
			}
			else
			{
				Debug.LogError("Collider type not designated");
			}

			return result;
		}
		#endregion

		#endregion
	}
}