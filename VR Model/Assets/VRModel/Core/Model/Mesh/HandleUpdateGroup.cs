using Unity.Entities;
using KAR.ECS.Colliders;

namespace KAR.VRModel.Core.Meshes.Handles
{
	[UpdateAfter(typeof(DirtyHandlesSystem))]
	[UpdateBefore(typeof(DynamicColliderScaleSystem))]
	public class HandleUpdateGroup : ComponentSystemGroup { }
}