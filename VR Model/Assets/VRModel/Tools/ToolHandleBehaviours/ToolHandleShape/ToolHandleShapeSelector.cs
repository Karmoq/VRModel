using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.Tools
{
	[RequireComponent(typeof(Collider), typeof(Rigidbody))]
	public class ToolHandleShapeSelector : MonoBehaviour
	{
		public ToolHandleShape.HandleShape shape;

		#region Components
		public TMPro.TMP_Text nameText;
		public MeshFilter meshFilter;
		#endregion

		public void Start()
		{
			nameText.text = $"ToolShape: {shape.ToString()}";
			name = nameText.text;

			meshFilter.mesh = ToolHandleShape.GetMeshFromHandleShape(shape);
		}

		public void Update()
		{
			meshFilter.transform.Rotate(Vector3.up, 5 * Time.deltaTime);
		}
	}
}