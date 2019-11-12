using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class ExtrudeToolHandle : MeshToolHandle<ExtrudeTool>
	{
		protected override void BeginAction()
		{
			selectedEntities = ExtrudeTool.Extrude(selectedEntities);
		}

		protected override void EndAction()
		{
			
		}
	}
}