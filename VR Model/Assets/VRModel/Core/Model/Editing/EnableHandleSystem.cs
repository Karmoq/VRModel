using Unity.Entities;

namespace KAR.VRModel.Core.Meshes.Handles
{
	[UpdateBefore(typeof(DirtyHandlesSystem))]
	[AlwaysUpdateSystem]
	public class EnableHandleSystem : ComponentSystem
	{
		protected override void OnUpdate()
		{
			// UpdateVertices();
			// UpdateEdges();
			// UpdateTriangles();
		}

		private void UpdateVertices()
		{
			if (Handles.mode == HandleMode.Vertices)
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
			if (Handles.mode == HandleMode.Edges)
			{
				Entities.WithAll<EdgeHandleData, Disabled>().ForEach((Entity entity, ref EdgeHandleData edgeData) =>
				{
					EntityManager.RemoveComponent<Disabled>(entity);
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

		private void UpdateTriangles()
		{
			if (Handles.mode == HandleMode.Triangles)
			{
				Entities.WithAll<TriangleHandleData, Disabled>().ForEach((Entity entity, ref TriangleHandleData triangleData) =>
				{
					EntityManager.RemoveComponent<Disabled>(entity);
				});
			}
			else
			{
				Entities.WithAll<TriangleHandleData>().WithNone<Disabled>().ForEach((Entity entity) =>
				{
					EntityManager.AddComponentData<Disabled>(entity, new Disabled());
				});
			}
		}
	}
}