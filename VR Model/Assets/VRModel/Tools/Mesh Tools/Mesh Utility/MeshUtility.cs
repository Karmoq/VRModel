using Unity.Entities;
using KAR.VRModel.Core.Meshes.Handles;

namespace KAR.VRModel.Tools.Meshes
{
	public static class MeshUtility
	{
		public static EntityManager manager => World.Active.EntityManager;


		#region Queries
		public static EntityQuery VertexQuery => World.Active.EntityManager.CreateEntityQuery(typeof(VertexHandleData));
		public static EntityQuery EdgeQuery => World.Active.EntityManager.CreateEntityQuery(typeof(EdgeHandleData));
		public static EntityQuery TriangleQuery => World.Active.EntityManager.CreateEntityQuery(typeof(TriangleHandleData));
		#endregion
	}
}