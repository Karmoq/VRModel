using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using KAR.VRModel.Tools;
using UnityEngine;
using Valve.VR;

namespace KAR.VRModel.Tools
{
	public class RigController : MonoBehaviour
	{

		#region [Singleton]
		private static RigController _singleton;
		public static RigController singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<RigController>();
				return _singleton;
			}
		}
		#endregion

		public VRToolController leftController;
		public VRToolController rightController;

		public void FitToBounds(Bounds bounds)
		{
			Vector3 scale = bounds.size;
			float maxScale = Mathf.Max(scale.x, scale.y, scale.z);
			transform.localScale *= maxScale;

			transform.position = bounds.center + (Vector3.down * 0.9f);
		}

		private void Start()
		{
			if (VRMPrefabModeController.singleton != null)
			{
				Bounds bounds = VRMPrefabModeController.singleton.modelController.GetBounds();
				RigController.singleton.FitToBounds(bounds);
			}
		}
	}
}