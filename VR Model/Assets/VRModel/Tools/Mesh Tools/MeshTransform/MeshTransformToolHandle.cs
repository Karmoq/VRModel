using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshTransformToolHandle : MeshToolHandle
	{
		protected override void BeginAction()
		{
			// -> create history action
			// -> set history begin state
		}

		protected override void EndAction()
		{
			// -> set history end state
			// -> save history action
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