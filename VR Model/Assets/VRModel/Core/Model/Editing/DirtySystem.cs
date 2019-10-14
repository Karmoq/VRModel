using KAR.ECS.Colliders;
using KAR.VRModel.Core.Meshes.Edges;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes
{
	[UpdateBefore(typeof(DynamicColliderScaleSystem))]
	public class DirtySystem : JobComponentSystem
	{
		private NativeList<int> dirtyMeshes;

		// This is the array that contains the index pairs of mesh Indices and vertex Indices
		private NativeList<int> indexCache;

		protected override void OnCreate()
		{
			dirtyMeshes = new NativeList<int>(1, Allocator.Persistent);
			indexCache = new NativeList<int>(100, Allocator.Persistent);
		}

		protected override void OnDestroy()
		{
			dirtyMeshes.Dispose();
			indexCache.Dispose();
		}

		public struct DirtyEdgesJob : IJobForEach<EdgeData>
		{
			[ReadOnly]
			public NativeArray<int> dirtyMeshIndices; // The indices of dirty meshes. This is used for testing if the edge needs to loop through all the indices or not
			[ReadOnly]
			public NativeArray<int> indices; // Remember, these are meshIndex-vertexIndex pairs!
			public void Execute(ref EdgeData edgeData)
			{
				if (indices.Length % 2 != 0) Debug.LogError("Error: Indices of dirty system does not have an even amount of indices");

				if (dirtyMeshIndices.Contains(edgeData.meshIndex)) // Check if the mesh of this edge is dirty
				{
					for (int i = 0; i < indices.Length; i += 2)
					{
						if (indices[i] == edgeData.meshIndex)
						{
							if (indices[i + 1] == edgeData.indexA || indices[i + 1] == edgeData.indexB)
							{
								edgeData.dirty = true; // TODO: Check if we maybe use a component for this
								Debug.Log("Set Edge Dirty");
							}
						}
					}
				}
			}
		}

		// TODO: Add DirtyTriangles Job

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			var dirtyCache = MeshController.GetDirtyCache();

			if (dirtyCache != null)
			{

				NativeList<int> _dirtyMeshes = new NativeList<int>(dirtyMeshes.Length, Allocator.TempJob);
				NativeList<int> _indexCache = new NativeList<int>(indexCache.Length, Allocator.TempJob);

				foreach (var entry in dirtyCache)
				{
					_dirtyMeshes.Add(entry.Key);
					foreach (var vertexIndex in entry.Value)
					{
						_indexCache.Add(entry.Key);
						_indexCache.Add(vertexIndex);
					}
				}

				dirtyCache.Clear(); // HACK: This should not be cleared here!

				JobHandle edgeJob = new DirtyEdgesJob()
				{
					dirtyMeshIndices = _dirtyMeshes,
					indices = _indexCache
				}.Schedule(this, inputDeps);

				_dirtyMeshes.Dispose(edgeJob);
				_indexCache.Dispose(edgeJob);
				return edgeJob;
			}
			else
			{
				return inputDeps;
			}
		}
	}
}