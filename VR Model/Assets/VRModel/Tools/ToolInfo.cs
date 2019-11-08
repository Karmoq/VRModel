using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace KAR.VRModel.Tools
{
	public abstract class ToolInfo : MonoBehaviour
	{
		public Canvas canvas;

		protected virtual void Awake()
		{
			canvas.worldCamera = Camera.main;
		}

		protected abstract void Update();
	}
}