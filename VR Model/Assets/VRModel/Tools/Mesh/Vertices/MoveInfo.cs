using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


namespace KAR.VRModel.Tools
{
	public class MoveInfo : ToolInfo
	{
		public TMP_Text text;

		public Move tool;


		private void Awake()
		{
			canvas.worldCamera = Camera.main;
		}
		public void Update()
		{
			text.text = "Vertices: " + tool.selectedEntities.Count;
		}
	}
}