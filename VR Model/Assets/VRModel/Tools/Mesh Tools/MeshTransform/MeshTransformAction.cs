using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.VRModel.HistorySystem
{
	public class MeshTransformAction : Action
	{
		[SerializeField] protected List<VertexAddressPosition> prePositions = new List<VertexAddressPosition>();
		[SerializeField] protected List<VertexAddressPosition> postPositions = new List<VertexAddressPosition>();

		public override void Do()
		{
			ApplyPositions(postPositions);
		}

		public override void Undo()
		{
			ApplyPositions(prePositions);
		}

		private void ApplyPositions(List<VertexAddressPosition> vertexPositions)
		{
			List<VertexIDPosition> vertexIDPositions = new List<VertexIDPosition>();
			foreach (var vertexPosition in vertexPositions)
			{
				VertexID vertexID = VertexUpdateSystem.GetVertexDataFromVertexAddress(vertexPosition.address).vertexID;
				vertexIDPositions.Add(new VertexIDPosition { vertexID = vertexID, globalPosition = vertexPosition.position });
			}
			World.Active.GetExistingSystem<VertexUpdateSystem>()?.SetVertexPositions(vertexIDPositions.ToArray());
		}

		public void AddPrePosition(List<VertexAddressPosition> positions)
		{
			prePositions.AddRange(positions);
			if (positions.Count > 0) hasData = true;
		}
		public void AddPrePosition(params VertexAddressPosition[] positions)
		{
			prePositions.AddRange(positions);
			if (positions.Length > 0) hasData = true;
		}

		public void AddPostPosition(List<VertexAddressPosition> positions)
		{
			postPositions.AddRange(positions);
			if (positions.Count > 0) hasData = true;
		}
		public void AddPostPosition(params VertexAddressPosition[] positions)
		{
			postPositions.AddRange(positions);
			if (positions.Length > 0) hasData = true;
		}

	}

	[System.Serializable]
	public struct VertexAddressPosition
	{
		public VertexAddress address;
		public Vector3 position;

		public VertexAddressPosition(VertexAddress address, float3 globalPosition)
		{
			this.address = address;
			this.position = globalPosition;
		}
	}
}