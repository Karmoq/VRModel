using KAR.VRModel.Core.Meshes.Handles;
using Unity.Entities;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes
{
	/// Sends the new positions of the vertices to the meshcontroller of the mesh
	/// Synchronizes the translation component position with the vertexData position
	[UpdateAfter(typeof(HandleUpdateGroup))]
	public class MeshUpdateSystem : ComponentSystem
	{
		private VertexUpdateSystem vertexUpdateSystem => World.Active.GetExistingSystem<VertexUpdateSystem>();

		private void UpdateTranslationToPosition()
		{
			Entities.WithAll<VertexData, VertexAddressBufferElement>().ForEach((Entity entity, ref VertexData vertexData) =>
			{
				if (vertexData.dirty)
				{
					MeshController meshController = MeshController.GetMeshController(vertexData.meshID);
					if (meshController == null)
					{
						Debug.LogError("Mesh Controller not found at " + vertexData.meshID);
					}
					else
					{
						var buffer = EntityManager.GetBuffer<VertexAddressBufferElement>(entity);
						foreach (var vertexIndex in buffer)
						{
							meshController.SetVertex(vertexIndex.address.vertexIndex, vertexData.globalPosition);
						}
						vertexData.dirty = false;
						EntityManager.SetComponentData(entity, vertexData);
					}
				}
			});
		}

		protected override void OnUpdate()
		{
			UpdateTranslationToPosition();
			vertexUpdateSystem.ClearCache();
		}
	}
}