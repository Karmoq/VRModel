using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{

	public class MeshTriangle
	{
		public Entity entity;
		public TriangleHandleData triangleHandle;
		public int id => triangleHandle.triangleID;
		public bool dirty = false;

		public MeshTriangle(Entity entity, TriangleHandleData handle, bool dirty = false)
		{
			this.entity = entity;
			this.triangleHandle = handle;
			this.dirty = dirty;
		}


		#region Checks
		#region Contains Edge
		/// <summary> Checks if the triangle contains the given edge. If it does, it returns the index of the edge, else it returns -1 </summary>
		public TriangleSide ContainsEdge(MeshEdge edge)
		{
			return ContainsEdge(this, edge);
		}

		/// <summary> Checks if the triangle contains the given edge. If it does, it returns the index of the edge, else it returns -1 </summary>
		public static TriangleSide ContainsEdge(MeshTriangle triangle, MeshEdge edge)
		{
			return ContainsEdge(triangle.triangleHandle, edge);
		}

		/// <summary> Checks if the triangleHandleData contains the given edge. If it does, it returns the index of the edge, else it returns -1 </summary>
		public static TriangleSide ContainsEdge(TriangleHandleData triangleHandleData, MeshEdge edge)
		{
			// AB
			if (edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDA && edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDB
			|| edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDA && edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDB) return TriangleSide.AB;

			// BC
			if (edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDB && edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDC
			|| edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDB && edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDC) return TriangleSide.BC;

			// CA
			if (edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDC && edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDA
			|| edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDC && edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDA) return TriangleSide.CA;

			return TriangleSide.None;
		}
		#endregion
		#endregion

		/// <summary> Replaces all vertices in the trianglehandle from vertexPair.vertexA to vertexPair.vertexB </summary>
		public void ReplaceVertices(List<VertexPair> vertexPairs)
		{
			foreach (VertexPair vertexPair in vertexPairs)
			{
				MeshVertex oldVertex = vertexPair.vertexA;
				MeshVertex newVertex = vertexPair.vertexB;

				if (triangleHandle.vertexIDA == oldVertex.vertexData.vertexID)
				{
					// Refresh the global vertex ID
					triangleHandle.vertexIDA = newVertex.vertexData.vertexID;

					// Since trianglehandle also tracks mesh-relative vertices, we have to update all addresses as well
					for (int vai = 0; vai < oldVertex.vertexAddresses.Count; vai++)
					{
						if (triangleHandle.vertexIndexA == oldVertex.vertexAddresses[vai].vertexIndex)
						{
							triangleHandle.vertexIndexA = newVertex.vertexAddresses[vai].vertexIndex;
						}
					}
					dirty = true;
				}
				else if (triangleHandle.vertexIDB == oldVertex.vertexData.vertexID)
				{
					// Refresh the global vertex ID
					triangleHandle.vertexIDB = newVertex.vertexData.vertexID;
					// Since trianglehandle also tracks mesh-relative vertices, we have to update all addresses as well
					for (int vai = 0; vai < oldVertex.vertexAddresses.Count; vai++)
					{
						if (triangleHandle.vertexIndexB == oldVertex.vertexAddresses[vai].vertexIndex)
						{
							triangleHandle.vertexIndexB = newVertex.vertexAddresses[vai].vertexIndex;
						}
					}
					dirty = true;
				}
				else if (triangleHandle.vertexIDC == oldVertex.vertexData.vertexID)
				{
					// Refresh the global vertex ID
					triangleHandle.vertexIDC = newVertex.vertexData.vertexID;
					// Since trianglehandle also tracks mesh-relative vertices, we have to update all addresses as well
					for (int vai = 0; vai < oldVertex.vertexAddresses.Count; vai++)
					{
						if (triangleHandle.vertexIndexC == oldVertex.vertexAddresses[vai].vertexIndex)
						{
							triangleHandle.vertexIndexC = newVertex.vertexAddresses[vai].vertexIndex;
						}
					}
					dirty = true;
				}
			}
		}


		public bool ApplyChanges(EntityManager manager)
		{
			if (dirty)
			{
				triangleHandle.indicesDirty = true;
				triangleHandle.positionsDirty = true;
				manager.SetComponentData(entity, triangleHandle);
				dirty = false;
				return true;
			}
			return false;
		}
	}
}
