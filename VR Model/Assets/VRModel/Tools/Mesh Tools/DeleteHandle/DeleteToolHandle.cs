using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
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
		private HashSet<int> editedMeshIDs = new HashSet<int>();


		protected override void OnEnable()
		{
			base.OnEnable();
			handleShape.onEntitiesEnter += OnEntitiesEnter;
			handleShape.onEntitiesExit += OnEntitiesExit;
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			handleShape.onEntitiesEnter -= OnEntitiesEnter;
			handleShape.onEntitiesExit -= OnEntitiesExit;
		}

		protected override void BeginAction()
		{
			var selectedEntities = handleShape.GetCurrentEntities();
			actionFactory.SetPreStates(GetMeshIDsFromEntities(selectedEntities));


			Delete(selectedEntities);
		}

		protected override void EndAction()
		{
			actionFactory.SetPostStates(editedMeshIDs);


			actionFactory.SendToHistory();
			editedMeshIDs.Clear();
		}

		private void OnEntitiesEnter(List<Entity> entities)
		{
			if (active)
			{
				foreach (var meshID in GetMeshIDsFromEntities(entities))
				{
					actionFactory.SetPreState(meshID);
					editedMeshIDs.Add(meshID);
				}
				Delete(entities);
			}
			else
			{
				foreach (var entity in entities)
				{
					if (manager.HasComponent<SelectableData>(entity))
					{
						manager.SetComponentData<SelectableData>(entity, new SelectableData(deleteTool.hoverColor));
					}
				}
			}
		}

		private void OnEntitiesExit(List<Entity> entities)
		{
			foreach (var entity in entities)
			{
				if (manager.HasComponent<SelectableData>(entity))
				{
					manager.SetComponentData<SelectableData>(entity, new SelectableData(SelectableData.defaultColor));
				}
			}
		}

		#region Delete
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

			// This is not enough, we need to update all triangles that have indices after this vertex, since the indices of the vertices get updated.

			manager.DestroyEntity(entity);

			MeshUpdateSystem.SetMeshesDirty(vertexHandle.meshID);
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

			MeshUpdateSystem.SetMeshesDirty(edgeHandle.meshID);
		}

		private void DeleteTriangle(Entity entity)
		{
			TriangleHandleData triangleHandle = manager.GetComponentData<TriangleHandleData>(entity);

			manager.DestroyEntity(triangleHandle.entity);

			MeshUpdateSystem.SetMeshesDirty(triangleHandle.meshID);
		}
		#endregion

	}
}