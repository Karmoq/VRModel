// using UnityEngine;


using Unity.Mathematics;

namespace KAR.VRModel.Core.Meshes
{
	[System.Serializable]
	/// <summary> A combination of a meshIndex and a vertex Index </summary>
	public struct VertexAddress
	{
		[Unity.Collections.ReadOnly] public int meshID;
		[Unity.Collections.ReadOnly] public int vertexIndex;
		[Unity.Collections.ReadOnly] public float2 uv;

		public VertexAddress(int meshID, int vertexIndex, float2 uv = default(float2))
		{
			this.meshID = meshID;
			this.vertexIndex = vertexIndex;
			this.uv = uv;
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