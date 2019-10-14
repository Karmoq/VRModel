using System.ComponentModel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;

namespace KAR.VRModel.Core.Meshes.Edges
{
	public class EdgeManager : MonoBehaviour
	{
		public SubModelController subModelController;
		public MeshController meshController => subModelController?.meshController;

		[Sirenix.OdinInspector.ReadOnly] public bool loaded = false;

		public static EdgeManager Create(SubModelController _subModelController)
		{
			EdgeManager result = _subModelController.gameObject.AddComponent<EdgeManager>();
			result.subModelController = _subModelController;
			return result;
		}

		public void Enable()
		{
			if (!loaded)
			{
				Debug.Log(transform.position);

				Load(subModelController.mesh);
			}
			MeshController.showEdges = true;
		}

		public void Disable()
		{
			MeshController.showEdges = false;
		}

		private void Load(Mesh mesh)
		{

			GameObject edgePrefab = Resources.Load<GameObject>("Edge");
			if (edgePrefab != null)
			{
				EntityManager manager = World.Active.EntityManager;

				Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(edgePrefab, World.Active);


				int[] triangles = mesh.triangles;
				Vector3[] vertices = mesh.vertices;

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
						indexA = indA,
						positionA = posA,
						indexB = indB,
						positionB = posB
					});

					manager.SetComponentData(entityBC, new EdgeData()
					{
						dirty = true,
						indexA = indB,
						positionA = posB,
						indexB = indC,
						positionB = posC
					});

					manager.SetComponentData(entityCA, new EdgeData()
					{
						dirty = true,
						indexA = indC,
						positionA = posC,
						indexB = indA,
						positionB = posA
					});

					manager.AddComponentData<NonUniformScale>(entityAB, new NonUniformScale());
					manager.AddComponentData<NonUniformScale>(entityBC, new NonUniformScale());
					manager.AddComponentData<NonUniformScale>(entityCA, new NonUniformScale());
				}
				entities.Dispose();

				manager.DestroyEntity(prefabEntity);
				loaded = true;
			}
		}
	}
}