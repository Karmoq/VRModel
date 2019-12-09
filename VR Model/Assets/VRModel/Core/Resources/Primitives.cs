using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;



namespace KAR.VRModel.Core
{
	[CreateAssetMenu(menuName = "VRModel/Primitves")]
	public class Primitives : ScriptableObject
	{
		#region [Singleton]
		private static Primitives _singleton;
		public static Primitives singleton
		{
			get
			{
				if (_singleton == null) _singleton = Resources.Load<Primitives>("Primitives");
				return _singleton;
			}
		}
		#endregion

		public static Mesh Sphere => singleton.sphere;
		public static Mesh Quad => singleton.quad;
		public static Mesh Cube => singleton.cube;
		public static Mesh IcoSphere => singleton.icosphere;
		public static Mesh IcoSphere2 => singleton.icosphere2;
		public static Mesh Capsule => singleton.capsule;

		public Mesh sphere;
		public Mesh quad;
		public Mesh cube;
		public Mesh icosphere;
		public Mesh icosphere2;
		public Mesh capsule;

		[Button]
		public void Refresh()
		{
			if (sphere != null)
			{
				if (AssetDatabase.GetAssetPath(sphere) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(sphere);
					AssetDatabase.AddObjectToAsset(copy, this);
					sphere = copy;
				}
			}
			if (quad != null)
			{
				if (AssetDatabase.GetAssetPath(quad) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(quad);
					AssetDatabase.AddObjectToAsset(copy, this);
					quad = copy;
				}
			}
			if (cube != null)
			{
				if (AssetDatabase.GetAssetPath(cube) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(cube);
					AssetDatabase.AddObjectToAsset(copy, this);
					cube = copy;
				}
			}
			if (icosphere != null)
			{
				if (AssetDatabase.GetAssetPath(icosphere) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(icosphere);
					AssetDatabase.AddObjectToAsset(copy, this);
					icosphere = copy;
				}
			}
			if (icosphere2 != null)
			{
				if (AssetDatabase.GetAssetPath(icosphere2) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(icosphere2);
					AssetDatabase.AddObjectToAsset(copy, this);
					icosphere2 = copy;
				}
			}
			if (capsule != null)
			{
				if (AssetDatabase.GetAssetPath(capsule) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(capsule);
					AssetDatabase.AddObjectToAsset(copy, this);
					capsule = copy;
				}
			}
			AssetDatabase.SaveAssets();
		}
	}
}