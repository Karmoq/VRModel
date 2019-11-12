using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel.Tools
{
	[RequireComponent(typeof(Collider), typeof(MeshFilter), typeof(MeshRenderer))]
	public class ToolSelector : MonoBehaviour
	{
		public Tool tool;
	}
}