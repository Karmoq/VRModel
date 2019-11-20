using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class ExtrudeToolHandle : MeshToolHandle
	{
		protected override void BeginAction()
		{
			selectedEntities = ExtrudeTool.Extrude(selectedEntities);
		}

		protected override void EndAction()
		{

		}

		protected override void Update()
		{
			base.Update();

			if (!active)
			{
				UpdateHovered();
			}
			else
			{
				MoveSelectedEntities(globalMatrix.GetPosition() - lastFrameMatrix.GetPosition());
			}
		}
	}
}