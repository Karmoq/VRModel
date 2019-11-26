using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
#if UNITY_EDITOR
using UnityEditor;
#endif
using Valve.VR;

namespace KAR.VRModel.UI
{
	public class VRCanvas : VRUIElement
	{
		#region Follow Mode
		public FollowMode followMode; // The mode this canvas is in
		public SteamVR_Input_Sources followSource; // The headset in FollowMode.HMD or the tracker in FollowMode.Tracker
		public enum FollowMode
		{
			HMD, // The menu aligns to the position of the player headset, but stays at a certain height
			Static, // The menu is static in the world
			Tracker // The menu is bound to a tracker
		}
		#endregion

		private void OnEnable()
		{
			VRUI.onToggleVisiblity += OnToggleUI;
		}
		private void OnDisable()
		{
			VRUI.onToggleVisiblity -= OnToggleUI;
		}

		#region Update
		private void Update()
		{
			switch (followMode)
			{
				case FollowMode.HMD:
					UpdateHMDMode();
					break;
				case FollowMode.Tracker:
					UpdateTrackerMode();
					break;
				default:
					break;
			}
		}

		public float maxAngle = 30;
		private void UpdateHMDMode()
		{
			VRCameraController cameraController = VRCameraController.singleton;

			Vector3 position = transform.position;

			position.x = cameraController.transform.position.x;
			position.z = cameraController.transform.position.z;
			position.y = cameraController.transform.position.y;

			transform.position = position;
		}

		private void UpdateTrackerMode()
		{

		}
		#endregion


		private void OnToggleUI(bool visible)
		{
			foreach (var child in transform.GetComponentsInChildren<Transform>(true))
			{
				if (child != transform) child.gameObject.SetActive(visible);
			}

			if (visible)
			{
				Vector3 rotation = transform.eulerAngles;
				rotation.y = VRCameraController.singleton.transform.eulerAngles.y;
				transform.eulerAngles = rotation;
			}
		}

		#region [Editor]
#if UNITY_EDITOR
		[CanEditMultipleObjects]
		[CustomEditor(typeof(VRCanvas))]
		public class VRCanvasEditor : Editor
		{
			VRCanvas instance = null;
			// public override void OnInspectorGUI()
			// {
			// 	instance = target as VRCanvas;

			// 	using (var check = new EditorGUI.ChangeCheckScope())
			// 	{
			// 		instance.followMode = (VRCanvas.FollowMode)EditorGUILayout.EnumPopup("Follow Mode", instance.followMode);
			// 	}
			// }

			public void OnSceneGUI()
			{
			}
		}
#endif
		#endregion
	}
}