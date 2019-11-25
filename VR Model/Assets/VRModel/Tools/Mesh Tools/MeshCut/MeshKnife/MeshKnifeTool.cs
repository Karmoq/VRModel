using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using UnityEngine;


namespace KAR.VRModel.Tools.Meshes
{
	public class MeshKnifeTool : MeshCutTool
	{
		public static void Cut(List<EdgecastHit> edgecastHits)
		{
			MeshPart cutPart = new MeshPart();
			cutPart.Cut(edgecastHits);

			MeshUpdateSystem.SetVerticesDirty();
			MeshUpdateSystem.SetTrianglesDirty();
		}
	}
}