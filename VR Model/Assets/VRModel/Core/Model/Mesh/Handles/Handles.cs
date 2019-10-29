using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif



namespace KAR.VRModel.Core.Meshes.Handles
{
	public class Handles
	{

		#region Mode
		public static HandleMode mode { private set; get; }
		public static Action<HandleMode> onChangeMode;

		public static void SetMode(HandleMode _mode)
		{
			mode = _mode;
			onChangeMode.Invoke(_mode);
		}

		/// <summary> Sets the mode to the next Mode </summary>
		public static void NextMode(int step = 1)
		{
			int modeIndex = (int)mode;
			modeIndex += step;

			int maxIndex = Enum.GetValues(typeof(HandleMode)).Length - 1;
			if (modeIndex > maxIndex) modeIndex = 0;
			if (modeIndex < 0) modeIndex = maxIndex;

			mode = (HandleMode)modeIndex;

			VRMControlPanel.window.Repaint();

			onChangeMode.Invoke(mode);
		}
		#endregion


		#region Editor
		public static void OnControlPanelGUI()
		{
			HandleMode handleMode = (HandleMode)EditorGUILayout.EnumPopup("Handle Mode", Handles.mode);
			if (handleMode != Handles.mode)
			{
				SetMode(handleMode);
			}
		}
		#endregion
	}


	public enum HandleMode
	{
		Vertices,
		Edges,
		Triangles
	}
}