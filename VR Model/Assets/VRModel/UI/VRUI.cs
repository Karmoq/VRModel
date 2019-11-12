using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace KAR.VRModel.UI
{
	public static class VRUI
	{
		public static bool visible { get; private set; }

		static VRUI()
		{
			visible = false;
		}


		public static void Toggle()
		{
			visible = !visible;
			onToggleVisiblity.Invoke(visible);
		}

		public delegate void OnToggleVisibility(bool newState);
		public static event OnToggleVisibility onToggleVisiblity;
	}
}