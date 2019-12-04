using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.VRModel.Core;
using KAR.VRModel.HistorySystem;
using Unity.Entities;
using Unity.Physics.Extensions;
using Unity.Physics.Systems;
using Unity.Transforms;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshCutToolHandle : MeshToolHandle
	{
		private MeshCutTool _meshCutTool;
		public MeshCutTool meshCutTool
		{
			get
			{
				if (_meshCutTool == null) _meshCutTool = tool as MeshCutTool;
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

		private static Mesh previewMesh;
		private static Material previewMaterial;
		private List<EdgecastHit> edgecastHits = new List<EdgecastHit>();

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

		#region Action
		protected AdditiveAction currentAction;
		public HashSet<int> currentMeshIDs = new HashSet<int>();
		protected override void BeginAction()
		{
			currentMeshIDs = GetMeshIDs(edgecastHits);

			currentAction = AdditiveAction.CreateInstance<AdditiveAction>();
			currentAction.SetPreStates(currentMeshIDs);

			MeshCutTool.Cut(rigidbodyIndex);
		}

		protected override void EndAction()
		{
			if (currentAction != null)
			{
				currentAction.SetPostStates(currentMeshIDs);

				if (currentAction.hasData)
				{
					VRMPrefabModeController.singleton.modelController.model.history.mainStream.AddAction(currentAction);
				}
				else
				{
					Destroy(currentAction);
				}
				currentMeshIDs = null;
				currentAction = null;
			}
		}
		#endregion

		protected override void Update()
		{
			UpdatePhysicsEntity();
			edgecastHits = MeshCutTool.GetCutPoints(rigidbodyIndex);
			DrawPreview(edgecastHits);
		}


		protected static void DrawPreview(List<EdgecastHit> edgecastHits)
		{
			if (previewMesh == null) previewMesh = Resources.Load<Mesh>("VertexHandleMesh");
			if (previewMaterial == null) previewMaterial = Resources.Load<Material>("MeshCut Handle");

			List<Matrix4x4> matrices = new List<Matrix4x4>();
			foreach (var hit in edgecastHits)
			{
				matrices.Add(Matrix4x4.TRS(hit.hitInfo.Position, Quaternion.identity, Vector3.one * VRModelConfig.singleton.vertexHandleSize));
			}

			Graphics.DrawMeshInstanced(previewMesh, 0, previewMaterial, matrices);
		}

		protected static void DrawPreview(Dictionary<Entity, EdgecastHit> edgecastHits)
		{
			if (previewMesh == null) previewMesh = Resources.Load<Mesh>("VertexHandleMesh");
			if (previewMaterial == null) previewMaterial = Resources.Load<Material>("MeshCut Handle");

			List<Matrix4x4> matrices = new List<Matrix4x4>();
			foreach (var hit in edgecastHits.Values)
			{
				matrices.Add(Matrix4x4.TRS(hit.hitInfo.Position, Quaternion.identity, Vector3.one * VRModelConfig.singleton.vertexHandleSize));
			}

			Graphics.DrawMeshInstanced(previewMesh, 0, previewMaterial, matrices);
		}

		protected static HashSet<int> GetMeshIDs(List<EdgecastHit> edgeCastHits)
		{
			HashSet<int> result = new HashSet<int>();
			foreach (var hit in edgeCastHits)
			{
				result.Add(hit.edgeHandle.meshID);
			}
			return result;
		}

		#region Physics Entity
		protected void LoadPhysicsEntity()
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

		protected void UpdatePhysicsEntity()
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

				manager.SetName(physicsEntity, $"Mesh Cut Physics Handle {rigidbodyIndex}");
			}
		}
		#endregion
	}
}