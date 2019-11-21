using System;
using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshEdge
	{
		public Entity entity => edgeHandle.entity;
		public EdgeHandleData edgeHandle;
		public bool dirty;

		public MeshEdge(EdgeHandleData handle, bool dirty = false)
		{
			this.edgeHandle = handle;
			this.dirty = dirty;
		}

		public bool ApplyChanges(EntityManager manager)
		{
			if (dirty)
			{
				dirty = false;
				edgeHandle.dirty = true;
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

				if (edgeHandle.vertexIDA == oldVertex.vertexHandle.vertexID)
				{
					edgeHandle.vertexIDA = newVertex.vertexHandle.vertexID;
					dirty = true;
				}
				else if (edgeHandle.vertexIDB == oldVertex.vertexHandle.vertexID)
				{
					edgeHandle.vertexIDB = newVertex.vertexHandle.vertexID;
					dirty = true;
				}
			}
		}


		public static List<MeshEdge> GetAll()
		{
			List<MeshEdge> result = new List<MeshEdge>();
			NativeArray<Entity> entityArray = MeshUtility.EdgeQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<EdgeHandleData> edgeHandleDataArray = MeshUtility.EdgeQuery.ToComponentDataArray<EdgeHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				EdgeHandleData edgeHandleData = edgeHandleDataArray[i];

				MeshEdge newMeshVertex = new MeshEdge(edgeHandleData);
				result.Add(newMeshVertex);
			}

			entityArray.Dispose();
			edgeHandleDataArray.Dispose();
			return result;
		}

	}
}
