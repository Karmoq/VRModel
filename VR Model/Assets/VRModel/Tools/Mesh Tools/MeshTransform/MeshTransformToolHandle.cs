using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core;
using KAR.VRModel.UI;
using Unity.Collections;

namespace KAR.VRModel.Tools.Meshes
{
	[RequireComponent(typeof(HandleModeSelector))]
	[RequireComponent(typeof(ToolHandleFalloff))]
	public class MeshTransformToolHandle : MeshToolHandle
	{
		protected MeshTransformAction currentAction;
		protected ToolHandleFalloff handleFalloff;

		protected List<FallOffPosition> fallOffPositions = new List<FallOffPosition>();

		protected class FallOffPosition
		{
			public VertexID vertexID;
			public Vector3 currentPosition;
			public float fallOffValue = 1;

			public FallOffPosition(VertexID vertexID, Vector3 originalPosition, float fallOffValue)
			{
				this.vertexID = vertexID;
				this.currentPosition = originalPosition;
				this.fallOffValue = fallOffValue;
			}
		}

		protected override void Start()
		{
			base.Start();
			if (handleFalloff == null) handleFalloff = GetComponent<ToolHandleFalloff>();
		}

		protected override void BeginAction()
		{
			selectedEntities = handleShape.GetEntitiesInCollider();

			fallOffPositions = GetFallOffPositions();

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


		#region Update Entities
		/// <summary>
		/// Indirectly moves entities by sending their positions to the vertexHandleSystem
		/// Called when active
		/// </summary>
		protected void MoveSelectedEntities()
		{
			List<VertexIDPosition> positions = new List<VertexIDPosition>();
			for (int i = 0; i < fallOffPositions.Count; i++)
			{
				var fallOffPos = fallOffPositions[i];

				fallOffPos.currentPosition = TransformPoint(fallOffPos.currentPosition, fallOffPos.fallOffValue);
				if (handleFalloff.updateFallOffWhileMoving)
				{
					fallOffPos.fallOffValue = handleFalloff.GetFallOffValue(fallOffPos.currentPosition, transform.position, handleShape.rigidbodyIndex, handleShape.GetMaxRange());
				}

				positions.Add(new VertexIDPosition(fallOffPos.vertexID, fallOffPos.currentPosition));
				MeshUpdateSystem.SetMeshesDirty(fallOffPos.vertexID.meshID);

				fallOffPositions[i] = fallOffPos;
			}
			World.Active.GetExistingSystem<VertexUpdateSystem>()?.SetVertexPositions(positions.ToArray());

			// if (Handles.mode == HandleMode.Vertices)
			// {
			// 	foreach (var entity in selectedEntities)
			// 	{
			// 		VertexHandleData data = manager.GetComponentData<VertexHandleData>(entity);

			// 		Vector3 point = TransformPoint(data.globalPosition);

			// 		positions.Add(new VertexIDPosition { vertexID = data.vertexID, globalPosition = point });
			// 		MeshUpdateSystem.SetMeshesDirty(data.meshID);
			// 	}
			// }
			// else if (Handles.mode == HandleMode.Edges)
			// {
			// 	foreach (var entity in selectedEntities)
			// 	{
			// 		EdgeHandleData data = manager.GetComponentData<EdgeHandleData>(entity);
			// 		Vector3 pointA = TransformPoint(data.positionA);
			// 		Vector3 pointB = TransformPoint(data.positionB);
			// 		positions.Add(new VertexIDPosition { vertexID = data.vertexIDA, globalPosition = pointA });
			// 		positions.Add(new VertexIDPosition { vertexID = data.vertexIDB, globalPosition = pointB });
			// 		MeshUpdateSystem.SetMeshesDirty(data.meshID);
			// 	}
			// }
			// else if (Handles.mode == HandleMode.Triangles)
			// {
			// 	foreach (var entity in selectedEntities)
			// 	{
			// 		TriangleHandleData data = manager.GetComponentData<TriangleHandleData>(entity);
			// 		Vector3 pointA = TransformPoint(data.positionA);
			// 		Vector3 pointB = TransformPoint(data.positionB);
			// 		Vector3 pointC = TransformPoint(data.positionC);
			// 		positions.Add(new VertexIDPosition { vertexID = data.vertexIDA, globalPosition = pointA });
			// 		positions.Add(new VertexIDPosition { vertexID = data.vertexIDB, globalPosition = pointB });
			// 		positions.Add(new VertexIDPosition { vertexID = data.vertexIDC, globalPosition = pointC });
			// 		MeshUpdateSystem.SetMeshesDirty(data.meshID);
			// 	}
			// }
		}

		private List<FallOffPosition> GetFallOffPositions()
		{
			List<FallOffPosition> result = new List<FallOffPosition>();

			if (Handles.mode == HandleMode.Vertices)
			{
				foreach (var entity in selectedEntities)
				{
					VertexHandleData data = manager.GetComponentData<VertexHandleData>(entity);

					float fallOff = handleFalloff.GetFallOffValue(data.globalPosition, transform.position, handleShape.rigidbodyIndex, handleShape.GetMaxRange());
					result.Add(new FallOffPosition(data.vertexID, data.globalPosition, fallOff));
				}
			}
			else if (Handles.mode == HandleMode.Edges)
			{
				foreach (var entity in selectedEntities)
				{
					EdgeHandleData data = manager.GetComponentData<EdgeHandleData>(entity);
					float fallOffA = handleFalloff.GetFallOffValue(data.positionA, transform.position, handleShape.rigidbodyIndex, handleShape.GetMaxRange());
					result.Add(new FallOffPosition(data.vertexIDA, data.positionA, fallOffA));

					float fallOffB = handleFalloff.GetFallOffValue(data.positionB, transform.position, handleShape.rigidbodyIndex, handleShape.GetMaxRange());
					result.Add(new FallOffPosition(data.vertexIDB, data.positionB, fallOffB));
				}
			}
			else if (Handles.mode == HandleMode.Triangles)
			{
				foreach (var entity in selectedEntities)
				{
					TriangleHandleData data = manager.GetComponentData<TriangleHandleData>(entity);
					float fallOffA = handleFalloff.GetFallOffValue(data.positionA, transform.position, handleShape.rigidbodyIndex, handleShape.GetMaxRange());
					result.Add(new FallOffPosition(data.vertexIDA, data.positionA, fallOffA));

					float fallOffB = handleFalloff.GetFallOffValue(data.positionB, transform.position, handleShape.rigidbodyIndex, handleShape.GetMaxRange());
					result.Add(new FallOffPosition(data.vertexIDB, data.positionB, fallOffB));

					float fallOffC = handleFalloff.GetFallOffValue(data.positionC, transform.position, handleShape.rigidbodyIndex, handleShape.GetMaxRange());
					result.Add(new FallOffPosition(data.vertexIDC, data.positionC, fallOffC));
				}
			}
			return result;
		}

		private Vector3 TransformPoint(Vector3 point, float falloffValue)
		{
			if (!lockPosition) point = MovePoint(point, (transform.position - lastFramePosition) * falloffValue);

			if (!lockRotation)
			{
				Quaternion deltaRotation = transform.rotation * (Quaternion.Inverse(lastFrameRotation));
				deltaRotation = Quaternion.Slerp(Quaternion.identity, deltaRotation, falloffValue);
				point = RotatePointAround(point, deltaRotation, transform.position);
			}
			if (!lockScale)
			{
				Vector3 deltaScale = Vector3.one * falloffValue;
				if (lastFrameScale.x > 0) deltaScale.x = transform.lossyScale.x / lastFrameScale.x;
				if (lastFrameScale.y > 0) deltaScale.y = transform.lossyScale.y / lastFrameScale.y;
				if (lastFrameScale.z > 0) deltaScale.z = transform.lossyScale.z / lastFrameScale.z;
				point = ScalePoint(point, deltaScale, transform.position);
			}
			return point;
		}

		private Vector3 MovePoint(Vector3 point, Vector3 delta)
		{
			return point + delta;
		}

		private Vector3 RotatePointAround(Vector3 point, Quaternion deltaRotation, Vector3 origin)
		{
			Vector3 deltaVector = point - origin; // Calculate a local Vector between the origin and the point

			deltaVector = deltaRotation * deltaVector;

			point = origin + deltaVector; // Replace the point with the newly rotated Vector
			return point;
		}

		private Vector3 ScalePoint(Vector3 point, Vector3 deltaScale, Vector3 origin)
		{
			Vector3 deltaVector = point - origin;
			deltaVector.x *= deltaScale.x;
			deltaVector.y *= deltaScale.y;
			deltaVector.z *= deltaScale.z;
			point = deltaVector + origin;
			return point;
		}

		// Called when inactive
		protected virtual void UpdateSelectStates()
		{
			var selected = new List<Entity>(selectedEntities);
			var entityQuery = manager.CreateEntityQuery(typeof(SelectableData));

			NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				if (selected.Contains(entity))
				{
					if (active)
					{
						manager.SetComponentData(entity, new SelectableData(SelectState.Selected));
					}
					else
					{
						manager.SetComponentData(entity, new SelectableData(SelectState.Hovered));
					}
					selected.Remove(entity); // Remove the entity to reduce iteration time
				}
				else
				{

					manager.SetComponentData(entity, new SelectableData(SelectState.None));
				}
			}
			entityArray.Dispose();
		}
		#endregion
	}
}
