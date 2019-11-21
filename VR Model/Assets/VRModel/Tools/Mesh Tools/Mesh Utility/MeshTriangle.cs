
using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{

	public class MeshTriangle
	{
		public Entity entity => triangleHandle.entity;
		public TriangleHandleData triangleHandle;
		public bool dirty = false;

		public MeshTriangle(TriangleHandleData handle, bool dirty = false)
		{
			this.triangleHandle = handle;
			this.dirty = dirty;
		}

		#region Checks
		#region Contains Edge
		/// <summary> Checks if the triangleHandleData contains the given edge. If it does, it returns the exact edge direction </summary>
		public TriangleSide GetSide(MeshEdge edge)
		{
			return GetSide(this, edge);
		}

		/// <summary> Checks if the triangleHandleData contains the given edge. If it does, it returns the exact edge direction </summary>
		public static TriangleSide GetSide(MeshTriangle triangle, MeshEdge edge)
		{
			return GetSide(triangle.triangleHandle, edge);
		}

		/// <summary> Checks if the triangleHandleData contains the given edge. If it does, it returns the exact edge direction </summary>
		public static TriangleSide GetSide(TriangleHandleData triangleHandleData, MeshEdge edge)
		{
			// AB
			if (edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDA
			 && edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDB)
				return TriangleSide.AB;
			// BA
			if (edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDB
			 && edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDA)
				return TriangleSide.BA;

			// BC
			if (edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDB
			 && edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDC)
				return TriangleSide.BC;
			// CB
			if (edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDC
			 && edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDB)
				return TriangleSide.CB;

			// CA
			if (edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDC
			&& edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDA)
				return TriangleSide.CA;
			// AC
			if (edge.edgeHandle.vertexIDA == triangleHandleData.vertexIDA
			 && edge.edgeHandle.vertexIDB == triangleHandleData.vertexIDC)
				return TriangleSide.AC;

			return TriangleSide.None;
		}
		#endregion
		#endregion

		#region Data replacement
		/// <summary> Replaces all vertices in the trianglehandle from vertexPair.vertexA to vertexPair.vertexB </summary>
		public void ReplaceVertices(List<VertexPair> vertexPairs)
		{
			foreach (VertexPair vertexPair in vertexPairs)
			{
				MeshVertex oldVertex = vertexPair.vertexA;
				MeshVertex newVertex = vertexPair.vertexB;

				if (triangleHandle.vertexIDA == oldVertex.vertexHandle.vertexID)
				{
					// Refresh the global vertex ID
					triangleHandle.vertexIDA = newVertex.vertexHandle.vertexID;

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
				else if (triangleHandle.vertexIDB == oldVertex.vertexHandle.vertexID)
				{
					// Refresh the global vertex ID
					triangleHandle.vertexIDB = newVertex.vertexHandle.vertexID;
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
				else if (triangleHandle.vertexIDC == oldVertex.vertexHandle.vertexID)
				{
					// Refresh the global vertex ID
					triangleHandle.vertexIDC = newVertex.vertexHandle.vertexID;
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

		public void ReplaceVertex(int cornerIndex, MeshVertex vertex)
		{
			if (cornerIndex == 0)
			{
				triangleHandle.positionA = vertex.vertexHandle.globalPosition;
				triangleHandle.vertexIDA = vertex.vertexID;
				triangleHandle.vertexIndexA = vertex.vertexAddresses[0].vertexIndex;
			}
			else if (cornerIndex == 1)
			{
				triangleHandle.positionB = vertex.vertexHandle.globalPosition;
				triangleHandle.vertexIDB = vertex.vertexID;
				triangleHandle.vertexIndexB = vertex.vertexAddresses[0].vertexIndex;
			}
			else if (cornerIndex == 2)
			{
				triangleHandle.positionC = vertex.vertexHandle.globalPosition;
				triangleHandle.vertexIDC = vertex.vertexID;
				triangleHandle.vertexIndexC = vertex.vertexAddresses[0].vertexIndex;
			}
			dirty = true;
		}

		#endregion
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


		public static List<MeshTriangle> GetAll()
		{
			List<MeshTriangle> result = new List<MeshTriangle>();
			NativeArray<Entity> entityArray = MeshUtility.TriangleQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<TriangleHandleData> triangleHandleDataArray = MeshUtility.TriangleQuery.ToComponentDataArray<TriangleHandleData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				TriangleHandleData triangleHandleData = triangleHandleDataArray[i];

				MeshTriangle newMeshVertex = new MeshTriangle(triangleHandleData);
				result.Add(newMeshVertex);
			}

			entityArray.Dispose();
			triangleHandleDataArray.Dispose();
			return result;
		}
	}
}
