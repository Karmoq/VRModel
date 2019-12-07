using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using KAR.VRModel.HistorySystem;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	[RequireComponent(typeof(HandleModeSelector))]
	public class ExtrudeToolHandle : MeshToolHandle
	{
		public AdditiveAction currentAction;
		public HashSet<int> currentMeshIDs = new HashSet<int>(); // The currently affected meshIDs




		protected override void BeginAction()
		{
			selectedEntities = handleShape.GetEntitiesInCollider();
			currentMeshIDs = GetMeshIDsFromEntities(selectedEntities);

			currentAction = AdditiveAction.CreateInstance<AdditiveAction>();
			currentAction.SetPreStates(currentMeshIDs);

			selectedEntities = ExtrudeTool.Extrude(selectedEntities);
			active = true;
		}

		protected override void EndAction()
		{
			if (currentAction != null)
			{
				currentAction.SetPostStates(currentMeshIDs);
				if (currentAction.hasData)
				{
					VRMPrefabModeController.singleton.modelController.model.history.mainStream.AddAction(currentAction);
				}
				else
				{
					Destroy(currentAction);
				}
				currentAction = null;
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