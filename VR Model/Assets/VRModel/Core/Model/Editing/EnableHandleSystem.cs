using Unity.Entities;


namespace KAR.VRModel.Core.Meshes.Handles
{
	[UpdateBefore(typeof(DirtyHandlesSystem))]
	public class EnableHandleSystem : ComponentSystem
	{
		protected override void OnUpdate()
		{
			UpdateVertices();
			UpdateEdges();
		}

		private void UpdateVertices()
		{
			if (MeshController.showVertices)
			{
				Entities.WithAll<VertexHandleData, Disabled>().ForEach((Entity entity, ref VertexHandleData vertexData) =>
				{
					EntityManager.RemoveComponent<Disabled>(entity);
				});
			}
			else
			{
				Entities.WithAll<VertexHandleData>().WithNone<Disabled>().ForEach((Entity entity) =>
				{
					EntityManager.AddComponentData<Disabled>(entity, new Disabled());
				});
			}
		}

		private void UpdateEdges()
		{
			if (MeshController.showEdges)
			{
				Entities.WithAll<EdgeHandleData, Disabled>().ForEach((Entity entity, ref EdgeHandleData edgeData) =>
				{
					EntityManager.RemoveComponent<Disabled>(entity);
					var edgeUpdateSystem = World.GetExistingSystem<EdgeHandleUpdateSystem>();
					if (edgeUpdateSystem != null)
					{
						edgeUpdateSystem.refreshAll = true;
					}
					else
					{
						UnityEngine.Debug.Log("No system found");
					}
				});
			}
			else
			{
				Entities.WithAll<EdgeHandleData>().WithNone<Disabled>().ForEach((Entity entity) =>
				{
					EntityManager.AddComponentData<Disabled>(entity, new Disabled());
				});
			}
		}
	}
}