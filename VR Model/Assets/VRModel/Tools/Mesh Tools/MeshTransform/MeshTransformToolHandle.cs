using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	[RequireComponent(typeof(HandleModeSelector))]
	public class MeshTransformToolHandle : MeshToolHandle
	{
		protected override void BeginAction()
		{
			selectedEntities = GetEntitiesInCollider();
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