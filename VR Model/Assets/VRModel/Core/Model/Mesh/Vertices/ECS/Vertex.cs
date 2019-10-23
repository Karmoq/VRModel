using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;




[System.Serializable]
public struct VertexData : IComponentData
{
	public VertexAddress address;

	/// <summary> The global position of the vertex </summary>
	public float3 globalPosition;

	/// <summary> True if the vertex has changed position </summary>
	public bool dirty;
}

public class Vertex : MonoBehaviour, IConvertGameObjectToEntity
{
	public float3 position;

	public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
	{
		var vertexData = new VertexData();
		dstManager.AddComponentData<VertexData>(entity, vertexData);
	}
}

/// <summary> A combination of a meshIndex and a vertex Index </summary>
public struct VertexAddress
{
	[Unity.Collections.ReadOnly] public int meshID;
	[Unity.Collections.ReadOnly] public int vertexIndex;

	public VertexAddress(int meshID, int vertexIndex)
	{
		this.meshID = meshID;
		this.vertexIndex = vertexIndex;
	}

	public override bool Equals(object obj)
	{
		return obj is VertexAddress address &&
			   meshID == address.meshID &&
			   vertexIndex == address.vertexIndex;
	}

	public override int GetHashCode()
	{
		var hashCode = 1791078502;
		hashCode = hashCode * -1521134295 + meshID.GetHashCode();
		hashCode = hashCode * -1521134295 + vertexIndex.GetHashCode();
		return hashCode;
	}

	public static bool operator ==(VertexAddress a, VertexAddress b)
	{
		return a.meshID == b.meshID && a.vertexIndex == b.vertexIndex;
	}
	public static bool operator !=(VertexAddress a, VertexAddress b)
	{
		return a.meshID != b.meshID || a.vertexIndex != b.vertexIndex;
	}
}

/// <summary> A representation of a vertexAddress and a globalPosition </summary>
public struct MeshVertexPosition
{
	[Unity.Collections.ReadOnly] public VertexAddress address;
	[Unity.Collections.ReadOnly] public Unity.Mathematics.float3 globalPosition;

	public MeshVertexPosition(VertexAddress address, float3 globalPosition)
	{
		this.address = address;
		this.globalPosition = globalPosition;
	}

	public MeshVertexPosition(int meshIndex, int vertexIndex, float3 globalPosition)
	{
		this.address = new VertexAddress(meshIndex, vertexIndex);
		this.globalPosition = globalPosition;
	}
}