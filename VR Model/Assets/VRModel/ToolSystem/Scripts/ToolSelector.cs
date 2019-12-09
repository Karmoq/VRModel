using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KAR.VRModel.UI;

namespace KAR.VRModel.Tools
{
	[RequireComponent(typeof(Collider), typeof(MeshFilter), typeof(MeshRenderer))]
	[RequireComponent(typeof(Rigidbody))]
	public class ToolSelector : MonoBehaviour
	{
		public Tool tool;


		#region Components
		public TMPro.TMP_Text nameText;
		public MeshRenderer meshRenderer;
		#endregion

		private void Start()
		{
			if (meshRenderer != null && tool != null)
			{
				meshRenderer.material.color = tool.color.value;
			}
		}

		public void Update()
		{
			if (tool != null)
			{
				nameText.text = tool.name;
				transform.parent.name = "Tool Selector: " + tool.name;
			}
		}
	}
}