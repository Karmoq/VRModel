using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;



namespace KAR.VRModel.Core.Meshes.Handles
{
	[System.Serializable]
	public struct VertexHandleData : IComponentData
	{
		/// <summary> The vertex ID of this handle </summary>
		public int vertexID;

		/// <summary> The global position of the vertex </summary>
		public float3 globalPosition;

		/// <summary> True if the vertex has changed position </summary>
		public bool dirty;
	}

	public class VertexHandle : MonoBehaviour, IConvertGameObjectToEntity
	{
		public float3 position;

		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{
			var vertexData = new VertexHandleData();
			dstManager.AddComponentData<VertexHandleData>(entity, vertexData);
		}
	}
}