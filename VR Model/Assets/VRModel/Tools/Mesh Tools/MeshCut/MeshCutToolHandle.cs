using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshCutToolHandle : ToolHandle<MeshCutTool>
	{
		public Entity physicsEntity;
		public Entity physicsEntityPrefab; // The converted entity, but with the prefab component still on it (used to prevent converting the prefabGameObject again)
		EntityManager manager = World.Active?.EntityManager;

		public Transform physicsEntityTransform;

		protected override void OnEnable()
		{
			base.OnEnable();

			LoadPhysicsEntity();
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			if (physicsEntity != Entity.Null)
			{
				manager.DestroyEntity(physicsEntity);
				physicsEntity = Entity.Null;
			}
		}

		protected override void BeginAction()
		{
		}

		protected override void EndAction()
		{
		}

		protected override void Update()
		{
			base.Update();
			UpdatePhysicsEntity();
			MeshCutTool.GetCutPoints();
			UpdateSettings();
		}



		#region Physics Entity
		private void LoadPhysicsEntity()
		{
			if (physicsEntity == Entity.Null)
			{
				if (physicsEntityPrefab == Entity.Null)
				{
					physicsEntityPrefab = GameObjectConversionUtility.ConvertGameObjectHierarchy(tool.physicsEntityPrefabObject, World.Active);
					if (!manager.HasComponent<NonUniformScale>(physicsEntityPrefab))
					{
						manager.AddComponent<NonUniformScale>(physicsEntityPrefab);
					}
				}
				physicsEntity = manager.Instantiate(physicsEntityPrefab);
				manager.SetName(physicsEntity, "Mesh Cut Physics Handle");
			}
			Debug.Log(physicsEntity);
		}

		private void UpdatePhysicsEntity()
		{
			if (physicsEntity != Entity.Null)
			{
				manager.SetComponentData(physicsEntity, new Translation
				{
					Value = physicsEntityTransform.position
				});

				manager.SetComponentData(physicsEntity, new Rotation
				{
					Value = physicsEntityTransform.rotation
				});

				manager.SetComponentData(physicsEntity, new NonUniformScale
				{
					Value = physicsEntityTransform.lossyScale
				});
			}
		}
		#endregion
	}
}