using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.HistorySystem
{
	public class AdditiveAction : Action
	{
		public MeshState preState;
		public MeshState postState;

		public List<MeshState> preStates = new List<MeshState>(); // The state from before the action
		public List<MeshState> postStates = new List<MeshState>(); // The state after applying the action

		public override void Do()
		{
			postState.Apply();
		}

		public override void Undo()
		{
			preState.Apply();
		}
	}

	[System.Serializable]
	public class MeshState
	{
		public int meshID = -1;
		public List<VertexHandleWithAddresses> vertices = new List<VertexHandleWithAddresses>();
		public List<EdgeHandleData> edges = new List<EdgeHandleData>();
		public List<TriangleHandleData> triangles = new List<TriangleHandleData>();

		public void Read(int meshID)
		{
			this.meshID = meshID;

			vertices = VertexHandleManager.GetAllVertexHandlesWithAddresses(meshID);
			edges = EdgeHandleManager.GetAllEdgeHandles(meshID);
			triangles = TriangleHandleManager.GetAllTriangleHandles(meshID);
		}

		public void Apply()
		{
			if (meshID == -1) return;

			ApplyVertices();
			ApplyEdges();
			ApplyTriangles();


			MeshUpdateSystem.SetMeshesDirty(meshID);
			VertexHandleUpdateSystem.RefreshAll();
			EdgeHandleUpdateSystem.RefreshAll();
			TriangleHandleUpdateSystem.RefreshAll();
		}

		private void ApplyVertices()
		{
			var existingVertices = VertexHandleManager.GetAllVertexHandlesWithAddresses(meshID);

			EntityManager manager = World.DefaultGameObjectInjectionWorld.EntityManager;

			#region Synchronize the entity counts
			int deltaCount = existingVertices.Count - vertices.Count;
			if (deltaCount > 0) // Destroy unneeded vertices
			{
				for (int i = existingVertices.Count - 1; i > vertices.Count - 1; i--)
				{
					manager.DestroyEntity(existingVertices[i].vertexHandleData.entity);
					existingVertices.RemoveAt(i);
				}
			}
			else if (deltaCount < 0) // Create needed vertices
			{
				existingVertices.AddRange(VertexHandleManager.CreateEmpty(-deltaCount, meshID));
			}
			#endregion

			// Overwrite the entities
			for (int i = 0; i < vertices.Count; i++)
			{
				Entity entity = existingVertices[i].vertexHandleData.entity; // Get the entity we want to apply to
				VertexHandleData vertexHandle = vertices[i].vertexHandleData; // Get the vertexHandle data that we want to overwrite with

				vertexHandle.entity = entity;
				vertexHandle.dirty = true;
				manager.SetComponentData(entity, vertexHandle);

				var buffer = manager.GetBuffer<VertexAddressBufferElement>(entity);
				buffer.Clear();
				foreach (var address in vertices[i].addresses)
				{
					buffer.Add(address);
				}
			}
		}

		private void ApplyEdges()
		{
			var existingEdges = EdgeHandleManager.GetAllEdgeHandles(meshID);

			EntityManager manager = World.DefaultGameObjectInjectionWorld.EntityManager;

			#region Synchronize the entity counts
			int deltaCount = existingEdges.Count - edges.Count;
			if (deltaCount > 0) // Destroy unneeded edges
			{
				for (int i = existingEdges.Count - 1; i > edges.Count - 1; i--)
				{
					manager.DestroyEntity(existingEdges[i].entity);
					existingEdges.RemoveAt(i);
				}
			}
			else if (deltaCount < 0) // Create needed vertices
			{
				existingEdges.AddRange(EdgeHandleManager.CreateEmpty(-deltaCount, meshID));
			}
			#endregion

			// Overwrite the entities
			for (int i = 0; i < edges.Count; i++)
			{
				Entity entity = existingEdges[i].entity; // Get the entity we want to apply to
				EdgeHandleData edgeHandle = edges[i]; // Get the vertexHandle data that we want to overwrite with

				edgeHandle.entity = entity;
				edgeHandle.dirty = true;
				manager.SetComponentData(entity, edgeHandle);
			}
		}

		private void ApplyTriangles()
		{
			var existingTriangles = TriangleHandleManager.GetAllTriangleHandles(meshID);

			EntityManager manager = World.DefaultGameObjectInjectionWorld.EntityManager;

			#region Synchronize the entity counts
			int deltaCount = existingTriangles.Count - triangles.Count;
			if (deltaCount > 0) // Destroy unneeded edges
			{
				for (int i = existingTriangles.Count - 1; i > triangles.Count - 1; i--)
				{
					manager.DestroyEntity(existingTriangles[i].entity);
					existingTriangles.RemoveAt(i);
				}
			}
			else if (deltaCount < 0) // Create needed vertices
			{
				existingTriangles.AddRange(TriangleHandleManager.CreateEmpty(-deltaCount, meshID));
			}
			#endregion

			// Overwrite the entities
			for (int i = 0; i < triangles.Count; i++)
			{
				Entity entity = existingTriangles[i].entity; // Get the entity we want to apply to
				TriangleHandleData triangleHandle = triangles[i]; // Get the vertexHandle data that we want to overwrite with

				triangleHandle.entity = entity; // Overwrite the entity with the currently active entity
				triangleHandle.indicesDirty = true;
				triangleHandle.positionsDirty = true;
				manager.SetComponentData(entity, triangleHandle);
			}
		}
	}

	public class AdditiveActionFactory : ActionFactory<AdditiveAction>
	{
		private List<MeshState> preStates = new List<MeshState>();
		private List<MeshState> postStates = new List<MeshState>();

		public void SetPreStates(HashSet<int> meshIDs)
		{
			foreach (var meshID in meshIDs)
			{
				var state = new MeshState();
				state.Read(meshID);
				preStates.Add(state);
				hasData = true;
			}
		}

		public void SetPostStates(HashSet<int> meshIDs)
		{
			foreach (var meshID in meshIDs)
			{
				var state = new MeshState();
				state.Read(meshID);
				postStates.Add(state);
				hasData = true;
			}
		}

		public override void AddToHistory()
		{
			if (hasData)
			{

				Dictionary<int, AdditiveAction> actions = new Dictionary<int, AdditiveAction>();

				foreach (var state in preStates)
				{
					int meshID = state.meshID;
					if (!actions.ContainsKey(meshID))
					{
						actions.Add(meshID, AdditiveAction.CreateInstance<AdditiveAction>());
					}
					actions[meshID].preState = state;
				}

				foreach (var state in postStates)
				{
					int meshID = state.meshID;
					if (!actions.ContainsKey(meshID))
					{
						actions.Add(meshID, AdditiveAction.CreateInstance<AdditiveAction>());
					}
					actions[meshID].postState = state;
				}

				foreach (var entry in actions)
				{
					var model = WorkspaceController.GetModel(entry.Key);
					if (model != null)
					{
						model.history.mainStream.AddAction(entry.Value);
					}
				}
			}
			hasData = false;
		}
	}
}