using System;
using System.Collections.Generic;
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
		[NonSerialized] public Entity entity;
		/// <summary> The vertex ID of this handle </summary>
		public VertexID vertexID;

		public int meshID => vertexID.meshID;

		/// <summary> The global position of the vertex </summary>
		public float3 globalPosition;

		/// <summary> True if the vertex has changed position </summary>
		public bool dirty;

		public VertexHandleData(Entity entity, VertexID vertexID, float3 globalPosition, bool dirty = false)
		{
			this.entity = entity;
			this.vertexID = vertexID;
			this.globalPosition = globalPosition;
			this.dirty = dirty;
		}
		#endregion



		public static VertexHandleData Null => new VertexHandleData()
		{
			vertexID = VertexID.Null,
			entity = Entity.Null,
		};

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
		public VertexID vertexID;
		public Vector3 globalPosition;

		public VertexIDPosition(VertexID vertexID, Vector3 globalPosition)
		{
			this.vertexID = vertexID;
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

	/// <summary> A vertexHandle with a list of its addresses </summary>
	[System.Serializable]
	public struct VertexHandleWithAddresses
	{
		public VertexHandleData vertexHandleData;
		public List<VertexAddress> addresses;
		public VertexHandleWithAddresses(VertexHandleData vertexHandleData, List<VertexAddress> addresses)
		{
			this.vertexHandleData = vertexHandleData;
			this.addresses = addresses;
		}
	}

	[System.Serializable]
	public struct VertexID
	{
		public int meshID;
		public int vertexID; // Not the index of any vertex! This is a runtime value used by edges and triangles for reference!

		public static VertexID Null => new VertexID(-1, -1);
		public VertexID(int meshID, int vertexID)
		{
			this.meshID = meshID;
			this.vertexID = vertexID;
		}

		public override bool Equals(object obj)
		{
			return obj is VertexID iD &&
				   meshID == iD.meshID &&
				   vertexID == iD.vertexID;
		}

		public override int GetHashCode()
		{
			var hashCode = 1962665283;
			hashCode = hashCode * -1521134295 + meshID.GetHashCode();
			hashCode = hashCode * -1521134295 + vertexID.GetHashCode();
			return hashCode;
		}

		public static bool operator ==(VertexID a, VertexID b)
		{
			return a.vertexID == b.vertexID && a.meshID == b.meshID;
		}
		public static bool operator !=(VertexID a, VertexID b)
		{
			return a.vertexID != b.vertexID || a.meshID != b.meshID;
		}


		public override string ToString()
		{
			return $"[{meshID} - {vertexID}]";
		}
	}
}