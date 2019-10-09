using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class Vertex : MonoBehaviour, IConvertGameObjectToEntity
{
	public float3 position;

	public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
	{
		dstManager.AddComponent<VertexData>(entity);
		dstManager.SetComponentData(entity, new VertexData() { position = this.position });
	}
}


[System.Serializable]
public struct VertexData : IComponentData
{
	public int modelIndex;
	public int index;
	public float3 position;
}