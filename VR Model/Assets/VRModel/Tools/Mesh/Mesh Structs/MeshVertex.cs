using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshVertex
	{
		public Entity entity;
		public VertexHandleData vertexHandleData;

		public int vertexID => vertexHandleData.vertexID;
		public List<VertexAddress> vertexAddresses = new List<VertexAddress>();
		public bool dirty;

		public MeshVertex(Entity entity, VertexHandleData vertexData, List<VertexAddress> vertexAddresses, bool dirty = false)
		{
			this.entity = entity;
			this.vertexHandleData = vertexData;
			this.vertexAddresses = vertexAddresses;
			this.dirty = dirty;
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
				vertexHandleData.dirty = true;
				manager.SetComponentData(entity, vertexHandleData);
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

		public static implicit operator int(MeshVertex v) { return v.vertexHandleData.vertexID; }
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
