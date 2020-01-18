using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using UnityEngine;


namespace KAR.VRModel.Tools.Meshes
{

	[RequireComponent(typeof(ToolHandleShape))]
	public class DeleteToolHandle : MeshToolHandle
	{
		public DeleteTool deleteTool => tool as DeleteTool;

		private AdditiveActionFactory actionFactory = new AdditiveActionFactory();


		protected override void BeginAction()
		{
			actionFactory.SetPreStates(GetMeshIDsFromEntities(selectedEntities));

			handleShape.onEntitiesEnter += OnEntitiesEnter;

			Delete(selectedEntities);
		}

		protected override void EndAction()
		{
			actionFactory.SetPostStates(GetMeshIDsFromEntities(selectedEntities));

			handleShape.onEntitiesEnter -= OnEntitiesEnter;

			actionFactory.AddToHistory();
		}


		private void OnEntitiesEnter(List<Entity> entities)
		{
			Delete(entities);
		}

		private void Delete(List<Entity> entities)
		{
			foreach (var entity in entities)
			{
				if (Handles.mode == HandleMode.Vertices)
				{
					DeleteVertex(entity);
				}
				else if (Handles.mode == HandleMode.Edges)
				{
					DeleteEdge(entity);
				}
				else if (Handles.mode == HandleMode.Triangles)
				{
					DeleteTriangle(entity);
				}
			}
		}

		private void DeleteVertex(Entity entity)
		{
			VertexHandleData vertexHandle = manager.GetComponentData<VertexHandleData>(entity);
			VertexID vertexID = vertexHandle.vertexID;

			foreach (var edge in EdgeHandleManager.GetEdgeHandles(vertexID))
			{
				manager.DestroyEntity(edge.entity);
			}

			foreach (var triangle in TriangleHandleManager.GetTriangleHandleDatas(vertexID))
			{
				manager.DestroyEntity(triangle.entity);
			}

			manager.DestroyEntity(entity);
		}

		private void DeleteEdge(Entity entity)
		{
			EdgeHandleData edgeHandle = manager.GetComponentData<EdgeHandleData>(entity);
			VertexID vertexID1 = edgeHandle.vertexIDA;
			VertexID vertexID2 = edgeHandle.vertexIDB;

			foreach (var triangle in TriangleHandleManager.GetTriangleHandleDatas(vertexID1, vertexID2))
			{
				manager.DestroyEntity(triangle.entity);
			}

			manager.DestroyEntity(entity);
		}

		private void DeleteTriangle(Entity entity)
		{
			TriangleHandleData triangleHandle = manager.GetComponentData<TriangleHandleData>(entity);

			manager.DestroyEntity(triangleHandle.entity);
		}
	}
}