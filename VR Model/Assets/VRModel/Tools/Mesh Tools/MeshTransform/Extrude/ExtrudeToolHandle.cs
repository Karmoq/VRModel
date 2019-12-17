using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using KAR.VRModel.HistorySystem;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class ExtrudeToolHandle : MeshTransformToolHandle
	{
		protected AdditiveAction additiveAction;
		public HashSet<int> currentMeshIDs = new HashSet<int>(); // The currently affected meshIDs

		protected override void BeginAction()
		{
			selectedEntities = handleShape.GetEntitiesInCollider();
			currentMeshIDs = GetMeshIDsFromEntities(selectedEntities);

			additiveAction = AdditiveAction.CreateInstance<AdditiveAction>();
			additiveAction.SetPreStates(currentMeshIDs);

			selectedEntities = ExtrudeTool.Extrude(selectedEntities);
			active = true;
		}

		protected override void EndAction()
		{
			if (additiveAction != null)
			{
				additiveAction.SetPostStates(currentMeshIDs);
				if (additiveAction.hasData)
				{
					PrefabModeController.singleton.modelController.model.history.mainStream.AddAction(additiveAction);
				}
				else
				{
					Destroy(additiveAction);
				}
				additiveAction = null;
			}
			selectedEntities.Clear();
		}

		protected override void Update()
		{
			if (active)
			{
				MoveSelectedEntities();
			}
			else
			{
				selectedEntities = handleShape.GetEntitiesInCollider();
			}
			UpdateSelectStates();
		}
	}
}