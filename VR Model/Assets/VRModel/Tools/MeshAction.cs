using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.VRModel.HistorySystem
{
	public abstract class MeshAction : Action
	{
		/// <summary> The positions of edited positions at the beginning of the action (local space) </summary>
		[SerializeField] private List<MeshVertexPosition> prePositions = new List<MeshVertexPosition>();

		/// <summary> The positions of edited positions at the end of the action (local space) </summary>
		[SerializeField] private List<MeshVertexPosition> postPositions = new List<MeshVertexPosition>();

		public override void Do()
		{

		}

		public override void Undo()
		{

		}


		#region Add Positions
		/// <summary> Adds a position to the prepositions of this action (position must be provided in local space) </summary>
		public void AddPreposition(int meshID, int vertexIndex, Vector3 position)
		{
			prePositions.Add(new MeshVertexPosition(meshID, vertexIndex, position));
		}

		public void AddPrePosition(VertexAddress address, Vector3 position)
		{
			prePositions.Add(new MeshVertexPosition(address, position));
		}

		/// <summary> Adds a position to the prepositions of this action (position must be provided in local space) </summary>
		public void AddPostPosition(int meshID, int index, Vector3 position)
		{
			postPositions.Add(new MeshVertexPosition(meshID, index, position));
		}

		public void AddPostPosition(VertexAddress address, Vector3 position)
		{
			postPositions.Add(new MeshVertexPosition(address, position));
		}
		#endregion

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

	}
}