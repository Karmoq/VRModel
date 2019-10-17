using KAR.VRModel.Core.Meshes.Edges;
using KAR.VRModel.Core.Meshes.Vertices;
using Unity.Entities;


namespace KAR.VRModel.Core.Meshes
{
	[UpdateBefore(typeof(VertexUpdateSystem))]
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
				Entities.WithAll<VertexData, Disabled>().ForEach((Entity entity, ref VertexData vertexData) =>
				{
					EntityManager.RemoveComponent<Disabled>(entity);
				});
			}
			else
			{
				Entities.WithAll<VertexData>().WithNone<Disabled>().ForEach((Entity entity) =>
				{
					EntityManager.AddComponentData<Disabled>(entity, new Disabled());
				});
			}
		}

		private void UpdateEdges()
		{
			if (MeshController.showEdges)
			{
				Entities.WithAll<EdgeData, Disabled>().ForEach((Entity entity, ref EdgeData edgeData) =>
				{
					EntityManager.RemoveComponent<Disabled>(entity);
					var edgeUpdateSystem = World.GetExistingSystem<EdgeUpdateSystem>();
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
				Entities.WithAll<EdgeData>().WithNone<Disabled>().ForEach((Entity entity) =>
				{
					EntityManager.AddComponentData<Disabled>(entity, new Disabled());
				});
			}
		}
	}
}