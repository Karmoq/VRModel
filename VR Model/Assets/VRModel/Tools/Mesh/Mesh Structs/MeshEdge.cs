using System;
using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshEdge
	{
		public Entity entity;
		public EdgeHandleData edgeHandle;
		public bool dirty;

		public MeshEdge(Entity entity, EdgeHandleData handle, bool dirty = false)
		{
			this.entity = entity;
			this.edgeHandle = handle;
			this.dirty = dirty;
		}

		public bool ApplyChanges(EntityManager manager)
		{
			if (dirty)
			{
				dirty = false;
				manager.SetComponentData(entity, edgeHandle);
				return true;
			}
			return false;
		}

		/// <summary> Replaces all vertices in the edgeHandle from vertexPair.vertexA to vertexPair.vertexB </summary>
		public void ReplaceVertices(List<VertexPair> vertexPairs)
		{
			foreach (VertexPair vertexPair in vertexPairs)
			{
				MeshVertex oldVertex = vertexPair.vertexA;
				MeshVertex newVertex = vertexPair.vertexB;

				if (edgeHandle.vertexIDA == oldVertex.vertexHandleData.vertexID)
				{
					edgeHandle.vertexIDA = newVertex.vertexHandleData.vertexID;
					dirty = true;
				}
				else if (edgeHandle.vertexIDB == oldVertex.vertexHandleData.vertexID)
				{
					edgeHandle.vertexIDB = newVertex.vertexHandleData.vertexID;
					dirty = true;
				}
			}
		}
	}
}
