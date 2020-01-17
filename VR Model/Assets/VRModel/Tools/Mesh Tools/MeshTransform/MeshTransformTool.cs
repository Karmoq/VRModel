using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshTransformTool : MeshTool
	{
		public PerHandleFalloffCurveSetting falloff;
	}
}