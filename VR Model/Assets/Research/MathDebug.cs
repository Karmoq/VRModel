using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;



#if UNITY_EDITOR
using UnityEditor;
public class Calculator : EditorWindow
{
	#region Singleton
	private static Calculator _singleton;
	public static Calculator singleton
	{
		get
		{
			if (_singleton == null) _singleton = GetWindow<Calculator>();
			return _singleton;
		}
	}
	#endregion

	[MenuItem("Tools/Calculator")]
	public static void Open()
	{
		singleton.Show();
	}

	private void OnFocus()
	{
		SceneView.duringSceneGui -= this.OnSceneGUI;
		SceneView.duringSceneGui += this.OnSceneGUI;
	}
	private void OnDestroy()
	{
		SceneView.duringSceneGui -= this.OnSceneGUI;
	}

	private void OnGUI()
	{
		DrawVectorMenu();
	}

	private void OnSceneGUI(SceneView sceneView)
	{
		Handles.BeginGUI();
		DrawVectorScene();
		Handles.EndGUI();
	}


	#region Vector
	public Vector3 vectorA;
	public Vector3 vectorB;
	private void DrawVectorMenu()
	{
		vectorA = EditorGUILayout.Vector3Field("Vector A", vectorA);
		vectorB = EditorGUILayout.Vector3Field("Vector B", vectorB);


		DrawDotProduct();
		DrawAngle();
	}


	private void DrawDotProduct()
	{
		using (new EditorGUILayout.HorizontalScope())
		{
			GUILayout.Label("Dot Product");
			GUILayout.Label("" + Vector3.Dot(vectorA.normalized, vectorB.normalized));
		}
	}

	private void DrawAngle()
	{
		using (new EditorGUILayout.HorizontalScope())
		{
			GUILayout.Label("Angle");
			GUILayout.Label("" + Vector3.Angle(vectorA.normalized, vectorB.normalized) + "°");
		}
	}

	private void DrawVectorScene()
	{
		Handles.color = Color.red;
		vectorA = Handles.PositionHandle(vectorA, Quaternion.identity);
		Handles.DrawLine(Vector3.zero, vectorA);
		Handles.color = Color.blue;
		Handles.DrawLine(Vector3.zero, vectorB);

		Handles.RadiusHandle(Quaternion.identity, Vector3.zero, 5);
	}
	#endregion
}
#endif