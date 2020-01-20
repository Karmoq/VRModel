using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.VRModel.HistorySystem
{
	public class MeshTransformAction : Action
	{
		public List<VertexAddressPosition> prePositions = new List<VertexAddressPosition>();
		public List<VertexAddressPosition> postPositions = new List<VertexAddressPosition>();

		public override void Do()
		{
			ApplyPositions(postPositions);
		}

		public override void Undo()
		{
			ApplyPositions(prePositions);
		}

		private void ApplyPositions(List<VertexAddressPosition> vertexPositions)
		{
			List<VertexIDPosition> vertexIDPositions = new List<VertexIDPosition>();
			foreach (var vertexPosition in vertexPositions)
			{
				VertexID vertexID = VertexUpdateSystem.GetVertexDataFromVertexAddress(vertexPosition.address).vertexID;
				vertexIDPositions.Add(new VertexIDPosition { vertexID = vertexID, globalPosition = vertexPosition.position });
			}
			World.DefaultGameObjectInjectionWorld.GetExistingSystem<VertexUpdateSystem>()?.SetVertexPositions(vertexIDPositions.ToArray());
		}
	}

	public class MeshTransformActionFactory : ActionFactory<MeshTransformAction>
	{
		public List<VertexAddressPosition> prePositions = new List<VertexAddressPosition>();
		public List<VertexAddressPosition> postPositions = new List<VertexAddressPosition>();

		public void AddPrePosition(List<VertexAddressPosition> positions)
		{
			prePositions.AddRange(positions);
			if (positions.Count > 0) hasData = true;
		}
		public void AddPrePosition(params VertexAddressPosition[] positions)
		{
			prePositions.AddRange(positions);
			if (positions.Length > 0) hasData = true;
		}

		public void AddPostPosition(List<VertexAddressPosition> positions)
		{
			postPositions.AddRange(positions);
			if (positions.Count > 0) hasData = true;
		}
		public void AddPostPosition(params VertexAddressPosition[] positions)
		{
			postPositions.AddRange(positions);
			if (positions.Length > 0) hasData = true;
		}

		public override void SendToHistory()
		{
			if (hasData)
			{
				Dictionary<int, MeshTransformAction> actions = new Dictionary<int, MeshTransformAction>();
				foreach (var position in prePositions)
				{
					int meshID = position.address.meshID;

					if (!actions.ContainsKey(meshID))
					{
						actions.Add(meshID, MeshTransformAction.CreateInstance<MeshTransformAction>());
					}
					actions[meshID].prePositions.Add(position);
				}

				foreach (var position in postPositions)
				{
					int meshID = position.address.meshID;

					if (!actions.ContainsKey(meshID))
					{
						Debug.LogWarning($"Found a postState that does not have any preStates! MeshID: {meshID}");
						actions.Add(meshID, MeshTransformAction.CreateInstance<MeshTransformAction>());
					}
					actions[meshID].postPositions.Add(position);
				}

				List<Model> models = WorkspaceController.GetAllModels();
				foreach (var entry in actions)
				{
					var model = WorkspaceController.GetModel(entry.Key);
					if (model != null)
					{
						entry.Value.name = $"MeshTransform Action {model.history.mainStream.currentIndex + 1}";
						model.history.mainStream.AddAction(entry.Value);
					}
				}
				hasData = false;

				History.AddToGlobalHistory(actions.Values.ToArray());
			}
			prePositions.Clear();
			postPositions.Clear();
			hasData = false;
		}
	}

	[System.Serializable]
	public struct VertexAddressPosition
	{
		public VertexAddress address;
		public Vector3 position;

		public VertexAddressPosition(VertexAddress address, float3 globalPosition)
		{
			this.address = address;
			this.position = globalPosition;
		}
	}
}