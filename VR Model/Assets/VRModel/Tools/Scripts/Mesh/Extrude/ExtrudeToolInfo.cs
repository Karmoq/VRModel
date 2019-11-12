using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using TMPro;
using UnityEngine;


namespace KAR.VRModel.Tools.Meshes
{
	public class ExtrudeToolInfo : ToolInfo
	{
		public TMP_Text text;

		public ExtrudeTool tool;
		protected override void Update()
		{
			string modeText = Handles.mode.ToString();

			// text.text = modeText + ": " + tool.selectedEntitiesLeft.Count;
		}
	}
}