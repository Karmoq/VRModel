using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshTransformToolHandle : MeshToolHandle<MeshTransformTool>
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
	}
}