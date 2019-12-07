using System.Collections;
using System.Collections.Generic;
using Unity.Physics;
using UnityEngine;
using static KAR.VRModel.Tools.ToolHandleShape;

namespace KAR.VRModel.Tools.Meshes
{
	[System.Serializable]
	public class ColliderSetting : ToolSetting
	{
		public Vector3 scale = Vector3.one * 0.3f;
		public HandleShape handleShape = HandleShape.Sphere;
		public Mesh colliderMesh;
	}

	[System.Serializable]
	public class PerHandleColliderSetting : PerHandleSetting<ColliderSetting> { }
}