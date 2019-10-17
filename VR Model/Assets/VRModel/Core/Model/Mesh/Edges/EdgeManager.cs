using UnityEngine;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;

namespace KAR.VRModel.Core.Meshes.Edges
{
	public class EdgeManager : HandleManager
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

			GameObject edgePrefab = Resources.Load<GameObject>("Edge");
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

					manager.SetComponentData(entityAB, new EdgeData()
					{
						dirty = true,
						meshIndex = meshController.meshIndex,
						indexA = indA,
						positionA = posA,
						indexB = indB,
						positionB = posB
					});

					manager.SetComponentData(entityBC, new EdgeData()
					{
						dirty = true,
						meshIndex = meshController.meshIndex,
						indexA = indB,
						positionA = posB,
						indexB = indC,
						positionB = posC
					});

					manager.SetComponentData(entityCA, new EdgeData()
					{
						dirty = true,
						meshIndex = meshController.meshIndex,
						indexA = indC,
						positionA = posC,
						indexB = indA,
						positionB = posA
					});

					manager.AddComponentData<NonUniformScale>(entityAB, new NonUniformScale());
					manager.AddComponentData<NonUniformScale>(entityBC, new NonUniformScale());
					manager.AddComponentData<NonUniformScale>(entityCA, new NonUniformScale());

					manager.SetName(entityAB, "Edge " + indA + "," + indB);
					manager.SetName(entityBC, "Edge " + indB + "," + indC);
					manager.SetName(entityCA, "Edge " + indC + "," + indA);
				}
				entities.Dispose();

				manager.DestroyEntity(prefabEntity);
				loaded = true;
			}
		}
	}
}