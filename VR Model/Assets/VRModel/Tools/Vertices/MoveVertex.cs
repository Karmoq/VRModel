using System.Collections.Generic;
using KAR.VRModel.HistorySystem;
using KAR.VRModel.Meshes.Vertices;
using UnityEngine;


namespace KAR.VRModel.Tools
{
	public class MoveVertex : Tool
	{

		public List<VertexController> controllers = new List<VertexController>();
		public Mesh currentMesh;
		public MoveVertexAction currentAction;

		public override void OnBeginAction()
		{
			// find the mesh we are editing



			if (currentAction == null)
			{
				currentAction = Action.CreateInstance<MoveVertexAction>();
			}

		}

		public override void OnUpdateAction()
		{
			// Move all selected vertexControllers
		}

		public override void OnCompleteAction()
		{
			// Add Action to current stream

			currentAction = null;
		}
	}
}