using KAR.ECS.Colliders;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using static KAR.VRModel.Core.Meshes.MeshController;

namespace KAR.VRModel.Core.Meshes.Handles
{
	public class TriangleHandleManager : HandleManager
	{
		public override void Enable()
		{
			if (!loaded)
			{
				LoadHandles(meshController);
			}
		}

		public override void Disable()
		{
		}

		#region Load
		protected override void LoadHandles(MeshController meshController)
		{
			Mesh mesh = meshController.GetMesh();
			var manager = World.Active.EntityManager;

			GameObject trianglePrefab = Resources.Load<GameObject>("TriangleHandle");
			if (trianglePrefab == null) return;

			Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(trianglePrefab, World.Active);

			Vector3[] vertices = mesh.vertices;
			int[] triangles = mesh.triangles;

			#region Entity Creation
			NativeArray<Entity> entities = new NativeArray<Entity>((int)(triangles.Length / 3), Allocator.Temp);
			manager.Instantiate(prefabEntity, entities);

			for (int i = 0; i < triangles.Length; i += 3)
			{
				int entityIndex = (int)(i / 3);
				Entity entity = entities[entityIndex];

				VertexAddress addressA = new VertexAddress(meshController.meshID, triangles[i]);
				VertexAddress addressB = new VertexAddress(meshController.meshID, triangles[i + 1]);
				VertexAddress addressC = new VertexAddress(meshController.meshID, triangles[i + 2]);

				int vertexA = VertexUpdateSystem.GetVertexIDFromVertexAddress(addressA);
				int vertexB = VertexUpdateSystem.GetVertexIDFromVertexAddress(addressB);
				int vertexC = VertexUpdateSystem.GetVertexIDFromVertexAddress(addressC);

				manager.SetComponentData(entity, new TriangleHandleData()
				{
					positionsDirty = true,
					indicesDirty = true,
					meshID = meshController.meshID,
					vertexIDA = vertexA,
					vertexIndexA = addressA.vertexIndex,
					vertexIDB = vertexB,
					vertexIndexB = addressB.vertexIndex,
					vertexIDC = vertexC,
					vertexIndexC = addressC.vertexIndex
				});

				manager.SetName(entity, "TriangleHandle " + vertexA + "," + vertexB + "," + vertexC);
			}

			entities.Dispose();
			manager.DestroyEntity(prefabEntity);
			#endregion

			TriangleHandleUpdateSystem.RefreshAll();
			loaded = true;
		}
		#endregion
	}
}