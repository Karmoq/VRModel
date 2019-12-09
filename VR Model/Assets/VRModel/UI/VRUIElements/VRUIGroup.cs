using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace KAR.VRModel.UI
{
	[ExecuteInEditMode]
	public class VRUIGroup : VRUIElement
	{
		public Mode mode;
		public float spacing;
		public enum Mode
		{
			Horizontal,
			Vertical,
			Grid
		}

		private void Update()
		{
			for (int i = 0; i < elements.Count; i++)
			{
				var element = elements[i];

				float pos = (float)i - (elements.Count * 0.5f) + 0.5f;
				pos *= spacing;

				if (mode == Mode.Horizontal)
				{
					element.transform.localPosition = new Vector3(pos, 0, 0);
				}
				else if (mode == Mode.Vertical)
				{
					element.transform.localPosition = new Vector3(0, pos, 0);
				}
			}
		}
	}
}