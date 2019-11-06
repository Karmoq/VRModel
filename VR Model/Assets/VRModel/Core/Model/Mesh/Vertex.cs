using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes
{
	[System.Serializable]
	public struct VertexData : IComponentData
	{
		public int vertexID; // The ID of this vertexData. Not to be confused with the vertexIndex, which is in the address!
		public int meshID; // The meshID of the vertexData

		public float3 globalPosition; // The global position of the vertices
		public bool dirty;

		/// <summary> Returns a vertexData with vertexID -1 and meshID -1 </summary>
		public static VertexData Null
		{
			get { return new VertexData() { vertexID = -1, meshID = -1 }; }
		}

		public static bool operator ==(VertexData a, VertexData b)
		{
			return a.vertexID == b.vertexID;
		}
		public static bool operator !=(VertexData a, VertexData b)
		{
			return a.vertexID != b.vertexID;
		}

		public static implicit operator int(VertexData vertexData) { return vertexData.vertexID; }
	}

	public class Vertex : MonoBehaviour, IConvertGameObjectToEntity
	{
		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{
			dstManager.AddComponentData<VertexData>(entity, new VertexData());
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

	public struct VertexAddressBufferElement : IBufferElementData
	{
		public static implicit operator VertexAddress(VertexAddressBufferElement e) { return e.address; }
		public static implicit operator VertexAddressBufferElement(VertexAddress e)
		{
			return new VertexAddressBufferElement { address = e };
		}
		public VertexAddress address;
	}

	public struct VertexIDPosition
	{
		public int vertexID;
		public Vector3 globalPosition;
	}
}