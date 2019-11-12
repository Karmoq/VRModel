using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{

	/// <summary> Moves handles in a zone, depending on the mode </summary>
	[CreateAssetMenu(menuName = "VRModel/Tools/Transform Tool")]
	class TransformTool : MeshTool
	{
		public MoveAction currentAction;
	}
}