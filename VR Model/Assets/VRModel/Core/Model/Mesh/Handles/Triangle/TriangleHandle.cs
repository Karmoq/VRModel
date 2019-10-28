using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes.Handles
{
	[System.Serializable]
	public struct TriangleHandleData : IComponentData
	{

		public int meshID;

		public bool dirty;

		#region Vertex A
		public int indexA;
		public float3 positionA;
		#endregion

		#region Vertex B
		public int indexB;
		public float3 positionB;
		#endregion

		#region Vertex C
		public int indexC;
		public float3 positionC;
		#endregion

		#region Information Data
		public float3 center;
		#endregion
	}

	public class TriangleHandle : MonoBehaviour, IConvertGameObjectToEntity
	{
		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{
			var triangleData = new TriangleHandleData();
			triangleData.dirty = true;
			dstManager.AddComponentData<TriangleHandleData>(entity, triangleData);
		}
	}
}