using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	public class TriangleHandleManager : HandleManager
	{
		public override void Enable()
		{
			if (!loaded)
			{
				Load(subModelController.mesh);
			}
			MeshController.showTriangles = true;
		}

		public override void Disable()
		{
			MeshController.showTriangles = false;
		}

		protected override void Load(Mesh mesh)
		{
			GameObject trianglePrefab = Resources.Load<GameObject>("TriangleHandle");
			if (trianglePrefab == null) return;

			Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(trianglePrefab, World.Active);

			Vector3[] vertices = mesh.vertices;
			int[] triangles = mesh.triangles;

			NativeArray<Entity> entities = new NativeArray<Entity>((int)(triangles.Length / 3), Allocator.Temp);
			manager.Instantiate(prefabEntity, entities);

			for (int i = 0; i < triangles.Length; i += 3)
			{
				int entityIndex = (int)(i / 3);
				Entity entity = entities[entityIndex];

				int indA = triangles[i];
				int indB = triangles[i + 1];
				int indC = triangles[i + 2];

				float3 posA = vertices[indA] + transform.position;
				float3 posB = vertices[indB] + transform.position;
				float3 posC = vertices[indC] + transform.position;

				manager.SetComponentData(entity, new TriangleHandleData()
				{
					dirty = true,
					meshID = meshController.meshID,
					indexA = indA,
					positionA = posA,
					indexB = indB,
					positionB = posB,
					indexC = indC,
					positionC = posC
				});

				manager.SetName(entity, "TriangleHandle " + indA + "," + indB + "," + indC);
			}

			entities.Dispose();

			manager.DestroyEntity(prefabEntity);
			loaded = true;
		}
	}
}