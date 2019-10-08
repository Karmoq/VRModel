using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace KAR.VRModel.Meshes
{
	[System.Serializable]
	public class Triangle
	{
		private Vector3 posA;
		private Vector3 posB;
		private Vector3 posC;

		#region Dirty
		public bool dirty { get; private set; }
		public void SetDirty() { dirty = true; }
		#endregion

		#region Edge
		public Edge edgAB
		{
			get
			{
				return new Edge(posA, posB);
			}
		}

		public Edge edgeBC
		{
			get
			{
				return new Edge(posB, posC);
			}
		}

		public Edge edgeCA
		{
			get
			{
				return new Edge(posC, posA);
			}
		}
		#endregion

		#region Bounds
		[SerializeField] private Bounds _bounds;
		public Bounds bounds { get { return _bounds; } }
		public Bounds CalculateBounds()
		{
			_bounds = new Bounds();
			_bounds.min = new Vector3(
				Mathf.Min(posA.x, posB.x, posC.x),
				Mathf.Min(posA.y, posB.y, posC.y),
				Mathf.Min(posA.z, posB.z, posC.z)
				);

			_bounds.max = new Vector3(
				Mathf.Max(posA.x, posB.x, posC.x),
				Mathf.Max(posA.y, posB.y, posC.y),
				Mathf.Max(posA.z, posB.z, posC.z)
				);

			return _bounds;
		}
		#endregion

		#region Angles
		public float angleAlpha // The angle at posA;
		{
			get
			{

				return 0;
			}
		}
		#endregion
	}
}