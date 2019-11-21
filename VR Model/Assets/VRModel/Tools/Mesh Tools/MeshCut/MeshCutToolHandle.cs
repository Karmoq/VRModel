using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Physics.Extensions;
using Unity.Physics.Systems;
using Unity.Transforms;
using UnityEngine;
using static KAR.VRModel.Tools.Meshes.MeshCutTool;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshCutToolHandle : MeshToolHandle
	{
		private MeshCutTool _meshCutTool;
		public MeshCutTool meshCutTool
		{
			get
			{
				if (_meshCutTool == null) _meshCutTool = meshTool as MeshCutTool;
				return _meshCutTool;
			}
		}

		public Entity physicsEntity;

		private int _rigidBodyIndex = -1;
		public int rigidbodyIndex
		{
			get
			{
				if (_rigidBodyIndex == -1)
				{
					_rigidBodyIndex = World.Active.GetExistingSystem<BuildPhysicsWorld>().PhysicsWorld.GetRigidBodyIndex(physicsEntity);
				}
				return _rigidBodyIndex;
			}
		}
		public Entity physicsEntityPrefab; // The converted entity, but with the prefab component still on it (used to prevent converting the prefabGameObject again)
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
			MeshCutTool.Cut(rigidbodyIndex);
		}

		protected override void EndAction()
		{
		}

		protected override void Update()
		{
			base.Update();
			UpdatePhysicsEntity();
			debugPoints = MeshCutTool.GetCutPoints(rigidbodyIndex);
		}

		#region Debug
		private List<EdgecastHit> debugPoints = new List<EdgecastHit>();
		private void OnDrawGizmos()
		{
			foreach (var hitInfo in debugPoints)
			{
				Gizmos.color = Color.red;
				Gizmos.DrawSphere(hitInfo.hitInfo.Position, 0.01f);
			}
		}
		#endregion

		#region Physics Entity
		private void LoadPhysicsEntity()
		{
			if (physicsEntity == Entity.Null)
			{
				if (physicsEntityPrefab == Entity.Null)
				{
					physicsEntityPrefab = GameObjectConversionUtility.ConvertGameObjectHierarchy(meshCutTool.physicsEntityPrefabObject, World.Active);
					if (!manager.HasComponent<NonUniformScale>(physicsEntityPrefab))
					{
						manager.AddComponent<NonUniformScale>(physicsEntityPrefab);
					}
				}
				physicsEntity = manager.Instantiate(physicsEntityPrefab);
				manager.SetName(physicsEntity, $"Mesh Cut Physics Handle {rigidbodyIndex}");
			}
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