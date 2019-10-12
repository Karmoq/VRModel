using System;
using System.Collections.Generic;
using KAR.VRModel.Core;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace KAR.VRModel.Core.Meshes.Vertices
{
	public class VertexController : MonoBehaviour
	{
		public VertexManager manager;
		public SubModelController subModel => manager.subModelController;
		public List<int> indices = new List<int>();
		private static float size => VRModelConfig.singleton.vertexControllerSize;

		private MeshRenderer meshRenderer;
		private new Collider collider;

		private void Awake()
		{
			meshRenderer = GetComponent<MeshRenderer>();
			collider = GetComponent<Collider>();
		}
		private void Start()
		{
			transform.localScale = Vector3.one * size;
		}

		private void Update()
		{
			transform.localScale = Vector3.one * size; // HACK: This is not performant
		}

		/// <summary> Used only for initialization etc. </summary>
		public virtual void SetGlobalPosition(Vector3 position)
		{
			transform.position = position;
		}

		[Button]
		public virtual void Move(Vector3 delta)
		{
			transform.localPosition += delta;
			subModel.OnVertexEdit(this);
		}

		[Button]
		public virtual void MoveTo(Vector3 position, bool local = true)
		{
			if (local)
			{
				transform.localPosition = position;
			}
			else
			{
				transform.position = position;
			}
			subModel.OnVertexEdit(this);
		}

		public virtual Vector3 GetLocalPosition()
		{
			return transform.localPosition;
		}


		#region Groups
		public void AddVertex(int vertexIndex)
		{
			indices.Add(vertexIndex);
		}
		#endregion
	}

	public class VertexEditEvent : UnityEvent<VertexController> { }
}