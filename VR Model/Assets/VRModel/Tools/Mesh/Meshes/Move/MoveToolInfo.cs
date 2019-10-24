using TMPro;
using UnityEngine;


namespace KAR.VRModel.Tools
{
	public class MoveToolInfo : ToolInfo
	{
		public TMP_Text text;

		public MoveTool tool;


		private void Awake()
		{
			canvas.worldCamera = Camera.main;
		}

		public void Update()
		{
			string modeText = tool.mode.ToString();
			text.text = modeText + ": " + tool.selectedEntities.Count;
		}
	}
}