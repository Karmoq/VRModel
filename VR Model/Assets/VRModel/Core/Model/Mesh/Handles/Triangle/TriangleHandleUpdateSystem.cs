using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes.Handles
{
	[UpdateInGroup(typeof(HandleUpdateGroup))]
	[AlwaysUpdateSystem]
	public class TriangleHandleUpdateSystem : JobComponentSystem
	{
		private static bool refreshAll = false;

		public static void RefreshAll()
		{
			refreshAll = true;
		}

		[BurstCompile]
		public struct UpdatePositionsJob : IJobForEach<TriangleHandleData>
		{
			[ReadOnly]
			[DeallocateOnJobCompletion]
			public NativeArray<VertexIDPosition> dirtyPositions;
			public bool forceUpdate;

			public void Execute(ref TriangleHandleData triangleData)
			{
				// For early exiting the loop
				bool updatedA = false;
				bool updatedB = false;
				bool updatedC = false;

				if (forceUpdate) triangleData.positionsDirty = true; // Dirty it so that all triangles get updated
				if (triangleData.positionsDirty)
				{
					for (int i = 0; i < dirtyPositions.Length; i++)
					{
						var vertex = dirtyPositions[i];

						if (triangleData.vertexIDA == vertex.vertexID)
						{
							triangleData.positionA = vertex.globalPosition;
							updatedA = true;
						}
						else if (triangleData.vertexIDB == vertex.vertexID)
						{
							triangleData.positionB = vertex.globalPosition;
							updatedB = true;
						}
						else if (triangleData.vertexIDC == vertex.vertexID)
						{
							triangleData.positionC = vertex.globalPosition;
							updatedC = true;
						}

						// Check for early exit
						if (updatedA && updatedB && updatedC)
						{
							return;
						}
					}
				}
			}
		}

		[BurstCompile]
		public struct UpdateTransformJob : IJobForEach<TriangleHandleData, Translation, Rotation>
		{
			public void Execute(ref TriangleHandleData triangleData, ref Translation translation, ref Rotation rotation)
			{
				if (triangleData.positionsDirty)
				{
					#region Position
					float3 posA = triangleData.positionA;
					float3 posB = triangleData.positionB;
					float3 posC = triangleData.positionC;

					float3 center = (posA + posB + posC) / 3;
					translation.Value = center;
					triangleData.center = center;
					#endregion

					#region Rotation
					Vector3 lookDirection = Vector3.Cross(posB - posA, posC - posA);
					if (!lookDirection.Equals(Vector3.zero))
					{
						rotation.Value = Quaternion.LookRotation(lookDirection, Vector3.up);
					}
					#endregion
				}
			}
		}

		[BurstCompile]
		public struct UpdateColliderJob : IJobForEach<TriangleHandleData, PhysicsCollider, LocalToWorld>
		{
			public bool forceUpdate;
			public unsafe void Execute([ReadOnly] ref TriangleHandleData triangleData, ref PhysicsCollider colliderData, [ReadOnly] ref LocalToWorld localToWorld)
			{
				if (triangleData.positionsDirty || forceUpdate)
				{
					BlobAssetReference<Unity.Physics.Collider> collider;
					CollisionFilter filter = colliderData.Value.Value.Filter;
					Matrix4x4 ltWMatrix = ((Matrix4x4)localToWorld.Value).inverse;

					NativeArray<float3> points = new NativeArray<float3>(3, Allocator.Temp);

					points[0] = ltWMatrix.MultiplyPoint(triangleData.positionA);
					points[1] = ltWMatrix.MultiplyPoint(triangleData.positionB);
					points[2] = ltWMatrix.MultiplyPoint(triangleData.positionC);

					NativeArray<int> indices = new NativeArray<int>(3, Allocator.Temp);
					indices[0] = 0;
					indices[1] = 1;
					indices[2] = 2;

					collider = Unity.Physics.MeshCollider.Create(points, indices, filter);
					colliderData.Value = collider;

					points.Dispose();
					indices.Dispose();
				}
			}
		}

		[BurstCompile]
		public struct CleanJob : IJobForEach<TriangleHandleData>
		{
			public void Execute([WriteOnly] ref TriangleHandleData triangleData)
			{
				triangleData.positionsDirty = false;
			}
		}


		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			// if (Handles.mode != HandleMode.Triangles) return inputDeps;

			#region Update Positions
			VertexIDPosition[] meshVertexPositions;
			if (refreshAll)
			{
				meshVertexPositions = World.Active.GetExistingSystem<VertexUpdateSystem>()?.GetAllVertexPositions().ToArray();
			}
			else
			{
				meshVertexPositions = World.Active.GetExistingSystem<VertexUpdateSystem>()?.GetDirtyVertexPositions().ToArray();
			}

			NativeArray<VertexIDPosition> vertexIDPositionArray = new NativeArray<VertexIDPosition>(meshVertexPositions, Allocator.TempJob);
			UpdatePositionsJob positionsJob = new UpdatePositionsJob()
			{
				forceUpdate = refreshAll,
				dirtyPositions = vertexIDPositionArray
			};
			inputDeps = positionsJob.Schedule(this, inputDeps);
			#endregion

			#region Update Transform
			UpdateTransformJob transformJob = new UpdateTransformJob();

			inputDeps = transformJob.Schedule(this, inputDeps);
			#endregion


			if (Handles.mode == HandleMode.Triangles || refreshAll) // Only update collider when we really need it
			{
				#region Update Collider
				UpdateColliderJob colliderJob = new UpdateColliderJob()
				{
					forceUpdate = refreshAll
				};

				inputDeps = colliderJob.Schedule(this, inputDeps);
				#endregion
			}

			#region Cleanup
			CleanJob cleanJob = new CleanJob();

			inputDeps = cleanJob.Schedule(this, inputDeps);
			#endregion

			refreshAll = false;

			return inputDeps;
		}
	}
}