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
		protected EntityManager manager => World.DefaultGameObjectInjectionWorld?.EntityManager;
		protected List<Entity> selectedEntities = new List<Entity>();
		protected MeshRenderer colliderRenderer;

		// This might be set in a toolHandleBehaviour later on
		public bool lockPosition = false;
		public bool lockRotation = false;
		public bool lockScale = false;

		protected virtual void Start()
		{
			if (handleShape == null) handleShape = GetComponent<ToolHandleShape>();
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