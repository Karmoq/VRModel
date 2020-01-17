using System.Collections.Generic;
using UnityEngine;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Core.Meshes;
using Unity.Collections;
using static KAR.VRModel.Tools.ToolHandleFalloff;

namespace KAR.VRModel.Tools.Meshes
{
	[RequireComponent(typeof(HandleModeSelector))]
	[RequireComponent(typeof(ToolHandleFalloff))]
	public class MeshTransformToolHandle : MeshToolHandle, IFalloffSettingSource
	{
		public MeshTransformTool meshTransformTool => tool as MeshTransformTool;

		private MeshTransformActionFactory actionFactory = new MeshTransformActionFactory();

		protected ToolHandleFalloff handleFalloff;

		protected List<FallOffPosition> falloffPositions = new List<FallOffPosition>();

		protected override void Start()
		{
			base.Start();
			if (handleFalloff == null) handleFalloff = GetComponent<ToolHandleFalloff>();
		}

		protected override void BeginAction()
		{
			selectedEntities = handleShape.GetEntitiesInCollider();

			falloffPositions = handleFalloff.CalculateFalloffPositions(selectedEntities);

			actionFactory.AddPrePosition(GetPositions(selectedEntities));
		}

		protected override void EndAction()
		{
			actionFactory.AddPostPosition(GetPositions(selectedEntities));
			actionFactory.AddToHistory(); // Automaticall searches for the models and adds new actions to their histories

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
			if (handleFalloff.updateFallOffWhileMoving)
			{
				falloffPositions = handleFalloff.CalculateFalloffPositions(selectedEntities);
			}

			List<VertexIDPosition> positions = new List<VertexIDPosition>();
			for (int i = 0; i < falloffPositions.Count; i++)
			{
				var falloffPos = falloffPositions[i];

				falloffPos.currentPosition = TransformPoint(falloffPos.currentPosition, falloffPos.falloffValueY);

				positions.Add(new VertexIDPosition(falloffPos.vertexID, falloffPos.currentPosition));
				MeshUpdateSystem.SetMeshesDirty(falloffPos.vertexID.meshID);
			}
			World.DefaultGameObjectInjectionWorld.GetExistingSystem<VertexUpdateSystem>()?.SetVertexPositions(positions.ToArray());
		}

		#region Transform Points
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
		#endregion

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
		public PerHandleFalloffCurveSetting GetFalloffSetting()
		{
			return meshTransformTool.falloff;
		}
	}
}
