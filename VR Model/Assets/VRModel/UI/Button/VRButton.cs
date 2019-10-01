using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class VRButton : MonoBehaviour
{



	public UnityEvent onPress;

	private void Update()
	{

	}

	private void OnTriggerEnter(Collider other)
	{
		VRUIActuator actuator = other.GetComponent<VRUIActuator>();
		if (actuator == null) return;
		if (actuator.enabled)
		{
			onPress.Invoke();
		}
	}

	private void OnTriggerExit(Collider other)
	{

	}
}
