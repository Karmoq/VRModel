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

		[SerializeField] protected List<Entity> selectedEntities = new List<Entity>();

		protected override void Awake()
		{
			base.Awake();
			if (handleFalloff == null) handleFalloff = GetComponent<ToolHandleFalloff>();
		}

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
			selectedEntities = handleShape.GetCurrentEntities();

			falloffPositions = handleFalloff.CalculateFalloffPositions(selectedEntities);

			actionFactory.AddPrePosition(GetPositions(selectedEntities));
		}

		protected override void EndAction()
		{
			actionFactory.AddPostPosition(GetPositions(selectedEntities));
			actionFactory.SendToHistory(); // Automagically searches for the models and adds new actions to their histories


			selectedEntities.Clear();
		}

		protected virtual void OnEntitiesEnter(List<Entity> entities)
		{
			if (active)
			{
				actionFactory.AddPrePosition(GetPositions(entities));
			}
		}

		protected virtual void OnEntitiesExit(List<Entity> entities)
		{
			if (active)
			{
				actionFactory.AddPostPosition(GetPositions(entities));
			}
			foreach (var entity in entities)
			{
				manager.SetComponentData(entity, new SelectableData(SelectableData.defaultColor));
			}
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
				falloffPositions = handleFalloff.CalculateFalloffPositions(handleShape.GetCurrentEntities());
				UpdateSelectableColors();
			}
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
				UpdateSelectableColors();
			}

			List<VertexIDPosition> positions = new List<VertexIDPosition>();
			for (int i = 0; i < falloffPositions.Count; i++)
			{
				var falloffPos = falloffPositions[i];

				falloffPos.currentPosition = TransformPoint(falloffPos.currentPosition, falloffPos.valueY);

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


		protected void UpdateSelectableColors()
		{
			Gradient gradient = VRModelConfig.singleton.falloffGradient;
			foreach (var entity in handleShape.GetCurrentEntities())
			{
				if (Handles.mode == HandleMode.Vertices)
				{
					var vertexHandle = manager.GetComponentData<VertexHandleData>(entity);

					foreach (var falloffPosition in falloffPositions)
					{
						if (falloffPosition.vertexID == vertexHandle.vertexID)
						{
							Color color = gradient.Evaluate(falloffPosition.valueY);
							manager.SetComponentData(entity, new SelectableData(color));
						}
					}
				}
				else if (Handles.mode == HandleMode.Edges)
				{
					var edgeHandle = manager.GetComponentData<EdgeHandleData>(entity);

					float falloffA = -1;
					float falloffB = -1;
					foreach (var falloffPosition in falloffPositions)
					{
						if (falloffA == -1 && falloffPosition.vertexID == edgeHandle.vertexIDA)
						{
							falloffA = falloffPosition.valueY;
						}
						else if (falloffB == -1 && falloffPosition.vertexID == edgeHandle.vertexIDB)
						{
							falloffB = falloffPosition.valueY;
						}
						if (falloffA != -1 && falloffB != -1) break;
					}

					float falloffCombined = (falloffA + falloffB) * 0.5f;
					Color color = gradient.Evaluate(falloffCombined);
					manager.SetComponentData(entity, new SelectableData(color));
				}
				else if (Handles.mode == HandleMode.Triangles)
				{
					var triangleHandle = manager.GetComponentData<TriangleHandleData>(entity);

					float falloffA = -1;
					float falloffB = -1;
					float falloffC = -1;
					foreach (var falloffPosition in falloffPositions)
					{
						if (falloffA == -1 && falloffPosition.vertexID == triangleHandle.vertexIDA)
						{
							falloffA = falloffPosition.valueY;
						}
						else if (falloffB == -1 && falloffPosition.vertexID == triangleHandle.vertexIDB)
						{
							falloffB = falloffPosition.valueY;
						}
						else if (falloffC == -1 && falloffPosition.vertexID == triangleHandle.vertexIDC)
						{
							falloffC = falloffPosition.valueY;
						}
						if (falloffA != -1 && falloffB != -1 && falloffC != -1) break;
					}

					float falloffCombined = (falloffA + falloffB + falloffC) / 3;
					Color color = gradient.Evaluate(falloffCombined);
					manager.SetComponentData(entity, new SelectableData(color));
				}
			}
		}

		#endregion
		public PerHandleFalloffCurveSetting GetFalloffSetting()
		{
			return meshTransformTool.falloff;
		}
	}
}
