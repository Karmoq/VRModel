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
		private AdditiveActionFactory actionFactory = new AdditiveActionFactory();
		public HashSet<int> currentMeshIDs = new HashSet<int>(); // The currently affected meshIDs

		protected override void BeginAction()
		{
			selectedEntities = handleShape.GetEntitiesInCollider();
			currentMeshIDs = GetMeshIDsFromEntities(selectedEntities);

			actionFactory.SetPreStates(currentMeshIDs);

			selectedEntities = ExtrudeTool.Extrude(selectedEntities);
			active = true;
		}

		protected override void EndAction()
		{
			actionFactory.SetPostStates(currentMeshIDs);
			actionFactory.AddToHistory();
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