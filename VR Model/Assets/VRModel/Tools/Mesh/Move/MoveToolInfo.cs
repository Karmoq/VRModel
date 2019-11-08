using System.Text;
using KAR.VRModel.Core.Meshes.Handles;
using TMPro;
using UnityEngine;


namespace KAR.VRModel.Tools.Meshes
{
	public class MoveToolInfo : ToolInfo
	{
		public TMP_Text text;

		public MoveTool tool;


		protected override void Update()
		{
			string modeText = Handles.mode.ToString();

			text.text = modeText + ": " + tool.selectedEntities.Count;
		}
	}
}