using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;




[System.Serializable]
public struct VertexData : IComponentData
{
	/// <summary> The index used for mesh identification </summary>
	public int meshIndex;

	/// <summary> The index of the vertex </summary>
	public int index;

	/// <summary> The global position of the vertex </summary>
	public float3 position;
}

public class Vertex : MonoBehaviour, IConvertGameObjectToEntity
{
	public float3 position;

	public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
	{
		dstManager.AddComponent<VertexData>(entity);
		dstManager.SetComponentData(entity, new VertexData() { position = this.position });
	}
}