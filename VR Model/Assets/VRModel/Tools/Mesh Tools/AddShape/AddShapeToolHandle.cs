using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core;
using KAR.VRModel.Core.Meshes;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.HistorySystem;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools.Meshes
{
	[RequireComponent(typeof(ToolHandleShape))]
	[RequireComponent(typeof(ToolScale))]
	public class AddShapeToolHandle : MeshToolHandle
	{
		private AddShapeTool addShapeTool => tool as AddShapeTool;

		private AdditiveActionFactory actionFactory = new AdditiveActionFactory();

		public static int currentMeshID;
		public static List<int> currentMeshIDs => SceneModeController.singleton?.GetLoadedModelControllers().Select(x => x.model.meshID).ToList();

		[SerializeField] public SteamVR_Action_Boolean previousMeshIDAction;
		[SerializeField] public SteamVR_Action_Boolean nextMeshIDAction;


		private Material highlightMaterial => addShapeTool.highlightMaterial;

		protected override void OnEnable()
		{
			base.OnEnable();
			previousMeshIDAction.AddOnStateDownListener(OnPreviousMeshIDAction, inputSource);
			nextMeshIDAction.AddOnStateDownListener(OnNextMeshIDAction, inputSource);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			previousMeshIDAction.RemoveOnStateDownListener(OnPreviousMeshIDAction, inputSource);
			nextMeshIDAction.RemoveOnStateDownListener(OnNextMeshIDAction, inputSource);
		}

		#region Cycle Current MeshID
		private void OnNextMeshIDAction(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			CycleMeshID(1);
		}

		private void OnPreviousMeshIDAction(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource)
		{
			CycleMeshID(-1);
		}

		private void CycleMeshID(int delta)
		{
			int newIndex = currentMeshIDs.IndexOf(currentMeshID) + delta;
			if (newIndex >= currentMeshIDs.Count) newIndex = 0;
			else if (newIndex < 0) newIndex = currentMeshIDs.Count - 1;

			currentMeshID = currentMeshIDs[newIndex];
		}
		#endregion

		protected override void Update()
		{
			base.Update();

			// Draw Highlight
			ModelController modelController = SceneModeController.singleton.GetModelController(currentMeshID);
			if (modelController != null)
			{
				var matrix = Matrix4x4.TRS(modelController.transform.position, modelController.transform.rotation, modelController.transform.lossyScale);
				Graphics.DrawMesh(modelController.model.mesh, matrix, highlightMaterial, 0);
			}
		}

		protected override void BeginAction()
		{

			ModelController modelController = SceneModeController.singleton.GetModelController(currentMeshID);
			if (modelController != null)
			{
				actionFactory.SetPreState(currentMeshID);
				AddShape(modelController);
				actionFactory.SetPostState(currentMeshID);
				actionFactory.SendToHistory();
			}
		}

		protected override void EndAction()
		{
		}


		private void AddShape(ModelController modelController)
		{
			Mesh mesh = handleShape.colliderMesh;

			Primitives.Primitive primitive = ToolHandleShape.GetPrimitive(handleShape.type);
			if (primitive != null && modelController != null)
			{
				Model model = primitive.model;

				ConversionData conversionData = AddVertices(model, modelController);
				AddEdges(model, modelController, conversionData);
				AddTriangles(model, modelController, conversionData);

				MeshUpdateSystem.SetMeshesDirty(currentMeshID);
				HandleRenderSystem.RefreshHandleColors();
			}
		}

		/// <summary> Creates vertices and replaces the indices. Returns the old-new pairs of indices </summary>
		private ConversionData AddVertices(Model model, ModelController modelController)
		{
			ConversionData conversionData = new ConversionData();

			int minIndex = modelController.GetMeshController().mesh.vertexCount;

			for (int i = 0; i < model.vertices.Count; i++)
			{
				var vertex = model.vertices[i];

				int[] vertexIndices = vertex.addresses.Select(x => x.vertexIndex).ToArray();
				// Replace the indices
				for (int j = 0; j < vertexIndices.Length; j++)
				{
					int index = (int)vertexIndices[j];
					conversionData.indexPairs.Add(index, index + minIndex);
					vertexIndices[j] = index + minIndex;
				}

				Vector3 globalPosition = vertex.vertexHandleData.globalPosition;
				globalPosition = transform.localToWorldMatrix.MultiplyPoint(globalPosition);
				var newVertexHandle = VertexHandleManager.Create(globalPosition, modelController.model.meshID, vertexIndices);

				conversionData.vertexHandleDict.Add(vertex.vertexHandleData.vertexID, newVertexHandle);
			}
			return conversionData;
		}

		private void AddEdges(Model model, ModelController modelController, ConversionData conversionData)
		{
			foreach (var edge in model.edges)
			{
				VertexHandleData vertexHandleA;
				VertexHandleData vertexHandleB;
				if (conversionData.vertexHandleDict.TryGetValue(edge.vertexIDA, out vertexHandleA)
				&& conversionData.vertexHandleDict.TryGetValue(edge.vertexIDB, out vertexHandleB))
				{
					var newEdgeHandle = EdgeHandleManager.Create(vertexHandleA, vertexHandleB);

				}
				else { Debug.LogWarning($"Could not find correct vertexhandles for edge {edge}!"); }
			}
		}

		private void AddTriangles(Model model, ModelController modelController, ConversionData conversionData)
		{
			foreach (var triangle in model.triangles)
			{
				VertexHandleData vertexHandleA;
				VertexHandleData vertexHandleB;
				VertexHandleData vertexHandleC;
				if (conversionData.vertexHandleDict.TryGetValue(triangle.vertexIDA, out vertexHandleA)
				&& conversionData.vertexHandleDict.TryGetValue(triangle.vertexIDB, out vertexHandleB)
				&& conversionData.vertexHandleDict.TryGetValue(triangle.vertexIDC, out vertexHandleC))
				{
					var newTriangleHandle = TriangleHandleManager.Create(vertexHandleA, vertexHandleB, vertexHandleC);
				}
				else { Debug.LogWarning($"Could not find correct vertexhandles for triangle {triangle}!"); }
			}
		}

		private class ConversionData
		{
			public Dictionary<int, int> indexPairs = new Dictionary<int, int>();
			public Dictionary<VertexID, VertexHandleData> vertexHandleDict = new Dictionary<VertexID, VertexHandleData>(); //<old vertexID, new vertexhandle>
		}
	}
}