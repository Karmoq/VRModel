using Unity.Entities;
using KAR.VRModel.Core.Meshes.Handles;

namespace KAR.VRModel.Tools.Meshes
{
	public static class MeshUtility
	{
		public static EntityManager manager => World.DefaultGameObjectInjectionWorld.EntityManager;


		#region Queries
		public static EntityQuery VertexQuery => manager.CreateEntityQuery(typeof(VertexHandleData));
		public static EntityQuery EdgeQuery => manager.CreateEntityQuery(typeof(EdgeHandleData));
		public static EntityQuery TriangleQuery => manager.CreateEntityQuery(typeof(TriangleHandleData));
		#endregion
	}
}