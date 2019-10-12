using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


namespace KAR.VRModel.Tools
{
	public class MoveVertexInfo : ToolInfo
	{
		public TMP_Text text;

		public MoveVertex tool;


		private void Awake()
		{
			canvas.worldCamera = Camera.main;
		}
		public void Update()
		{
			text.text = "Vertices: " + tool.vertexEntities.Count;
		}
	}
}