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
	public abstract class MeshToolHandle<T> : ToolHandle<MeshTool> where T : MeshTool
	{
		protected EntityManager manager => World.Active.EntityManager;
		protected List<Entity> selectedEntities = new List<Entity>();
		protected ColliderType colliderType => tool.colliderSetting.GetSetting(inputSource).colliderType;
		protected Mesh colliderMesh => tool.colliderSetting.GetSetting(inputSource).colliderMesh;
		protected Vector3 scale => tool.colliderSetting.GetSetting(inputSource).scale;

		protected MeshRenderer colliderRenderer;

		protected override void OnEnable()
		{
			base.OnEnable();

			tool.previousHandleMode.AddOnStateDownListener(OnPreviousHandleMode, inputSource);
			tool.nextHandleMode.AddOnStateDownListener(OnNextHandleMode, inputSource);
			tool.scaleZone.AddOnChangeListener(OnColliderScaleChange, inputSource);

			if (colliderRenderer == null) colliderRenderer = GetComponent<MeshRenderer>();

			if (colliderRenderer != null)
			{
				Color color = tool.color;
				color.a = 0.5f;
				colliderRenderer.material.color = color;
			}
		}



		protected override void OnDisable()
		{
			base.OnDisable();

			tool.previousHandleMode.RemoveOnStateDownListener(OnPreviousHandleMode, inputSource);
			tool.nextHandleMode.RemoveOnStateDownListener(OnNextHandleMode, inputSource);
			tool.scaleZone.RemoveOnChangeListener(OnColliderScaleChange, inputSource);
		}

		protected override void Update()
		{
			base.Update();

			if (!active)
			{
				UpdateHovered();
			}
			else
			{
				MoveSelectedEntities(globalMatrix.GetPosition() - lastFrameMatrix.GetPosition());
			}
		}

		protected override void UpdateSettings()
		{
			transform.localScale = scale;
		}

		#region Input

		#region HandleMode
		private void OnNextHandleMode(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			CycleHandleMode(1);
		}

		private void OnPreviousHandleMode(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			CycleHandleMode(-1);
		}

		private static void CycleHandleMode(int delta)
		{
			int currentHandleMode = (int)Handles.mode;
			currentHandleMode += delta;

			int maxHandleModeIndex = Enum.GetValues(typeof(HandleMode)).Length - 1;
			if (currentHandleMode < 0) currentHandleMode = maxHandleModeIndex;
			else if (currentHandleMode > maxHandleModeIndex) currentHandleMode = 0;
			Handles.SetMode((HandleMode)currentHandleMode);
		}
		#endregion

		#region ColliderScale
		private void OnColliderScaleChange(SteamVR_Action_Vector2 fromAction, SteamVR_Input_Sources fromSource, Vector2 axis, Vector2 delta)
		{
			float scale = tool.colliderSetting.GetSetting(inputSource).scale.x;
			scale += (axis.y * (scale * 0.1f)) * 0.5f;
			scale = Mathf.Clamp(scale, 0.01f, 1f);

			tool.colliderSetting.GetSetting(inputSource).scale = Vector3.one * scale;
		}
		#endregion
		#endregion


		#region Update Entities
		/// <summary>
		/// Indirectly moves entities by sending their positions to the vertexHandleSystem
		/// Called when active
		/// </summary>
		protected void MoveSelectedEntities(float3 delta)
		{
			List<VertexIDPosition> positions = new List<VertexIDPosition>();
			if (Handles.mode == HandleMode.Vertices)
			{
				foreach (var entity in selectedEntities)
				{
					VertexHandleData data = manager.GetComponentData<VertexHandleData>(entity);
					positions.Add(new VertexIDPosition { vertexID = data.vertexID, globalPosition = data.globalPosition + delta });
				}
			}
			else if (Handles.mode == HandleMode.Edges)
			{
				foreach (var entity in selectedEntities)
				{
					EdgeHandleData data = manager.GetComponentData<EdgeHandleData>(entity);

					positions.Add(new VertexIDPosition { vertexID = data.vertexIDA, globalPosition = data.positionA + delta });
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDB, globalPosition = data.positionB + delta });
				}
			}
			else if (Handles.mode == HandleMode.Triangles)
			{
				foreach (var entity in selectedEntities)
				{
					TriangleHandleData data = manager.GetComponentData<TriangleHandleData>(entity);
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDA, globalPosition = data.positionA + delta });
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDB, globalPosition = data.positionB + delta });
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDC, globalPosition = data.positionC + delta });
				}
			}

			World.Active.GetExistingSystem<VertexUpdateSystem>()?.SetVertexPositions(positions.ToArray());

			MeshUpdateSystem.SetVerticesDirty();
		}

		// Called when inactive
		protected virtual void UpdateHovered()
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
					Radius = scale.x * 0.5f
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
	}
}