using UnityEngine;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;

namespace KAR.VRModel.Core.Meshes.Handles
{
	public class EdgeHandleManager : HandleManager
	{
		public override void Enable()
		{
			if (!loaded)
			{
				Load(subModelController.mesh);
			}
			MeshController.showEdges = true;
		}

		public override void Disable()
		{
			MeshController.showEdges = false;
		}

		protected override void Load(Mesh mesh)
		{

			GameObject edgePrefab = Resources.Load<GameObject>("EdgeHandle");
			if (edgePrefab != null)
			{
				Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(edgePrefab, World.Active);

				Vector3[] vertices = mesh.vertices;
				int[] triangles = mesh.triangles;

				NativeArray<Entity> entities = new NativeArray<Entity>(triangles.Length, Allocator.Temp);
				manager.Instantiate(prefabEntity, entities);

				for (int i = 0; i < triangles.Length; i += 3)
				{
					int indA = triangles[i];
					int indB = triangles[i + 1];
					int indC = triangles[i + 2];

					float3 posA = vertices[indA] + transform.position;
					float3 posB = vertices[indB] + transform.position;
					float3 posC = vertices[indC] + transform.position;

					Entity entityAB = entities[i];
					Entity entityBC = entities[i + 1];
					Entity entityCA = entities[i + 2];

					manager.SetComponentData(entityAB, new EdgeHandleData()
					{
						dirty = true,
						meshID = meshController.meshID,
						indexA = indA,
						positionA = posA,
						indexB = indB,
						positionB = posB
					});

					manager.SetComponentData(entityBC, new EdgeHandleData()
					{
						dirty = true,
						meshID = meshController.meshID,
						indexA = indB,
						positionA = posB,
						indexB = indC,
						positionB = posC
					});

					manager.SetComponentData(entityCA, new EdgeHandleData()
					{
						dirty = true,
						meshID = meshController.meshID,
						indexA = indC,
						positionA = posC,
						indexB = indA,
						positionB = posA
					});

					manager.AddComponentData<NonUniformScale>(entityAB, new NonUniformScale());
					manager.AddComponentData<NonUniformScale>(entityBC, new NonUniformScale());
					manager.AddComponentData<NonUniformScale>(entityCA, new NonUniformScale());

					manager.SetName(entityAB, "EdgeHandle " + indA + "," + indB);
					manager.SetName(entityBC, "EdgeHandle " + indB + "," + indC);
					manager.SetName(entityCA, "EdgeHandle " + indC + "," + indA);
				}
				entities.Dispose();

				manager.DestroyEntity(prefabEntity);
				loaded = true;
			}
		}
	}
}