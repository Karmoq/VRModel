using Unity.Entities;
using KAR.VRModel.Core.Meshes.Vertices;
using KAR.ECS.Colliders;

namespace KAR.VRModel.Core.Meshes
{
	[UpdateAfter(typeof(DirtySystem))]
	[UpdateBefore(typeof(DynamicColliderScaleSystem))]
	public class MeshUpdateGroup : ComponentSystemGroup { }
}