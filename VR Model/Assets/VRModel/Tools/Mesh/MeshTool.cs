using System;
using System.Collections.Generic;
using System.Linq;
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
	public abstract class MeshTool : Tool
	{
		#region Input
		public SteamVR_Action_Boolean previousHandleMode;
		public SteamVR_Action_Boolean nextHandleMode;
		public SteamVR_Action_Vector2 scaleZone;
		#endregion

		public new UnityEngine.Collider collider;

		protected Vector3 positionLastFrame; // The position of the tool last frame

		#region ECS
		public static EntityManager manager => World.Active.EntityManager;
		/// <summary> Depending on the HandleMode, this list contains all handles that are in the zone. It gets only updated while the tool is inactive, as the list should not change while the tool is active. </summary>
		public List<Entity> selectedEntities = new List<Entity>();
		#endregion

		protected void Awake()
		{
			CreateQueries();
			if (collider == null) collider = GetComponent<UnityEngine.Collider>();
		}
		protected override void OnEnable()
		{
			base.OnEnable();

			previousHandleMode.AddOnStateDownListener(OnChangeHandleMode, inputSource);
			nextHandleMode.AddOnStateDownListener(OnChangeHandleMode, inputSource);
			scaleZone.AddOnChangeListener(OnChangeZoneScale, inputSource);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			previousHandleMode.RemoveOnStateDownListener(OnChangeHandleMode, inputSource);
			nextHandleMode.RemoveOnStateDownListener(OnChangeHandleMode, inputSource);
			scaleZone.RemoveOnChangeListener(OnChangeZoneScale, inputSource);
		}




		#region Mode
		private void OnChangeHandleMode(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			if (fromAction == nextHandleMode) Handles.NextMode();
			else if (fromAction == previousHandleMode) Handles.NextMode(-1);
		}

		#endregion

		#region Zone/Collider
		private void OnChangeZoneScale(SteamVR_Action_Vector2 fromAction, SteamVR_Input_Sources fromSource, Vector2 axis, Vector2 delta)
		{
			UpdateScale(axis.y);
		}

		private void UpdateScale(float delta)
		{
			float scale = transform.localScale.x;
			scale += (delta * (scale * 0.1f)) * 0.5f;
			scale = Mathf.Clamp(scale, 0.01f, 10);
			transform.localScale = Vector3.one * scale;
		}

		#endregion


		#region Selected Entities
		protected void UpdateSelectionPositions()
		{
			float3 delta = (Unity.Mathematics.float3)(transform.position - positionLastFrame);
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

		#region Selection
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
		#endregion



		#region Utility
		#region Queries
		protected EntityQuery vertexQuery;
		protected EntityQuery vertexHandleQuery;
		protected EntityQuery edgeQuery;
		protected EntityQuery triangleQuery;

		protected void CreateQueries()
		{
			vertexQuery = World.Active.EntityManager.CreateEntityQuery(typeof(VertexHandleData));
			edgeQuery = World.Active.EntityManager.CreateEntityQuery(typeof(EdgeHandleData));
			triangleQuery = World.Active.EntityManager.CreateEntityQuery(typeof(TriangleHandleData));
		}
		#endregion

		#region Vertices
		/// <summary> Convertes a list of vertexIDs to a list of vertex structs </summary>
		protected List<MeshVertex> GetVerticesFromVertexIDs(List<int> vertexIDs)
		{
			List<MeshVertex> result = new List<MeshVertex>();

			NativeArray<Entity> entityArray = vertexQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexHandleData> vertexHandleDataArray = vertexQuery.ToComponentDataArray<VertexHandleData>(Allocator.TempJob);

			foreach (var ID in vertexIDs.Distinct())
			{
				for (int i = 0; i < entityArray.Length; i++)
				{
					Entity vertexHandleEntity = entityArray[i];
					VertexHandleData vertexHandleData = vertexHandleDataArray[i];

					if (vertexHandleData.vertexID == ID)
					{
						// Get the vertex addresses
						List<VertexAddress> vertexAddresses = new List<VertexAddress>();

						var indexBuffer = manager.GetBuffer<VertexAddressBufferElement>(vertexHandleEntity);
						foreach (var index in indexBuffer)
						{
							vertexAddresses.Add(index);
						}

						// Create the new struct
						MeshVertex newMeshVertex = new MeshVertex(
							vertexHandleEntity,
							vertexHandleData,
							vertexAddresses
						);

						result.Add(newMeshVertex);
						break; // break as we already found our ID and can proceed to the next VertexID
					}

				}
			}
			entityArray.Dispose();
			vertexHandleDataArray.Dispose();

			return result;
		}

		#endregion

		#region Edges
		protected List<MeshEdge> GetEdgesFromVertexIDs(List<int> vertexIDs)
		{
			List<MeshEdge> result = new List<MeshEdge>();

			NativeArray<Entity> entityArray = edgeQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<EdgeHandleData> edgeHandleArray = edgeQuery.ToComponentDataArray<EdgeHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				EdgeHandleData edgeHandle = edgeHandleArray[i];

				if (vertexIDs.Contains(edgeHandle.vertexIDA)
				&& vertexIDs.Contains(edgeHandle.vertexIDB))
				{
					result.Add(new MeshEdge(entity, edgeHandle));
				}
			}
			entityArray.Dispose();
			edgeHandleArray.Dispose();
			return result;
		}
		#endregion

		#region Triangles
		public enum TriangleEnclosingType
		{
			Full, // Only triangles that are fully enclosed the given edges
			Part // Triangles that share one of the given edges
		}
		/// <summary>
		/// Gets a list of triangles that are in correleation with a list of edges
		/// The parameter enclosing type allows for detailed filtering: FUll means the list of edges has to have all three edges of a triangle, while Part means the triangle only has to have one edge in the list of edges
		/// </summary>
		protected List<MeshTriangle> GetTrianglesFromEdges(List<MeshEdge> edges, TriangleEnclosingType enclosingType = TriangleEnclosingType.Full)
		{
			List<MeshTriangle> result = new List<MeshTriangle>();

			NativeArray<Entity> entityArray = triangleQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<TriangleHandleData> triangleHandleArray = triangleQuery.ToComponentDataArray<TriangleHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				TriangleHandleData triangleHandle = triangleHandleArray[i];

				// Bools to check if these sides were included
				bool AB = false;
				bool BC = false;
				bool CA = false;

				foreach (var edge in edges)
				{
					TriangleSide triangleSide = MeshTriangle.GetSide(triangleHandle, edge);
					// Check if we can break early when we only need one side
					if (triangleSide != TriangleSide.None && enclosingType == TriangleEnclosingType.Part)
					{
						AB = BC = CA = true;
					}
					else if (triangleSide == TriangleSide.AB || triangleSide == TriangleSide.BA)
					{
						AB = true;
					}
					else if (triangleSide == TriangleSide.BC || triangleSide == TriangleSide.CB)
					{
						BC = true;
					}
					else if (triangleSide == TriangleSide.CA || triangleSide == TriangleSide.AC)
					{
						CA = true;
					}

					if (AB && BC && CA)
					{
						result.Add(new MeshTriangle(entity, triangleHandle));
						break; // 
					}
				}
			}
			entityArray.Dispose();
			triangleHandleArray.Dispose();
			return result;
		}

		#endregion
		#endregion

	}
}