using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.HistorySystem;
using UnityEngine;

public class MoveVertexAction : Action
{
	public Mesh mesh;

	public List<VertexPosition> previousPositions = new List<VertexPosition>();

	public override void Do()
	{
	}

	public override void Undo()
	{
	}

	[System.Serializable]
	public class VertexPosition
	{
		public int vertexIndex;
		public Vector3 position;
	}
}
