using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KAR.VRModel.UI;

namespace KAR.VRModel.Tools
{
	[RequireComponent(typeof(Collider), typeof(MeshFilter), typeof(MeshRenderer))]
	public class ToolSelector : MonoBehaviour
	{
		public Tool tool;


		#region ToolInfo
		public TMPro.TMP_Text nameText;
		#endregion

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