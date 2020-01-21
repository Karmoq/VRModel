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

		public static Mesh Sphere => singleton.sphere.mesh;
		public static Mesh Quad => singleton.quad.mesh;
		public static Mesh Cube => singleton.cube.mesh;
		public static Mesh IcoSphere => singleton.icosphere.mesh;
		public static Mesh IcoSphere2 => singleton.icosphere2.mesh;
		public static Mesh Capsule => singleton.capsule.mesh;

		public Primitive sphere;
		public Primitive quad;
		public Primitive cube;
		public Primitive icosphere;
		public Primitive icosphere2;
		public Primitive capsule;

		[Button]
		public void Refresh()
		{
			if (sphere != null)
			{
				if (AssetDatabase.GetAssetPath(sphere.mesh) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(sphere.mesh);
					AssetDatabase.AddObjectToAsset(copy, this);
					sphere.mesh = copy;
				}
			}
			if (quad != null)
			{
				if (AssetDatabase.GetAssetPath(quad.mesh) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(quad.mesh);
					AssetDatabase.AddObjectToAsset(copy, this);
					quad.mesh = copy;
				}
			}
			if (cube != null)
			{
				if (AssetDatabase.GetAssetPath(cube.mesh) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(cube.mesh);
					AssetDatabase.AddObjectToAsset(copy, this);
					cube.mesh = copy;
				}
			}
			if (icosphere != null)
			{
				if (AssetDatabase.GetAssetPath(icosphere.mesh) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(icosphere.mesh);
					AssetDatabase.AddObjectToAsset(copy, this);
					icosphere.mesh = copy;
				}
			}
			if (icosphere2 != null)
			{
				if (AssetDatabase.GetAssetPath(icosphere2.mesh) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(icosphere2.mesh);
					AssetDatabase.AddObjectToAsset(copy, this);
					icosphere2.mesh = copy;
				}
			}
			if (capsule != null)
			{
				if (AssetDatabase.GetAssetPath(capsule.mesh) != AssetDatabase.GetAssetPath(this))
				{
					Mesh copy = KAR.Utility.Meshes.MeshUtility.CopyMesh(capsule.mesh);
					AssetDatabase.AddObjectToAsset(copy, this);
					capsule.mesh = copy;
				}
			}

			sphere.RefreshModel();
			quad.RefreshModel();
			cube.RefreshModel();
			icosphere.RefreshModel();
			icosphere2.RefreshModel();
			capsule.RefreshModel();
			AssetDatabase.SaveAssets();
		}


		[System.Serializable]
		public class Primitive
		{
			public Mesh mesh;
			public Model model;

			public void RefreshModel()
			{
				if (model == null)
				{
					model = Model.CreateInstance<Model>();
					AssetDatabase.AddObjectToAsset(model, Primitives.singleton);
				}
				model.mesh = mesh;

				model.name = mesh.name;

				model.imported = false;
				model.Import();

				AssetDatabase.SaveAssets();
			}
		}
	}
}