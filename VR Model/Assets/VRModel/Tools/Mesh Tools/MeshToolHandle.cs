using System;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools.Meshes
{
	[RequireComponent(typeof(ToolScale))]
	[RequireComponent(typeof(ToolHandleShape))]
	public abstract class MeshToolHandle : ToolHandle<MeshTool>
	{
		private MeshTool _meshTool;
		public MeshTool meshTool
		{
			get
			{
				if (_meshTool == null) _meshTool = tool as MeshTool;
				return _meshTool;
			}
		}



		protected ToolHandleShape handleShape;

		protected EntityManager manager => World.Active?.EntityManager;
		protected List<Entity> selectedEntities = new List<Entity>();
		protected MeshRenderer colliderRenderer;



		// This might be set in a toolHandleBehaviour later on
		public bool lockPosition = false;
		public bool lockRotation = false;
		public bool lockScale = false;

		protected virtual void Start()
		{
			handleShape = GetComponent<ToolHandleShape>();
		}

		protected override void OnEnable()
		{
			base.OnEnable();

			if (colliderRenderer == null) colliderRenderer = GetComponent<MeshRenderer>();

			if (colliderRenderer != null)
			{
				Color color = tool.color;
				color.a = 0.5f;
				colliderRenderer.material.color = color;
			}

			VRModelConfig.singleton.GetConfig<ToolConfig>().undoButton.AddOnStateDownListener(Undo, inputSource);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			VRModelConfig.singleton.GetConfig<ToolConfig>().undoButton.RemoveOnStateDownListener(Undo, inputSource);
		}

		private void Undo(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			HistorySystem.History.Undo();
		}

		#region Update Entities
		/// <summary>
		/// Indirectly moves entities by sending their positions to the vertexHandleSystem
		/// Called when active
		/// </summary>
		protected void MoveSelectedEntities()
		{
			List<VertexIDPosition> positions = new List<VertexIDPosition>();
			if (Handles.mode == HandleMode.Vertices)
			{
				foreach (var entity in selectedEntities)
				{
					VertexHandleData data = manager.GetComponentData<VertexHandleData>(entity);
					Vector3 point = TransformPoint(data.globalPosition);
					positions.Add(new VertexIDPosition { vertexID = data.vertexID, globalPosition = point });
					MeshUpdateSystem.SetMeshesDirty(data.meshID);
				}
			}
			else if (Handles.mode == HandleMode.Edges)
			{
				foreach (var entity in selectedEntities)
				{
					EdgeHandleData data = manager.GetComponentData<EdgeHandleData>(entity);
					Vector3 pointA = TransformPoint(data.positionA);
					Vector3 pointB = TransformPoint(data.positionB);
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDA, globalPosition = pointA });
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDB, globalPosition = pointB });
					MeshUpdateSystem.SetMeshesDirty(data.meshID);
				}
			}
			else if (Handles.mode == HandleMode.Triangles)
			{
				foreach (var entity in selectedEntities)
				{
					TriangleHandleData data = manager.GetComponentData<TriangleHandleData>(entity);
					Vector3 pointA = TransformPoint(data.positionA);
					Vector3 pointB = TransformPoint(data.positionB);
					Vector3 pointC = TransformPoint(data.positionC);
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDA, globalPosition = pointA });
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDB, globalPosition = pointB });
					positions.Add(new VertexIDPosition { vertexID = data.vertexIDC, globalPosition = pointC });
					MeshUpdateSystem.SetMeshesDirty(data.meshID);
				}
			}

			World.Active.GetExistingSystem<VertexUpdateSystem>()?.SetVertexPositions(positions.ToArray());
		}

		private Vector3 TransformPoint(Vector3 point)
		{
			if (!lockPosition) point = MovePoint(point, transform.position - lastFramePosition);

			if (!lockRotation)
			{
				Quaternion deltaRotation = transform.rotation * (Quaternion.Inverse(lastFrameRotation));
				point = RotatePointAround(point, deltaRotation, transform.position);
			}
			if (!lockScale)
			{
				Vector3 deltaScale = Vector3.one;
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

		#region Utility
		public HashSet<int> GetMeshIDsFromEntities(List<Entity> entities)
		{
			HashSet<int> result = new HashSet<int>();
			foreach (var entity in entities)
			{
				if (manager.HasComponent<VertexHandleData>(entity))
				{
					var vertexHandle = manager.GetComponentData<VertexHandleData>(entity);
					result.Add(vertexHandle.meshID);
				}
				else if (manager.HasComponent<EdgeHandleData>(entity))
				{
					var edgeHandle = manager.GetComponentData<EdgeHandleData>(entity);
					result.Add(edgeHandle.meshID);
				}
				else if (manager.HasComponent<TriangleHandleData>(entity))
				{
					var triangleHandle = manager.GetComponentData<TriangleHandleData>(entity);
					result.Add(triangleHandle.meshID);
				}
			}
			return result;
		}
		#endregion
	}
}