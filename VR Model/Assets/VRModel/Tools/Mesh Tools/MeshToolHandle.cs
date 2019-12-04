using System;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools.Meshes
{
	[RequireComponent(typeof(ToolScale))]
	public abstract class MeshToolHandle : ToolHandle<MeshTool>
	{
		private MeshTool _meshTool;
		public MeshTool meshTool
		{
			get
			{
				if (_meshTool == null) _meshTool = tool as MeshTool;
				return _meshTool;
			}
		}


		protected EntityManager manager => World.Active?.EntityManager;
		protected List<Entity> selectedEntities = new List<Entity>();
		protected ColliderType colliderType => tool.colliderSetting.GetSetting(inputSource).colliderType;
		protected Mesh colliderMesh => tool.colliderSetting.GetSetting(inputSource).colliderMesh;
		protected MeshRenderer colliderRenderer;

		// This might be set in a toolHandleBehaviour later on
		public bool lockPosition = false;
		public bool lockRotation = false;
		public bool lockScale = false;

		protected override void OnEnable()
		{
			base.OnEnable();

			if (colliderRenderer == null) colliderRenderer = GetComponent<MeshRenderer>();

			if (colliderRenderer != null)
			{
				Color color = tool.color;
				color.a = 0.5f;
				colliderRenderer.material.color = color;
			}

			VRModelConfig.singleton.GetConfig<ToolConfig>().undoButton.AddOnStateDownListener(Undo, inputSource);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			VRModelConfig.singleton.GetConfig<ToolConfig>().undoButton.RemoveOnStateDownListener(Undo, inputSource);
		}

		private void Undo(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			HistorySystem.History.Undo();
		}

		#region Update Entities
		/// <summary>
		/// Indirectly moves entities by sending their positions to the vertexHandleSystem
		/// Called when active
		/// </summary>
		protected void MoveSelectedEntities()
		{
			List<VertexIDPosition> positions = new List<VertexIDPosition>();
			if (Handles.mode == HandleMode.Vertices)
			{
				foreach (var entity in selectedEntities)
				{
					VertexHandleData data = manager.GetComponentData<VertexHandleData>(entity);
					Vector3 point = TransformPoint(data.globalPosition);
					positions.Add(new VertexIDPosition { vertexID = data.vertexID, globalPosition = point });
					MeshUpdateSystem.SetMeshesDirty(data.meshID);
				}
			}
			else if (Handles.mode == HandleMode.Edges)
			{
				foreach (var entity in selectedEntities)
				{
					EdgeHandleData data = manager.GetComponentData<EdgeHandleData>(entity);
					Vector3 pointA = TransformPoint(data.positionA);
					Vector3 pointB = TransformPoint(data.positionB);
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDA, globalPosition = pointA });
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDB, globalPosition = pointB });
					MeshUpdateSystem.SetMeshesDirty(data.meshID);
				}
			}
			else if (Handles.mode == HandleMode.Triangles)
			{
				foreach (var entity in selectedEntities)
				{
					TriangleHandleData data = manager.GetComponentData<TriangleHandleData>(entity);
					Vector3 pointA = TransformPoint(data.positionA);
					Vector3 pointB = TransformPoint(data.positionB);
					Vector3 pointC = TransformPoint(data.positionC);
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDA, globalPosition = pointA });
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDB, globalPosition = pointB });
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDC, globalPosition = pointC });
					MeshUpdateSystem.SetMeshesDirty(data.meshID);
				}
			}

			World.Active.GetExistingSystem<VertexUpdateSystem>()?.SetVertexPositions(positions.ToArray());
		}

		private Vector3 TransformPoint(Vector3 point)
		{
			if (!lockPosition) point = MovePoint(point, transform.position - lastFramePosition);

			if (!lockRotation)
			{
				Quaternion deltaRotation = transform.rotation * (Quaternion.Inverse(lastFrameRotation));
				point = RotatePointAround(point, deltaRotation, transform.position);
			}
			if (!lockScale)
			{
				Vector3 deltaScale = Vector3.one;
				if (lastFrameScale.x > 0) deltaScale.x = transform.lossyScale.x / lastFrameScale.x;
				if (lastFrameScale.y > 0) deltaScale.y = transform.lossyScale.y / lastFrameScale.y;
				if (lastFrameScale.z > 0) deltaScale.z = transform.lossyScale.z / lastFrameScale.z;
				point = ScalePoint(point, deltaScale, transform.position);
			}
			return point;
		}

		private Vector3 MovePoint(Vector3 point, Vector3 delta)
		{
			return point + delta;
		}

		private Vector3 RotatePointAround(Vector3 point, Quaternion deltaRotation, Vector3 origin)
		{
			Vector3 deltaVector = point - origin; // Calculate a local Vector between the origin and the point

			deltaVector = deltaRotation * deltaVector;

			point = origin + deltaVector; // Replace the point with the newly rotated Vector
			return point;
		}

		private Vector3 ScalePoint(Vector3 point, Vector3 deltaScale, Vector3 origin)
		{
			Vector3 deltaVector = point - origin;
			deltaVector.x *= deltaScale.x;
			deltaVector.y *= deltaScale.y;
			deltaVector.z *= deltaScale.z;
			point = deltaVector + origin;
			return point;
		}

		// Called when inactive
		protected virtual void UpdateSelectStates()
		{
			var selected = new List<Entity>(selectedEntities);
			var entityQuery = manager.CreateEntityQuery(typeof(SelectableData));

			NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				if (selected.Contains(entity))
				{
					if (active)
					{
						manager.SetComponentData(entity, new SelectableData(SelectState.Selected));
					}
					else
					{
						manager.SetComponentData(entity, new SelectableData(SelectState.Hovered));
					}
					selected.Remove(entity); // Remove the entity to reduce iteration time
				}
				else
				{
					manager.SetComponentData(entity, new SelectableData(SelectState.None));
				}
			}
			entityArray.Dispose();
		}
		#endregion

		#region Collider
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

			if (colliderType == ColliderType.Mesh)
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
				maxRange = Mathf.Max(extents.x, extents.y, extents.z);
			}
			else if (colliderType == ColliderType.Sphere)
			{
				SphereGeometry sphereGeometry = new SphereGeometry()
				{
					Center = Vector3.zero,
					Radius = transform.lossyScale.x * 0.5f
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


		#region Utility

		public HashSet<int> GetMeshIDsFromEntities(List<Entity> entities)
		{
			HashSet<int> result = new HashSet<int>();
			foreach (var entity in entities)
			{
				if (manager.HasComponent<VertexHandleData>(entity))
				{
					var vertexHandle = manager.GetComponentData<VertexHandleData>(entity);
					result.Add(vertexHandle.meshID);
				}
				else if (manager.HasComponent<EdgeHandleData>(entity))
				{
					var edgeHandle = manager.GetComponentData<EdgeHandleData>(entity);
					result.Add(edgeHandle.meshID);
				}
				else if (manager.HasComponent<TriangleHandleData>(entity))
				{
					var triangleHandle = manager.GetComponentData<TriangleHandleData>(entity);
					result.Add(triangleHandle.meshID);
				}
			}
			return result;
		}
		#endregion
	}
}