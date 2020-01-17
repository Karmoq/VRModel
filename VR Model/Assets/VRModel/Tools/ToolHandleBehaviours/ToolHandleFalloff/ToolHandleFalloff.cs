using System.Collections;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Systems;
using UnityEngine;


namespace KAR.VRModel.Tools
{
	[RequireComponent(typeof(ToolHandleShape))]
	public class ToolHandleFalloff : ToolHandleBehaviour
	{
		public ToolHandleShape handleShape;
		public IFalloffSettingSource falloffSettingSource => toolHandle as IFalloffSettingSource;

		public AnimationCurve falloffCurve
		{
			get
			{
				if (falloffSettingSource != null)
				{
					return falloffSettingSource.GetFalloffSetting()?.GetSetting(toolHandle.inputSource)?.falloffCurve;
				}
				return null;
			}
		}

		public bool updateFallOffWhileMoving = false;

		private void Awake()
		{
			if (handleShape == null) handleShape = GetComponent<ToolHandleShape>();
		}

		public List<FallOffPosition> CalculateFalloffPositions(List<Entity> selectedEntities)
		{
			List<FallOffPosition> results = new List<FallOffPosition>();

			EntityManager manager = World.DefaultGameObjectInjectionWorld.EntityManager;

			Stopwatch watch = new Stopwatch();
			watch.Start();
			#region Gather Entity Positions
			if (Handles.mode == HandleMode.Vertices)
			{
				foreach (var entity in selectedEntities)
				{
					VertexHandleData data = manager.GetComponentData<VertexHandleData>(entity);

					results.Add(new FallOffPosition(data.vertexID, data.globalPosition));
				}
			}
			else if (Handles.mode == HandleMode.Edges)
			{
				foreach (var entity in selectedEntities)
				{
					EdgeHandleData data = manager.GetComponentData<EdgeHandleData>(entity);
					results.Add(new FallOffPosition(data.vertexIDA, data.positionA));

					results.Add(new FallOffPosition(data.vertexIDB, data.positionB));
				}
			}
			else if (Handles.mode == HandleMode.Triangles)
			{
				foreach (var entity in selectedEntities)
				{
					TriangleHandleData data = manager.GetComponentData<TriangleHandleData>(entity);
					results.Add(new FallOffPosition(data.vertexIDA, data.positionA));
					results.Add(new FallOffPosition(data.vertexIDB, data.positionB));
					results.Add(new FallOffPosition(data.vertexIDC, data.positionC));
				}
			}
			#endregion
			UnityEngine.Debug.Log($"Entity Gathering: {watch.ElapsedMilliseconds}");
			watch.Restart();
			// Calculate the X values by calculating the distance of the point and the length of the collider in the direction of that point

			#region Execute Job
			NativeArray<FallOffPosition> falloffPositions = new NativeArray<FallOffPosition>(results.ToArray(), Allocator.TempJob);
			CalculateFalloffJob job = new CalculateFalloffJob()
			{
				positions = falloffPositions,
				handlePosition = transform.position,
				filter = ToolHandleShape.Filter,
				physicsWorld = World.DefaultGameObjectInjectionWorld.GetExistingSystem<BuildPhysicsWorld>().PhysicsWorld,
				rigidbodyIndex = handleShape.rigidbodyIndex,
				maxRange = handleShape.GetMaxRange()
			};

			var jobHandle = job.Schedule(falloffPositions.Length, 64);
			jobHandle.Complete();
			#endregion
			UnityEngine.Debug.Log($"Calculation: {watch.ElapsedMilliseconds}");

			results = falloffPositions.ToList();
			falloffPositions.Dispose();

			#region Calculate Y Value
			for (int i = 0; i < results.Count; i++)
			{
				FallOffPosition pos = results[i];
				pos.falloffValueY = falloffCurve.Evaluate(pos.falloffValueX);
				results[i] = pos;
			}
			#endregion

			return results;
		}

		[BurstCompile]
		public struct CalculateFalloffJob : IJobParallelFor
		{
			public NativeArray<FallOffPosition> positions;
			[ReadOnly] public float3 handlePosition;
			[ReadOnly] public float maxRange;
			[ReadOnly] public PhysicsWorld physicsWorld;
			[ReadOnly] public CollisionFilter filter;
			[ReadOnly] public int rigidbodyIndex;
			public void Execute(int index)
			{
				FallOffPosition position = positions[index];
				float distance = Vector3.Distance(position.currentPosition, handlePosition);

				float3 start = Vector3.Normalize((position.currentPosition - handlePosition)) * maxRange * 2;

				RaycastInput input = new RaycastInput()
				{
					Start = start,
					End = handlePosition,
					Filter = filter
				};

				var collisionWorld = physicsWorld.CollisionWorld;

				Unity.Physics.RaycastHit hitInfo;
				collisionWorld.CastRay(input, out hitInfo);

				if (hitInfo.RigidBodyIndex != rigidbodyIndex)
				{
					position.falloffValueX = 0;
				}
				else
				{
					float hitDistance = Vector3.Distance(hitInfo.Position, handlePosition);
					if (hitDistance > 0)
					{
						position.falloffValueX = 1 - (distance / hitDistance);
					}
					else
					{
						position.falloffValueX = 1;
					}
				}
				positions[index] = position;
			}
		}

		public struct FallOffPosition
		{
			public VertexID vertexID;
			public float3 currentPosition;
			public float falloffValueX;
			public float falloffValueY;

			public FallOffPosition(VertexID vertexID, float3 currentPosition, float fallOffValue = -1)
			{
				this.vertexID = vertexID;
				this.currentPosition = currentPosition;
				this.falloffValueX = fallOffValue;
				this.falloffValueY = 1;
			}
		}

		public void OnTriggerEnter(UnityEngine.Collider other)
		{
			ToolHandleFalloffSelector selector = other.GetComponent<ToolHandleFalloffSelector>();
			if (selector != null)
			{
				falloffSettingSource.GetFalloffSetting().GetSetting(inputSource).falloffCurve = selector.falloffCurve;
			}
		}

		#region Debug
		public List<Vector3> debugVectors = new List<Vector3>();
		public List<Vector3> debugPoints = new List<Vector3>();
		public Vector3 debugVector;


		private void OnDrawGizmos()
		{
			Gizmos.color = Color.green;
			foreach (var vector in debugVectors)
			{
				Gizmos.DrawLine(debugVector, debugVector + vector);
			}
			Gizmos.color = Color.red;
			foreach (var point in debugPoints)
			{
				Gizmos.DrawSphere(point, 0.01f);
			}

			debugPoints.Clear();
			debugVectors.Clear();
			debugVector = transform.position;
		}
		#endregion
	}
}