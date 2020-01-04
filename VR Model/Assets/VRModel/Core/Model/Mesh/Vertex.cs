// using UnityEngine;


using Unity.Mathematics;

namespace KAR.VRModel.Core.Meshes
{
	[System.Serializable]
	/// <summary> A combination of a meshIndex and a vertex Index </summary>
	public struct VertexAddress
	{
		[Unity.Collections.ReadOnly] public int meshID; // Identifying member
		[Unity.Collections.ReadOnly] public int vertexIndex; // Identifying member
		[Unity.Collections.ReadOnly] public float2 uv;
		[Unity.Collections.ReadOnly] public float2 uv2;
		[Unity.Collections.ReadOnly] public float3 normal;
		[Unity.Collections.ReadOnly] public float4 tangent;

		public VertexAddress(int meshID, int vertexIndex)
		{
			this.meshID = meshID;
			this.vertexIndex = vertexIndex;

			this.uv = default(float2);
			this.uv2 = default(float2);
			this.normal = default(float3);
			this.tangent = default(float4);
		}

		public VertexAddress(int meshID, int vertexIndex, float2 uv, float2 uv2, float3 normal, float4 tangent)
		{
			this.meshID = meshID;
			this.vertexIndex = vertexIndex;
			this.uv = uv;
			this.uv2 = uv2;
			this.tangent = tangent;
			this.normal = normal;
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
}