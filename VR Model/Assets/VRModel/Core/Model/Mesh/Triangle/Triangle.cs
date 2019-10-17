using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes.Triangles
{
	[System.Serializable]
	public struct TriangleData : IComponentData
	{

		public int meshIndex;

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

	public class Triangle : MonoBehaviour, IConvertGameObjectToEntity
	{
		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{
			var triangleData = new TriangleData();
			triangleData.dirty = true;
			dstManager.AddComponentData<TriangleData>(entity, triangleData);
		}
	}
}