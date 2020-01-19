using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using Unity.Physics.Extensions;
using Unity.Physics.Systems;
using Unity.Transforms;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshCutToolHandle : MeshToolHandle
	{
		private MeshCutTool _meshCutTool;
		public MeshCutTool meshCutTool
		{
			get
			{
				if (_meshCutTool == null) _meshCutTool = tool as MeshCutTool;
				return _meshCutTool;
			}
		}

		public AdditiveActionFactory actionFactory = new AdditiveActionFactory();

		protected int rigidbodyIndex => handleShape.rigidbodyIndex;

		private static Mesh previewMesh;
		private static Material previewMaterial;
		public List<EdgecastHit> edgecastHits = new List<EdgecastHit>();

		#region Action
		protected AdditiveAction currentAction;
		public HashSet<int> currentMeshIDs = new HashSet<int>();
		protected override void BeginAction()
		{
			currentMeshIDs = GetMeshIDs(edgecastHits);

			actionFactory.SetPreStates(currentMeshIDs);

			MeshCutTool.Cut(rigidbodyIndex);
		}

		protected override void EndAction()
		{
			actionFactory.SetPostStates(currentMeshIDs);
			actionFactory.SendToHistory();
		}
		#endregion

		protected override void Start()
		{
			base.Start();
			handleShape.SetName("MeshCutToolHandle Entity");
		}

		protected override void Update()
		{
			edgecastHits = MeshCutTool.GetCutPoints(rigidbodyIndex);
			DrawPreview(edgecastHits);
		}

		protected static void DrawPreview(List<EdgecastHit> edgecastHits)
		{
			if (previewMesh == null) previewMesh = Primitives.IcoSphere;
			if (previewMaterial == null) previewMaterial = Resources.Load<Material>("MeshCut Handle");

			List<Matrix4x4> matrices = new List<Matrix4x4>();
			foreach (var hit in edgecastHits)
			{
				Vector3 scale = Vector3.one * VRModelConfig.singleton.vertexHandleSize * HandleRenderSystem.handleSizeMultiplier;
				matrices.Add(Matrix4x4.TRS(hit.hitInfo.Position, Quaternion.identity, scale));
			}

			for (int i = 0; i < matrices.Count; i += 1023)
			{
				int count = Mathf.Min(1023, matrices.Count - i);
				var tempMatrices = matrices.GetRange(i, count);
				Graphics.DrawMeshInstanced(previewMesh, 0, previewMaterial, tempMatrices);
			}
		}

		protected static void DrawPreview(Dictionary<Entity, EdgecastHit> edgecastHits)
		{
			if (previewMesh == null) previewMesh = Resources.Load<Mesh>("VertexHandleMesh");
			if (previewMaterial == null) previewMaterial = Resources.Load<Material>("MeshCut Handle");

			List<Matrix4x4> matrices = new List<Matrix4x4>();
			foreach (var hit in edgecastHits.Values)
			{
				matrices.Add(Matrix4x4.TRS(hit.hitInfo.Position, Quaternion.identity, Vector3.one * HandleRenderSystem.handleSizeMultiplier * VRModelConfig.singleton.vertexHandleSize));
			}

			for (int i = 0; i < matrices.Count; i += 1023)
			{
				int count = Mathf.Min(1023, matrices.Count - i);
				Graphics.DrawMeshInstanced(previewMesh, 0, previewMaterial, matrices.GetRange(i, count));
			}
		}

		protected static HashSet<int> GetMeshIDs(List<EdgecastHit> edgeCastHits)
		{
			HashSet<int> result = new HashSet<int>();
			foreach (var hit in edgeCastHits)
			{
				result.Add(hit.edgeHandle.meshID);
			}
			return result;
		}
	}
}