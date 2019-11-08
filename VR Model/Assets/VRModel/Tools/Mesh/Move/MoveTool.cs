using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{

	/// <summary> Moves handles in a zone, depending on the mode </summary>
	public class MoveTool : MeshTool
	{
		public MoveAction currentAction;

		private VertexUpdateSystem vertexUpdateSystem => World.Active.GetExistingSystem<VertexUpdateSystem>();


		private void Update()
		{
			if (active)
			{
				UpdateSelectionPositions();
			}
			else
			{
				UpdateHovered();
			}
			positionLastFrame = transform.position;
		}


		#region Action
		protected override void OnBeginAction()
		{
			// find the mesh we are editing
			active = true;

			if (currentAction == null)
			{
				currentAction = Action.CreateInstance<MoveAction>();
			}

			foreach (var entity in selectedEntities)
			{
				manager.SetComponentData(entity, new SelectableData()
				{
					state = SelectState.Selected
				});
			}


			#region Add Prepositions
			foreach (var entity in selectedEntities)
			{
				// if (Handles.mode == HandleMode.Vertices)
				// {
				// 	VertexHandleData vertexData = manager.GetComponentData<VertexHandleData>(entity);
				// 	Vector3 localPosition = MeshController.GetLocalPositionOfVertex(vertexData);
				// 	// currentAction.AddPrePosition(vertexData.address, localPosition);

				// 	if (!manager.HasComponent<SelectableData>(entity))
				// 	{
				// 		manager.AddComponentData(entity, new SelectableData());
				// 	}
				// }
				// else if (Handles.mode == HandleMode.Edges)
				// {
				// 	EdgeHandleData edgeData = manager.GetComponentData<EdgeHandleData>(entity);

				// 	Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionA);
				// 	Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionB);

				// 	currentAction.AddPrePosition(new VertexAddress(edgeData.meshID, edgeData.vertexA), localPositionA);
				// 	currentAction.AddPrePosition(new VertexAddress(edgeData.meshID, edgeData.vertexB), localPositionB);


				// 	if (!manager.HasComponent<SelectableData>(entity))
				// 	{
				// 		manager.AddComponentData(entity, new SelectableData());
				// 	}
				// }
				// else if (Handles.mode == HandleMode.Triangles)
				// {
				// 	TriangleHandleData triangleData = manager.GetComponentData<TriangleHandleData>(entity);

				// 	Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionA);
				// 	Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionB);
				// 	Vector3 localPositionC = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionC);

				// 	currentAction.AddPrePosition(new VertexAddress(triangleData.meshID, triangleData.vertexA), localPositionA);
				// 	currentAction.AddPrePosition(new VertexAddress(triangleData.meshID, triangleData.vertexB), localPositionB);
				// 	currentAction.AddPrePosition(new VertexAddress(triangleData.meshID, triangleData.vertexC), localPositionC);


				// }
				if (!manager.HasComponent<SelectableData>(entity))
				{
					manager.AddComponentData(entity, new SelectableData());
				}
			}
			#endregion
		}
		protected override void OnCompleteAction()
		{
			active = false;

			#region Add Postpositions
			foreach (var entity in selectedEntities)
			{
				// TODO: Reimplement history tracking

				// if (Handles.mode == HandleMode.Vertices)
				// {
				// 	VertexHandleData vertexData = manager.GetComponentData<VertexHandleData>(entity);
				// 	Vector3 localPosition = MeshController.GetLocalPositionOfVertex(vertexData);
				// 	currentAction.AddPostPosition(vertexData.address, localPosition);
				// }
				// else if (Handles.mode == HandleMode.Edges)
				// {
				// 	EdgeHandleData edgeData = manager.GetComponentData<EdgeHandleData>(entity);

				// 	Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionA);
				// 	Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(edgeData.meshID, edgeData.positionB);

				// 	currentAction.AddPostPosition(new VertexAddress(edgeData.meshID, edgeData.vertexA), localPositionA);
				// 	currentAction.AddPostPosition(new VertexAddress(edgeData.meshID, edgeData.vertexB), localPositionB);
				// }
				// else if (Handles.mode == HandleMode.Triangles)
				// {
				// 	TriangleHandleData triangleData = manager.GetComponentData<TriangleHandleData>(entity);

				// 	Vector3 localPositionA = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionA);
				// 	Vector3 localPositionB = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionB);
				// 	Vector3 localPositionC = MeshController.GetLocalPositionOfVertex(triangleData.meshID, triangleData.positionC);

				// 	currentAction.AddPostPosition(new VertexAddress(triangleData.meshID, triangleData.vertexA), localPositionA);
				// 	currentAction.AddPostPosition(new VertexAddress(triangleData.meshID, triangleData.vertexB), localPositionB);
				// 	currentAction.AddPostPosition(new VertexAddress(triangleData.meshID, triangleData.vertexC), localPositionC);
				// }

				// Cleanup selected Entitities
				manager.SetComponentData(entity, new SelectableData()
				{
					state = SelectState.None
				});
			}
			#endregion

			if (selectedEntities.Count > 0)
			{
				currentAction.name = "Moved " + selectedEntities.Count + " handles";
			}

			selectedEntities.Clear(); // Clear selectedEntities so that they get refreshed next frame
		}
		#endregion
	}
}