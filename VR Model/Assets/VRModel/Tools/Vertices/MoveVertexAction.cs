using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.HistorySystem;
using KAR.VRModel.Meshes.Vertices;
using UnityEngine;

public class MoveVertexAction : Action
{
	public List<VertexPosition> prePositions = new List<VertexPosition>();
	public List<VertexPosition> postPositions = new List<VertexPosition>();

	public override void Do()
	{
		//TODO: Implement this
	}

	public override void Undo()
	{
		//TODO: Implement this
	}
}
[System.Serializable]
public class VertexPosition
{
	public VertexPosition(Mesh _mesh, int _vertexIndex, Vector3 _position)
	{
		mesh = _mesh;
		vertexIndex = _vertexIndex;
		position = _position;
	}

	public Mesh mesh;
	public int vertexIndex;
	public Vector3 position;
}
