using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes.Handles
{
	[System.Serializable]
	public struct VertexHandleData : IComponentData
	{
		#region Data
		/// <summary> The Entity ID of this vertexHandle </summary>
		public Entity entity;
		/// <summary> The vertex ID of this handle </summary>
		public int vertexID;

		/// <summary> The meshID of the mesh this vertex belongs to </summary>
		public int meshID;


		/// <summary> The global position of the vertex </summary>
		public float3 globalPosition;

		/// <summary> True if the vertex has changed position </summary>
		public bool dirty;

		public VertexHandleData(Entity entity, int vertexID, int meshID, float3 globalPosition, bool dirty = false)
		{
			this.entity = entity;
			this.vertexID = vertexID;
			this.meshID = meshID;
			this.globalPosition = globalPosition;
			this.dirty = dirty;
		}
		#endregion



		public static VertexHandleData Null => new VertexHandleData() { vertexID = -1 };


		public static bool operator ==(VertexHandleData a, VertexHandleData b)
		{
			return a.vertexID == b.vertexID;
		}
		public static bool operator !=(VertexHandleData a, VertexHandleData b)
		{
			return a.vertexID != b.vertexID;
		}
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

	public struct VertexIDPosition
	{
		public int vertexID;
		public Vector3 globalPosition;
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
}