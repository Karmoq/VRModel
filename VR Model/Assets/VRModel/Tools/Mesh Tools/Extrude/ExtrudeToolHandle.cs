using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	[RequireComponent(typeof(HandleModeSelector))]
	public class ExtrudeToolHandle : MeshToolHandle
	{
		protected override void BeginAction()
		{
			selectedEntities = GetEntitiesInCollider();
			selectedEntities = ExtrudeTool.Extrude(selectedEntities);
			active = true;
		}

		protected override void EndAction()
		{
			selectedEntities.Clear();
		}

		protected override void Update()
		{
			if (active)
			{
				MoveSelectedEntities(globalMatrix.GetPosition() - lastFrameMatrix.GetPosition());
			}
			else
			{
				selectedEntities = GetEntitiesInCollider();
			}
			UpdateSelectStates();
		}
	}
}