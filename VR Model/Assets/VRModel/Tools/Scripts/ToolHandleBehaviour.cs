using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools
{
	[RequireComponent(typeof(ToolHandle))]
	public abstract class ToolHandleBehaviour : MonoBehaviour
	{
		private ToolHandle _toolHandle;
		public ToolHandle toolHandle
		{
			get
			{
				if (_toolHandle == null)
				{
					_toolHandle = GetComponent<ToolHandle>();
				}
				return _toolHandle;
			}
		}

		protected VRToolController toolController => toolHandle.toolController;
		public SteamVR_Input_Sources inputSource => toolController.inputSource;

	}
}