using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshVertex
	{
		public Entity entity => vertexHandle.entity;
		public VertexHandleData vertexHandle;

		public int vertexID => vertexHandle.vertexID;
		public List<VertexAddress> vertexAddresses = new List<VertexAddress>();
		public bool dirty;
		private VertexHandleData newVertexHandle;

		public MeshVertex(VertexHandleData vertexData, List<VertexAddress> vertexAddresses, bool dirty = false)
		{
			this.vertexHandle = vertexData;
			this.vertexAddresses = vertexAddresses;
			this.dirty = dirty;
		}

		public MeshVertex(Vector3 globalPosition, int meshID, params int[] vertexIndices)
		{
			vertexHandle = VertexHandleManager.Create(globalPosition, meshID, vertexIndices);
			foreach (var index in vertexIndices)
			{
				vertexAddresses.Add(new VertexAddress(meshID, index));
			}
			dirty = true;
		}

		public bool ContainsIndex(int index)
		{
			foreach (var address in vertexAddresses)
			{
				if (address.vertexIndex == index)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary> Applies all changes that were done to the vertexData </summary>
		public bool ApplyChanges(EntityManager manager)
		{
			if (dirty)
			{
				dirty = false;
				vertexHandle.dirty = true;
				manager.SetComponentData(entity, vertexHandle);
				var buffer = manager.GetBuffer<VertexAddressBufferElement>(entity);
				buffer.Clear();
				foreach (var address in vertexAddresses)
				{
					buffer.Add(address);
				}
				return true;
			}
			return false;
		}

		public static implicit operator int(MeshVertex v) { return v.vertexHandle.vertexID; }

		public static List<MeshVertex> GetAll()
		{
			List<MeshVertex> result = new List<MeshVertex>();
			NativeArray<Entity> entityArray = MeshUtility.VertexQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexHandleData> vertexHandleDataArray = MeshUtility.VertexQuery.ToComponentDataArray<VertexHandleData>(Allocator.TempJob);
			EntityManager manager = World.Active.EntityManager;
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexHandleData vertexHandleData = vertexHandleDataArray[i];

				// Get the vertex addresses
				List<VertexAddress> vertexAddresses = new List<VertexAddress>();

				var indexBuffer = manager.GetBuffer<VertexAddressBufferElement>(entity);
				foreach (var index in indexBuffer)
				{
					vertexAddresses.Add(index);
				}

				// Create the new struct
				MeshVertex newMeshVertex = new MeshVertex(
					vertexHandleData,
					vertexAddresses
				);

				result.Add(newMeshVertex);
			}
			entityArray.Dispose();
			vertexHandleDataArray.Dispose();

			return result;
		}


	}

	public struct VertexPair
	{
		// This is a struct that helps synchronizing or transferring data structs with other vertices
		public MeshVertex vertexA;
		public MeshVertex vertexB;

		public VertexPair(MeshVertex vertexA, MeshVertex vertexB)
		{
			this.vertexA = vertexA;
			this.vertexB = vertexB;

			if (vertexA.vertexAddresses.Count != vertexB.vertexAddresses.Count)
			{
				Debug.LogWarning("Warning! The newly created vertexPair has an uneven amount of vertexIndices!");
			}
		}
	}
}
