using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class ExtrudeToolHandle : MeshTransformToolHandle
	{
		private ExtrudeTool extrudeTool => tool as ExtrudeTool;

		protected AdditiveAction additiveAction;
		private AdditiveActionFactory actionFactory = new AdditiveActionFactory();


		protected override void BeginAction()
		{
			selectedEntities = handleShape.GetCurrentEntities();
			var currentMeshIDs = GetMeshIDsFromEntities(selectedEntities);

			actionFactory.SetPreStates(currentMeshIDs);

			selectedEntities = ExtrudeTool.Extrude(selectedEntities);

			actionFactory.SetPostStates(currentMeshIDs);
			actionFactory.SendToHistory();

			TriangleHandleUpdateSystem.RefreshAll();
			HandleRenderSystem.RefreshHandleColors();
		}

		protected override void EndAction()
		{
		}

		protected override void OnEntitiesEnter(List<Entity> entities)
		{
			foreach (var entity in entities)
			{
				manager.SetComponentData(entity, new SelectableData(extrudeTool.color));
			}
		}

		protected override void OnEntitiesExit(List<Entity> entities)
		{
			foreach (var entity in entities)
			{
				manager.SetComponentData(entity, new SelectableData(SelectableData.defaultColor));
			}
		}

		protected override void Update()
		{
			if (active)
			{
				falloffPositions = handleFalloff.CalculateFalloffPositions(selectedEntities);
				MoveSelectedEntities();
				Debug.Log(selectedEntities.Count);
			}
		}
	}
}