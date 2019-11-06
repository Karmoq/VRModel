using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using static KAR.VRModel.Core.Meshes.MeshController;

namespace KAR.VRModel.Core.Meshes.Handles
{
	[System.Serializable]
	public struct TriangleHandleData : IComponentData
	{
		public bool positionsDirty;
		public bool indicesDirty;

		public int triangleID; // For use in the meshcontroller to identify the triangle
		public int meshID;

		#region Vertex A
		/// <summary> The global vertexID </summary>
		public int vertexIDA;
		/// <summary> The mesh-relative vertex index </summary>
		public int vertexIndexA;
		/// <summary> The global position of the vertex </summary>
		public float3 positionA;
		#endregion

		#region Vertex B
		public int vertexIDB;
		public int vertexIndexB;
		public float3 positionB;
		#endregion

		#region Vertex C
		public int vertexIDC;
		public int vertexIndexC;
		public float3 positionC;
		#endregion

		#region Information Data
		public float3 center;
		#endregion

		public bool ContainsEdge(EdgeHandleData edge)
		{
			// AB
			if (edge.vertexA == vertexIDA && edge.vertexB == vertexIDB
			|| edge.vertexB == vertexIDA && edge.vertexA == vertexIDB) return true;

			// BC
			if (edge.vertexA == vertexIDB && edge.vertexB == vertexIDC
			|| edge.vertexB == vertexIDB && edge.vertexA == vertexIDC) return true;

			// CA
			if (edge.vertexA == vertexIDC && edge.vertexB == vertexIDA
			|| edge.vertexB == vertexIDC && edge.vertexA == vertexIDA) return true;

			return false;
		}
	}

	public class TriangleHandle : MonoBehaviour, IConvertGameObjectToEntity
	{
		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{
			var triangleData = new TriangleHandleData();
			triangleData.positionsDirty = true;
			dstManager.AddComponentData<TriangleHandleData>(entity, triangleData);
		}
	}
}