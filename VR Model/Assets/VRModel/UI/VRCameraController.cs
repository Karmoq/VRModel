using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VRCameraController : MonoBehaviour
{
	#region [Singleton]
	private static VRCameraController _singleton;
	public static VRCameraController singleton
	{
		get
		{
			if (_singleton == null) _singleton = FindObjectOfType<VRCameraController>();
			return _singleton;
		}
	}
	#endregion

	private void Awake()
	{
		_singleton = this;
	}
}
