using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace KAR.VRModel.Meshes
{
	[System.Serializable]
	public class Edge
	{
		public Edge(Vector3 A, Vector3 B)
		{
			posA = A;
			posB = B;
		}

		public bool dirty = false;

		public Vector3 posA;
		public Vector3 posB;

		public float distance
		{
			get
			{
				return Vector3.Distance(posA, posB);
			}
		}
	}
}