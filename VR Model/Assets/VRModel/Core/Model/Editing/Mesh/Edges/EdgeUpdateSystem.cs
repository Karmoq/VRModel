using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Rendering;
using Unity.Transforms;
using UnityEngine;





namespace KAR.VRModel.Core.Meshes.Edges
{
	[UpdateInGroup(typeof(MeshUpdateGroup))]
	public class EdgeUpdateSystem : ComponentSystem
	{
		protected override void OnCreate()
		{
		}
		protected override void OnUpdate()
		{
			UpdateStatus();
			UpdateTransform();
			UpdateDirty();
		}

		private void UpdateStatus()
		{
			if (MeshController.showEdges)
			{
				Entities.WithAll<EdgeData, Disabled>().ForEach((Entity entity) =>
				{
					EntityManager.SetEnabled(entity, true);
				});
			}
			else
			{
				Entities.WithAll<EdgeData>().ForEach((Entity entity) =>
				{
					EntityManager.SetEnabled(entity, false);
				});
			}
		}

		private void UpdateTransform()
		{
			Entities
			.WithAllReadOnly<EdgeData>()
			.WithAll<NonUniformScale, Rotation, Translation>()
			.ForEach((Entity entity, ref EdgeData edgeData, ref NonUniformScale scale) =>
			{

			});
		}

		private void UpdateDirty()
		{
			Entities.WithAll<EdgeData>().ForEach((Entity entity, ref EdgeData edgeData) =>
			{
				if (edgeData.dirty)
				{
					MeshController meshController = MeshController.GetMeshController(edgeData.meshIndex);
					if (meshController == null)
					{
						Debug.LogError("Could not find MeshController at index " + edgeData.meshIndex);
						return;
					}

					meshController.SetVertex(edgeData.indexA, edgeData.positionA);
					meshController.SetVertex(edgeData.indexB, edgeData.positionB);

					meshController.dirty = false;
					EntityManager.SetComponentData(entity, edgeData);
				}
			});
		}
	}
}