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


		private void UpdateDirty()
		{

			if (MeshController.editEdges) // If the user is currently editing edges, we need to update vertices based on edges
			{
				Entities.WithAll<EdgeData>().ForEach((Entity entity, ref EdgeData edgeData) =>
				{
					if (edgeData.dirty) // When the edgeData was edited
					{
						MeshController meshController = MeshController.GetMeshController(edgeData.meshIndex);
						if (meshController == null)
						{
							Debug.LogError("Could not find MeshController at index " + edgeData.meshIndex);
							return;
						}

						meshController.SetVertex(edgeData.indexA, edgeData.positionA);
						meshController.SetVertex(edgeData.indexB, edgeData.positionB);

						EntityManager.SetComponentData(entity, edgeData);
					}
				});
			}
			else // If the user is currently not editing edges, we need to update the edges based on the vertices
			{
				Entities.WithAll<EdgeData>().ForEach((Entity entity, ref EdgeData edgeData) =>
				{
					MeshController meshController = MeshController.GetMeshController(edgeData.meshIndex);

					if (meshController == null)
					{
						Debug.LogError("Could not find MeshController at index " + edgeData.meshIndex);
						return;
					}

					if (meshController.dirty) // Check if the mesh was edited
					{
						Vector3[] vertices = meshController.GetMesh().vertices;
						edgeData.positionA = vertices[edgeData.indexA];
						edgeData.positionB = vertices[edgeData.indexB];
						edgeData.dirty = true;
					}
				});
			}
		}
	}
}