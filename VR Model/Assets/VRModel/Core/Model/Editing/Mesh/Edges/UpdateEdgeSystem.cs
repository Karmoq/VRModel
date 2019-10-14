using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;





namespace KAR.VRModel.Core.Meshes.Edges
{
	[UpdateInGroup(typeof(MeshUpdateGroup))]
	public class UpdateEdgeSystem : ComponentSystem
	{

		protected override void OnUpdate()
		{
			UpdateStatus(); // Enable/Disable the edges based on MeshController.showEdges
			UpdatePositions(); // UPdate the position data of all dirty edges
			UpdateTransform(); // Update the transform of the entity of all dirty edges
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

		private void UpdatePositions()
		{
			Entities.WithAll<EdgeData>().ForEach((Entity entity, ref EdgeData edgeData) =>
			{
				if (edgeData.dirty) // Check if the edge was dirty (set in the dirtysystem)
				{
					MeshController meshController = MeshController.GetMeshController(edgeData.meshIndex);

					if (meshController == null)
					{
						Debug.LogError("Could not find MeshController at index " + edgeData.meshIndex);
						return;
					}
					Vector3[] vertices = meshController.GetMesh().vertices;
					edgeData.positionA = vertices[edgeData.indexA] + meshController.transform.position;
					edgeData.positionB = vertices[edgeData.indexB] + meshController.transform.position;
				}
			});
		}

		private void UpdateTransform()
		{
			Entities.WithAll<EdgeData, Translation, Rotation, NonUniformScale>()
			.ForEach((Entity entity, ref EdgeData edgeData, ref Translation translation, ref Rotation rotation, ref NonUniformScale scale) =>
			{
				if (edgeData.dirty)
				{
					float3 posA = edgeData.positionA;
					float3 posB = edgeData.positionB;

					float3 center = (posA + posB) * 0.5f;
					translation.Value = center;
					rotation.Value = Quaternion.LookRotation(posB - posA, Vector3.up);

					float distance = Vector3.Distance(posA, posB);
					scale.Value = new float3(0.01f, 0.01f, distance);
					edgeData.center = center;
				}
				edgeData.dirty = false;
			});
		}
	}
}