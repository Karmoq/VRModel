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
			public NativeArray<MeshVertexPosition> dirtyPositions;
			public bool forceUpdate;

			public void Execute(ref TriangleHandleData triangleData)
			{
				// For early exiting the loop
				bool updatedA = false;
				bool updatedB = false;
				bool updatedC = false;

				if (forceUpdate) triangleData.dirty = true; // Dirty it so that all triangles get updated
				if (triangleData.dirty)
				{
					for (int i = 0; i < dirtyPositions.Length; i++)
					{
						var vertexPosition = dirtyPositions[i];

						if (vertexPosition.address.meshID == triangleData.meshID)
						{
							if (triangleData.indexA == vertexPosition.address.vertexIndex)
							{
								triangleData.positionA = vertexPosition.globalPosition;
								updatedA = true;
							}
							else if (triangleData.indexB == vertexPosition.address.vertexIndex)
							{
								triangleData.positionB = vertexPosition.globalPosition;
								updatedB = true;
							}
							else if (triangleData.indexC == vertexPosition.address.vertexIndex)
							{
								triangleData.positionC = vertexPosition.globalPosition;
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
		}

		[BurstCompile]
		public struct UpdateTransformJob : IJobForEach<TriangleHandleData, Translation, Rotation>
		{
			public void Execute(ref TriangleHandleData triangleData, ref Translation translation, ref Rotation rotation)
			{
				if (triangleData.dirty)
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

		public struct UpdateColliderJob : IJobForEach<TriangleHandleData, PhysicsCollider, LocalToWorld>
		{
			public unsafe void Execute([ReadOnly] ref TriangleHandleData triangleData, ref PhysicsCollider colliderData, [ReadOnly] ref LocalToWorld localToWorld)
			{
				if (triangleData.dirty)
				{
					BlobAssetReference<Unity.Physics.Collider> collider;
					CollisionFilter filter = colliderData.Value.Value.Filter;

					Matrix4x4 ltWMatrix = ((Matrix4x4)localToWorld.Value).inverse;

					NativeArray<float3> points = new NativeArray<float3>(new float3[] {
						ltWMatrix.MultiplyPoint(triangleData.positionA),
						ltWMatrix.MultiplyPoint(triangleData.positionB),
						ltWMatrix.MultiplyPoint(triangleData.positionC)
					}, Allocator.Temp);

					NativeArray<int> indices = new NativeArray<int>(new int[] {
						0, 1, 2
					}, Allocator.Temp);

					collider = Unity.Physics.MeshCollider.Create(points, indices, filter);
					colliderData.Value = collider;

					points.Dispose();
					indices.Dispose();
				}
			}
		}

		public struct CleanJob : IJobForEach<TriangleHandleData>
		{
			public void Execute([WriteOnly] ref TriangleHandleData triangleData)
			{
				triangleData.dirty = false;
			}
		}


		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			if (Handles.mode != HandleMode.Triangles) return inputDeps;

			#region Update Positions
			MeshVertexPosition[] meshVertexPositions;
			if (refreshAll)
			{
				meshVertexPositions = MeshController.GetMeshVertexPositions().ToArray();
			}
			else
			{
				meshVertexPositions = World.Active.GetExistingSystem<VertexUpdateSystem>()?.GetDirtyVertices().ToArray();
			}

			NativeArray<MeshVertexPosition> meshVertexPositionArray = new NativeArray<MeshVertexPosition>(meshVertexPositions, Allocator.TempJob);
			UpdatePositionsJob positionsJob = new UpdatePositionsJob()
			{
				forceUpdate = refreshAll,
				dirtyPositions = meshVertexPositionArray
			};
			var positionsJobHandle = positionsJob.Schedule(this, inputDeps);
			#endregion

			#region Update Transform
			UpdateTransformJob transformJob = new UpdateTransformJob();

			var transformJobHandle = transformJob.Schedule(this, positionsJobHandle);
			#endregion


			#region Update Collider
			UpdateColliderJob colliderJob = new UpdateColliderJob();

			var colliderJobHandle = colliderJob.Schedule(this, transformJobHandle);
			#endregion

			#region Cleanup
			CleanJob cleanJob = new CleanJob();

			var cleanJobHandle = cleanJob.Schedule(this, colliderJobHandle);
			#endregion

			refreshAll = false;

			return JobHandle.CombineDependencies(transformJobHandle, colliderJobHandle, cleanJobHandle);
		}
	}
}