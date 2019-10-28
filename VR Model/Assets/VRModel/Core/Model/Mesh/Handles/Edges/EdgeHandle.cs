using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	[System.Serializable]
	public struct EdgeHandleData : IComponentData
	{
		/// <summary> The index of the referenced mesh </summary>
		public int meshID;

		/// <summary> The dirty state of this edge </summary>
		public bool dirty;

		#region Vertex A
		/// <summary> The index of the first vertex </summary>
		public int indexA;

		/// <summary> The intended global position of the first vertex </summary>
		public float3 positionA;
		#endregion

		#region VertexB
		/// <summary> The index of the second vertex </summary>
		public int indexB;
		/// <summary> The intended global position of the second vertex </summary>
		public float3 positionB;
		#endregion




		#region Information Data
		/// <summary> The center between the two vertices </summary>
		public float3 center; // Gets updated by the VertexPositionSystem CalculateCenter Job
		#endregion
	}


	public class EdgeHandle : MonoBehaviour, IConvertGameObjectToEntity
	{
		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{
			var edgeData = new EdgeHandleData();
			edgeData.dirty = true;
			dstManager.AddComponentData<EdgeHandleData>(entity, edgeData);
		}
	}
}