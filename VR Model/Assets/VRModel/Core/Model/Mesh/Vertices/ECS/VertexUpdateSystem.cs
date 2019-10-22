using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;



namespace KAR.VRModel.Core.Meshes.Vertices
{
	// TODO: Convert this into a jobsystem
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
			UpdateTranslationToPosition();
		}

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

		// TODO: Convert this into a job
		public void SetVertexPositions(params MeshVertexPosition[] meshVertexPositions)
		{
			Entities.WithAll<VertexData>().ForEach((Entity entity, ref VertexData vertexData) =>
			{
				foreach (var meshVertexPosition in meshVertexPositions)
				{
					if (meshVertexPosition.address == vertexData.address)
					{
						vertexData.globalPosition = meshVertexPosition.globalPosition;
					}
				}
			});
		}
	}
}