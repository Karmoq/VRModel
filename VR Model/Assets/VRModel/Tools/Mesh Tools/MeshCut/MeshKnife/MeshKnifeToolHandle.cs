using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Entities;
using UnityEngine;


namespace KAR.VRModel.Tools.Meshes
{
	public class MeshKnifeToolHandle : MeshCutToolHandle
	{
		private MeshKnifeTool _meshKnifeTool;
		public MeshKnifeTool meshKnifeTool
		{
			get
			{
				if (_meshKnifeTool == null) _meshKnifeTool = tool as MeshKnifeTool;
				return _meshKnifeTool;
			}
		}

		private Dictionary<Entity, EdgecastHit> edgecastHits = new Dictionary<Entity, EdgecastHit>();

		protected override void Update()
		{
			UpdatePhysicsEntity();
			if (active)
			{
				UpdateEdgecastHits();
				DrawPreview(edgecastHits);
			}
		}

		protected override void BeginAction()
		{
			edgecastHits.Clear();
		}

		protected override void EndAction()
		{
			MeshKnifeTool.Cut(edgecastHits.Values.ToList());
			edgecastHits.Clear();
		}


		protected void UpdateEdgecastHits()
		{
			var thisFrameHits = MeshCutTool.GetCutPoints(rigidbodyIndex);

			foreach (var hit in thisFrameHits)
			{
				if (!edgecastHits.ContainsKey(hit.edgeHandle.entity))
				{
					edgecastHits.Add(hit.edgeHandle.entity, hit);
				}
			}
		}
	}
}