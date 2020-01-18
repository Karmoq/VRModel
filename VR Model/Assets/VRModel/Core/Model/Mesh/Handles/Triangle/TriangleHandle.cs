using System;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using static KAR.VRModel.Core.Meshes.MeshController;

namespace KAR.VRModel.Core.Meshes.Handles
{
	[System.Serializable]
	public struct TriangleHandleData : IComponentData
	{
		public int triangleID;
		public int meshID;

		[NonSerialized] public Entity entity;
		public bool positionsDirty;
		public bool indicesDirty;


		#region Vertex A
		/// <summary> The global vertexID </summary>
		public VertexID vertexIDA;

		/// <summary> The mesh-relative vertex index </summary>
		public int vertexIndexA;

		/// <summary> The global position of the vertex </summary>
		public float3 positionA;
		#endregion

		#region Vertex B
		public VertexID vertexIDB;

		public int vertexIndexB;

		public float3 positionB;
		#endregion

		#region Vertex C
		public VertexID vertexIDC;

		public int vertexIndexC;

		public float3 positionC;
		#endregion

		#region Information Data
		public float3 center;
		#endregion


		public bool Contains(VertexID vertexID)
		{
			return vertexIDA == vertexID || vertexIDB == vertexID || vertexIDC == vertexID;
		}
	}

	public enum TriangleSide
	{
		None,
		AB,
		AC,
		BC,
		BA,
		CA,
		CB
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