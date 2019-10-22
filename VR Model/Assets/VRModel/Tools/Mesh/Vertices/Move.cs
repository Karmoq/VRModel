using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Edges;
using KAR.VRModel.Core.Meshes.Triangles;
using KAR.VRModel.Core.Meshes.Vertices;
using KAR.VRModel.HistorySystem;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;


namespace KAR.VRModel.Tools
{

	/// <summary> Moves handles in a zone, depending on the mode </summary>
	public class Move : Tool
	{
		public MoveAction currentAction;
		public new UnityEngine.Collider collider;
		public EntityManager manager => World.Active.EntityManager;
		public bool active = false;

		private VertexUpdateSystem vertexUpdateSystem => World.Active.GetExistingSystem<VertexUpdateSystem>();


		#region Mode
		public enum Mode
		{
			Vertices,
			Edges,
			Triangles
		}
		public Mode mode = Mode.Vertices;

		public void SetMode(Mode mode)
		{
			this.mode = mode;
		}
		#endregion

		public List<Entity> selectedEntities = new List<Entity>(); // Depending on the mode,  the selected vertices, edges or triangles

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
			positionLastFrame = transform.position;

			UpdateScale();
		}

		private void UpdatePosition()
		{
			float3 delta = (Unity.Mathematics.float3)(transform.position - positionLastFrame);
			List<MeshVertexPosition> positions = new List<MeshVertexPosition>();

			if (mode == Mode.Vertices)
			{
				foreach (var entity in selectedEntities)
				{
					VertexData data = manager.GetComponentData<VertexData>(entity);
					positions.Add(new MeshVertexPosition(data.address, data.globalPosition + delta));
				}
			}
			else if (mode == Mode.Edges)
			{
				foreach (var entity in selectedEntities)
				{
					EdgeData data = manager.GetComponentData<EdgeData>(entity);

					VertexAddress addressA = new VertexAddress(data.meshID, data.indexA);
					positions.Add(new MeshVertexPosition(addressA, data.positionA + delta));

					VertexAddress addressB = new VertexAddress(data.meshID, data.indexB);
					positions.Add(new MeshVertexPosition(addressB, data.positionB + delta));
				}
			}
			else if (mode == Mode.Triangles)
			{
				foreach (var entity in selectedEntities)
				{
					TriangleData data = manager.GetComponentData<TriangleData>(entity);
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

		#region Action
		public override void OnBeginAction()
		{
			// find the mesh we are editing
			active = true;

			if (currentAction == null)
			{
				currentAction = Action.CreateInstance<MoveAction>();
			}

			selectedEntities = GetVerticesInCollider();
			Debug.Log(selectedEntities.Count);


			#region Add Prepositions
			foreach (var entity in selectedEntities)
			{
				if (mode == Mode.Vertices)
				{
					VertexData vertexData = manager.GetComponentData<VertexData>(entity);
					Vector3 localPosition = MeshController.GetLocalPositionOfVertex(vertexData);
					currentAction.AddPrePosition(vertexData.address, localPosition);
				}
				else if (mode == Mode.Edges)
				{
					EdgeData edgeData = manager.GetComponentData<EdgeData>(entity);

					Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionA);
					Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionB);

					currentAction.AddPrePosition(new VertexAddress(edgeData.meshID, edgeData.indexA), localPositionA);
					currentAction.AddPrePosition(new VertexAddress(edgeData.meshID, edgeData.indexB), localPositionB);
				}
				else if (mode == Mode.Triangles)
				{
					TriangleData triangleData = manager.GetComponentData<TriangleData>(entity);

					Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionA);
					Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionB);
					Vector3 localPositionC = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionC);

					currentAction.AddPrePosition(new VertexAddress(triangleData.meshID, triangleData.indexA), localPositionA);
					currentAction.AddPrePosition(new VertexAddress(triangleData.meshID, triangleData.indexB), localPositionB);
					currentAction.AddPrePosition(new VertexAddress(triangleData.meshID, triangleData.indexC), localPositionC);
				}
				// TODO: Add the vertex to the postpositions of the action
			}
			#endregion
		}
		public override void OnCompleteAction()
		{
			active = false;

			#region Add Postpositions
			foreach (var entity in selectedEntities)
			{
				if (mode == Mode.Vertices)
				{
					VertexData vertexData = manager.GetComponentData<VertexData>(entity);
					Vector3 localPosition = MeshController.GetLocalPositionOfVertex(vertexData);
					currentAction.AddPostPosition(vertexData.address, localPosition);
				}
				else if (mode == Mode.Edges)
				{
					EdgeData edgeData = manager.GetComponentData<EdgeData>(entity);

					Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionA);
					Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionB);

					currentAction.AddPostPosition(new VertexAddress(edgeData.meshID, edgeData.indexA), localPositionA);
					currentAction.AddPostPosition(new VertexAddress(edgeData.meshID, edgeData.indexB), localPositionB);
				}
				else if (mode == Mode.Triangles)
				{
					TriangleData triangleData = manager.GetComponentData<TriangleData>(entity);

					Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionA);
					Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionB);
					Vector3 localPositionC = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionC);

					currentAction.AddPostPosition(new VertexAddress(triangleData.meshID, triangleData.indexA), localPositionA);
					currentAction.AddPostPosition(new VertexAddress(triangleData.meshID, triangleData.indexB), localPositionB);
					currentAction.AddPostPosition(new VertexAddress(triangleData.meshID, triangleData.indexC), localPositionC);
				}
				// TODO: Add the vertex to the postpositions of the action
			}
			#endregion

			if (selectedEntities.Count > 0)
			{
				currentAction.name = "Moved " + selectedEntities.Count + " handles";
			}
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
		#region Collider Cast (ECS)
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

					if (mode == Mode.Vertices && manager.HasComponent<VertexData>(entity))
					{
						result.Add(entity);
					}
					else if (mode == Mode.Edges && manager.HasComponent<EdgeData>(entity))
					{
						result.Add(entity);
					}
					else if (mode == Mode.Triangles && manager.HasComponent<TriangleData>(entity))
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
		#endregion
		#endregion

	}
}