using KAR.VRModel.Core.Meshes.Vertices;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes
{
	/// Sends the new positions of the vertices to the meshcontroller of the mesh
	/// Synchronizes the translation component position with the vertexData position
	[UpdateAfter(typeof(MeshUpdateGroup))]
	public class MeshUpdateSystem : ComponentSystem
	{
		public EntityQuery initQuery;
		public static EntityQuery updateQuery;
		private VertexUpdateSystem vertexUpdateSystem => World.Active.GetExistingSystem<VertexUpdateSystem>();

		private void UpdateTranslationToPosition()
		{
			Entities.WithAll<VertexData, Translation>().ForEach((Entity entity, ref VertexData vertexData, ref Translation translation) =>
			{
				MeshController meshController = MeshController.GetMeshController(vertexData.address.meshID);
				if (meshController == null)
				{
					Debug.LogError("Mesh Controller not found at " + vertexData.address.meshID);
				}

				if (!vertexData.globalPosition.Equals(translation.Value))
				{
					meshController.SetVertex(vertexData.address.vertexIndex, vertexData.globalPosition);
					translation.Value = vertexData.globalPosition;
					EntityManager.SetComponentData(entity, translation);
				}
			});
		}

		protected override void OnCreate()
		{
			updateQuery = GetEntityQuery(typeof(VertexData), typeof(Translation));
		}
		protected override void OnUpdate()
		{
			UpdateTranslationToPosition();
			vertexUpdateSystem.ClearCache();
		}
	}
}