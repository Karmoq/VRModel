using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.UI
{
	public class VRUIElement : MonoBehaviour
	{


		#region Child Elements
		[SerializeField] private List<VRUIElement> elements = new List<VRUIElement>();
		public void AddElement(VRUIElement element)
		{
			if (!elements.Contains(element))
			{
				elements.Add(element);
			}
			element.transform.SetParent(transform);
		}

		public void RemoveElement(VRUIElement element)
		{
			if (elements.Contains(element))
			{
				elements.Remove(element);
			}
		}
		#endregion
	}
}