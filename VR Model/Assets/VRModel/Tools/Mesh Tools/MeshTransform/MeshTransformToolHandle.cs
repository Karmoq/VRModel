using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core;
using KAR.VRModel.UI;

namespace KAR.VRModel.Tools.Meshes
{
	[RequireComponent(typeof(HandleModeSelector))]
	public class MeshTransformToolHandle : MeshToolHandle
	{

		public MeshTransformAction currentAction;
		protected override void BeginAction()
		{
			selectedEntities = handleShape.GetEntitiesInCollider();

			currentAction = ScriptableObject.CreateInstance<MeshTransformAction>();
			if (currentAction != null)
			{
				currentAction.AddPrePosition(GetPositions(selectedEntities));
			}
		}

		protected override void EndAction()
		{
			if (currentAction != null)
			{
				currentAction.AddPostPosition(GetPositions(selectedEntities));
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

		protected List<VertexAddressPosition> GetPositions(List<Entity> selectedEntities)
		{
			var result = new List<VertexAddressPosition>();
			var vertexIDs = MeshTool.GetSelectedVertexIDs(selectedEntities);

			var vertexPositions = VertexUpdateSystem.GetVertexDataFromVertexID(vertexIDs.ToArray());
			foreach (var vertexHandle in vertexPositions)
			{
				var addressBuffer = manager.GetBuffer<VertexAddressBufferElement>(vertexHandle.entity);
				foreach (var address in addressBuffer)
				{
					result.Add(new VertexAddressPosition(address.address, vertexHandle.globalPosition));
				}
			}
			return result;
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
