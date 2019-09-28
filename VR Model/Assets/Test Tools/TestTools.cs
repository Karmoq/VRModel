using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class TestTools : MonoBehaviour
{


	[MenuItem("Tools/Print ID of Selection")]
	public static void PrintIDOfObject()
	{
		if (Selection.activeObject != null)
		{
			Debug.Log(Selection.activeObject.GetInstanceID());
		}
	}
}
