using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core;
using Sirenix.OdinInspector;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;



namespace KAR.VRModel.Core.Meshes.Vertices
{
	[UpdateInGroup(typeof(MeshUpdateGroup))]
	public class VertexUpdateSystem : ComponentSystem
	{

		public EntityQuery initQuery;

		public static EntityQuery updateQuery;
		protected override void OnCreate()
		{
			updateQuery = GetEntityQuery(typeof(VertexData), typeof(Translation));
		}
		protected override void OnUpdate()
		{
			UpdateStatus();
			UpdatePosition();
		}

		private void UpdateStatus()
		{
			if (MeshController.showVertices)
			{
				Entities.WithAll<VertexData, Disabled>().ForEach((Entity entity) =>
				{
					EntityManager.SetEnabled(entity, true);
				});
			}
			else
			{
				Entities.WithAll<VertexData>().ForEach((Entity entity) =>
				{
					EntityManager.SetEnabled(entity, false);
				});
			}
		}

		private void UpdatePosition()
		{
			NativeArray<Entity> entityArray = updateQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexData> vertexArray = updateQuery.ToComponentDataArray<VertexData>(Allocator.TempJob);
			NativeArray<Translation> translationArray = updateQuery.ToComponentDataArray<Translation>(Allocator.TempJob);


			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexData vertexData = vertexArray[i];
				Translation translation = translationArray[i];

				MeshController meshController = MeshController.GetMeshController(vertexData.meshIndex);
				if (meshController == null)
				{
					Debug.LogError("Mesh Controller not found at " + vertexData.meshIndex);
				}

				if (!vertexData.position.Equals(translation.Value))
				{
					meshController.SetVertex(vertexData.index, vertexData.position);
					translation.Value = vertexData.position;
					EntityManager.SetComponentData(entity, translation);
				}
			}
			entityArray.Dispose();
			vertexArray.Dispose();
			translationArray.Dispose();
		}

		public static void SetVertexPosition(int index, Vector3 position)
		{
			NativeArray<Entity> entityArray = updateQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VertexData> vertexDataArray = updateQuery.ToComponentDataArray<VertexData>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VertexData vertexData = vertexDataArray[i];

				if (vertexData.index == index)
				{
					vertexData.position = position;
					World.Active.EntityManager.SetComponentData(entity, vertexData);
					break;
				}
			}
			entityArray.Dispose();
			vertexDataArray.Dispose();
		}
	}
}