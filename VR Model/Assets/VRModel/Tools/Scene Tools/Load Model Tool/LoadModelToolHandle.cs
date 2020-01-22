using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Extensions;
using Unity.Physics.Systems;
using Unity.Transforms;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace KAR.VRModel.Tools
{
	public class LoadModelToolHandle : ToolHandle<LoadModelTool>
	{
		private List<RendererCollider> rendererColliders = new List<RendererCollider>();

		public UnityEngine.Material highlightMaterial;
		public LineRenderer rayRenderer;

		protected EntityManager manager => World.DefaultGameObjectInjectionWorld.EntityManager;

		private void Start()
		{
			StartCoroutine(LoadRenderers());
			highlightMaterial = Resources.Load<UnityEngine.Material>("Outline");
		}

		protected override void BeginAction()
		{
			if (currentRenderer != null)
			{
				SceneModeController.singleton.LoadModel(currentRenderer);
			}
		}

		protected override void EndAction()
		{
		}
		private MeshRenderer currentRenderer;

		protected override void Update()
		{
			currentRenderer = CastRayAtRenderers();
			if (currentRenderer != null)
			{
				HighlightRenderer(currentRenderer);
			}
		}

		private IEnumerator LoadRenderers()
		{
			yield return null;
			foreach (var root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
			{
				if (root == transform.root)
				{
					Debug.Log(transform.root);
					continue;
				}
				foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
				{
					var entity = CreateColliderEntity(renderer.GetComponent<MeshFilter>());
					int rigidBodyIndex = World.DefaultGameObjectInjectionWorld.GetExistingSystem<BuildPhysicsWorld>().PhysicsWorld.GetRigidBodyIndex(entity);
					rendererColliders.Add(new RendererCollider(entity, renderer, rigidBodyIndex));
					yield return null;
				}
			}

			Debug.Log($"Loaded {rendererColliders.Count} renderers");
		}

		private Entity CreateColliderEntity(MeshFilter filter)
		{
			Entity entity = manager.CreateEntity(typeof(PhysicsCollider), typeof(Translation), typeof(Rotation), typeof(NonUniformScale));

			NativeArray<float3> vertices = new NativeArray<float3>(filter.mesh.vertices.Select(x => (float3)x).ToArray(), Allocator.Temp);
			NativeArray<int> triangles = new NativeArray<int>(filter.mesh.triangles.ToArray(), Allocator.Temp);

			BlobAssetReference<Unity.Physics.Collider> collider = Unity.Physics.MeshCollider.Create(vertices, triangles);

			manager.SetComponentData(entity, new PhysicsCollider()
			{
				Value = collider
			});
			manager.SetComponentData(entity, new Translation() { Value = filter.transform.position });
			manager.SetComponentData(entity, new Rotation() { Value = filter.transform.rotation });
			manager.SetComponentData(entity, new NonUniformScale() { Value = filter.transform.lossyScale });

			vertices.Dispose();
			triangles.Dispose();
			return entity;
		}

		private MeshRenderer CastRayAtRenderers()
		{
			foreach (var rendererCollider in rendererColliders)
			{
				if (rendererCollider.rigidBodyIndex == -1)
				{
					rendererCollider.rigidBodyIndex = World.DefaultGameObjectInjectionWorld.GetExistingSystem<BuildPhysicsWorld>().PhysicsWorld.GetRigidBodyIndex(rendererCollider.entity);
				}
			}

			float distance = transform.lossyScale.x * 10;

			rayRenderer.SetPosition(0, transform.position);
			rayRenderer.SetPosition(1, transform.position + (transform.forward * distance));
			if (transform.lossyScale.x != 0)
			{
				float width = 1 / transform.lossyScale.x;
				rayRenderer.startWidth = rayRenderer.endWidth = width;
			}

			RaycastInput input = new RaycastInput()
			{
				Start = transform.position,
				End = transform.position + (transform.forward * distance),
				Filter = CollisionFilter.Default
			};

			Unity.Physics.RaycastHit hitInfo;
			if (World.DefaultGameObjectInjectionWorld.GetExistingSystem<BuildPhysicsWorld>().PhysicsWorld.CollisionWorld.CastRay(input, out hitInfo))
			{
				int rigidBodyIndex = hitInfo.RigidBodyIndex;
				foreach (var rendererCollider in rendererColliders)
				{
					if (rendererCollider.rigidBodyIndex == rigidBodyIndex)
						return rendererCollider.meshRenderer;
				}
			}
			return null;
			// UnityEngine.Ray ray = new UnityEngine.Ray(transform.position, transform.forward);
			// MeshRenderer result = null;
			// float distance = transform.lossyScale.x * 10;
			// for (int i = renderers.Count - 1; i >= 0; i--)
			// {
			// 	if (renderers[i] == null) renderers.Remove(renderers[i]);
			// }
			// foreach (var renderer in renderers)
			// {
			// 	if (renderer.transform.root == transform.root) continue;
			// 	float dist = 0;
			// 	if (renderer.bounds.IntersectRay(ray, out dist))
			// 	{
			// 		if (dist < distance)
			// 		{
			// 			result = renderer;
			// 			distance = dist;
			// 		}
			// 	}
			// }

		}



		private void HighlightRenderer(MeshRenderer renderer)
		{
			Mesh mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
			Matrix4x4 matrix = Matrix4x4.TRS(renderer.transform.position, renderer.transform.rotation, renderer.transform.lossyScale);
			Graphics.DrawMesh(mesh, matrix, highlightMaterial, 0);
		}


		[System.Serializable]
		private class RendererCollider
		{
			public Entity entity;
			public MeshRenderer meshRenderer;
			public int rigidBodyIndex;

			public RendererCollider(Entity entity, MeshRenderer meshRenderer, int rigidBodyIndex)
			{
				this.entity = entity;
				this.meshRenderer = meshRenderer;
				this.rigidBodyIndex = rigidBodyIndex;
			}
		}
	}
}