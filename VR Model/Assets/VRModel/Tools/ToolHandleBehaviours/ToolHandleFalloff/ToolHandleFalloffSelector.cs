using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class ToolHandleFalloffSelector : MonoBehaviour
{
	public AnimationCurve falloffCurve;
	public string description;

	#region Components
	public TMPro.TMP_Text nameText;
	public UnityEngine.UI.Image image;
	#endregion

	[ContextMenu("Update")]
	public void Start()
	{
		nameText.text = $"{description}";
		name = $"Toolhandle Falloff Selector: {description}";
	}
}
