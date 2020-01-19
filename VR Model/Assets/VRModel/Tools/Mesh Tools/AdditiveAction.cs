using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

		#region Apply Data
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
		#endregion
	}

	public class AdditiveActionFactory : ActionFactory<AdditiveAction>
	{
		private Dictionary<int, MeshState> preStates = new Dictionary<int, MeshState>(); // <MeshID, MeshState>
		private Dictionary<int, MeshState> postStates = new Dictionary<int, MeshState>(); // <MeshID, MeshState>

		#region Set States
		public void SetPreState(int meshID)
		{
			if (!preStates.ContainsKey(meshID))
			{
				var state = new MeshState();
				state.Read(meshID);
				preStates.Add(meshID, state);
				hasData = true;
			}
		}
		public void SetPreStates(HashSet<int> meshIDs)
		{
			foreach (var meshID in meshIDs)
			{
				if (!preStates.ContainsKey(meshID))
				{
					var state = new MeshState();
					state.Read(meshID);
					preStates.Add(meshID, state);
					hasData = true;
				}
			}
		}

		public void SetPostStates(HashSet<int> meshIDs)
		{
			foreach (var meshID in meshIDs)
			{
				if (!postStates.ContainsKey(meshID))
				{
					var state = new MeshState();
					state.Read(meshID);
					postStates.Add(meshID, state);
					hasData = true;
				}
			}
		}

		public void SetPostState(int meshID)
		{
			if (!postStates.ContainsKey(meshID))
			{
				var state = new MeshState();
				state.Read(meshID);
				postStates.Add(meshID, state);
				hasData = true;
			}
		}

		#endregion
		public override void SendToHistory()
		{
			if (hasData)
			{
				Dictionary<int, AdditiveAction> actions = new Dictionary<int, AdditiveAction>(); // <meshID, action>

				foreach (var state in preStates)
				{
					int meshID = state.Key;
					if (!actions.ContainsKey(meshID))
					{
						actions.Add(meshID, AdditiveAction.CreateInstance<AdditiveAction>());
					}
					actions[meshID].preState = state.Value;
				}

				foreach (var state in postStates)
				{
					int meshID = state.Key;
					if (!actions.ContainsKey(meshID))
					{
						Debug.LogWarning($"Found a postState that does not have any preStates! MeshID: {meshID}");
						actions.Add(meshID, AdditiveAction.CreateInstance<AdditiveAction>());
					}
					actions[meshID].postState = state.Value;
				}

				foreach (var entry in actions)
				{
					var model = WorkspaceController.GetModel(entry.Key);
					if (model != null)
					{
						entry.Value.name = $"Additive Action {model.history.mainStream.currentIndex + 1}";
						model.history.mainStream.AddAction(entry.Value);
					}
					else
					{
						Debug.Log($"Model with meshID {entry.Key} not found!");
					}
				}
				History.AddToGlobalHistory(actions.Values.ToArray());
			}
			preStates.Clear();
			postStates.Clear();
			hasData = false;
		}
	}
}