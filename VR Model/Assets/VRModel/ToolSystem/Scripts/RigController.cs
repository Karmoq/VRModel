using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Tools;
using UnityEditor.SceneManagement;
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

		public float scale;

		public void FitToBounds(Bounds bounds)
		{
			Vector3 scale = bounds.size;
			float maxScale = Mathf.Max(scale.x, scale.y, scale.z);
			SetScale(maxScale);
			transform.position = bounds.center + (Vector3.down * 0.9f);
		}

		private void Start()
		{
			if (VRMController.singleton.mode == VRMController.Mode.PrefabMode)
			{
				Bounds bounds = new Bounds(Vector3.zero, Vector3.one * 2);
				GameObject prefab = PrefabModeController.singleton.prefabInstance;
				foreach (var meshRenderer in prefab.GetComponentsInChildren<MeshRenderer>())
				{
					bounds.Encapsulate(meshRenderer.bounds);
				}
				FitToBounds(bounds);
			}
			else if (VRMController.singleton.mode == VRMController.Mode.SceneMode)
			{
				transform.position = Vector3.up * 20;
				SetScale(10);
			}
		}

		public void SetScale(float scale)
		{
			this.scale = scale;
			transform.localScale = Vector3.one * scale;
			HandleRenderSystem.handleSizeMultiplier = scale;
		}
	}
}