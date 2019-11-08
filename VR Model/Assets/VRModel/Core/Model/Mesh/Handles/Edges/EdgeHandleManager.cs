using UnityEngine;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;
using System.Collections.Generic;

namespace KAR.VRModel.Core.Meshes.Handles
{
	public class EdgeHandleManager : HandleManager
	{

		private static GameObject _edgeHandlePrefab;
		public static GameObject edgeHandlePrefab
		{
			get
			{
				if (_edgeHandlePrefab == null) _edgeHandlePrefab = Resources.Load<GameObject>("EdgeHandle");
				return _edgeHandlePrefab;
			}
		}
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

			if (mesh == null) return;
			if (edgeHandlePrefab == null) return;

			Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(edgeHandlePrefab, World.Active);

			Vector3[] vertices = mesh.vertices;
			int[] triangles = mesh.triangles;

			List<Edge> edges = new List<Edge>();
			#region Preparation
			for (int i = 0; i < triangles.Length; i += 3)
			{
				VertexAddress addressA = new VertexAddress(meshController.meshID, triangles[i]);
				VertexAddress addressB = new VertexAddress(meshController.meshID, triangles[i + 1]);
				VertexAddress addressC = new VertexAddress(meshController.meshID, triangles[i + 2]);

				int vertexA = VertexUpdateSystem.GetVertexIDFromVertexAddress(addressA);
				int vertexB = VertexUpdateSystem.GetVertexIDFromVertexAddress(addressB);
				int vertexC = VertexUpdateSystem.GetVertexIDFromVertexAddress(addressC);

				Edge edgeA = new Edge(vertexA, vertexB);
				Edge edgeB = new Edge(vertexB, vertexC);
				Edge edgeC = new Edge(vertexC, vertexA);

				bool createEdgeA = true;
				bool createEdgeB = true;
				bool createEdgeC = true;

				// Check for duplicates
				foreach (var edge in edges)
				{
					if (edge.Equals(edgeA)) createEdgeA = false;
					if (edge.Equals(edgeB)) createEdgeB = false;
					if (edge.Equals(edgeC)) createEdgeC = false;
					if (!createEdgeA && !createEdgeB && !createEdgeC)
					{
						break;
					}
				}

				if (createEdgeA) edges.Add(edgeA);
				if (createEdgeB) edges.Add(edgeB);
				if (createEdgeC) edges.Add(edgeC);

			}
			#endregion

			#region Entity Creation
			NativeArray<Entity> entities = new NativeArray<Entity>(edges.Count, Allocator.Temp);
			manager.Instantiate(prefabEntity, entities);

			for (int i = 0; i < edges.Count; i++)
			{
				Entity entity = entities[i];
				Edge edge = edges[i];


				manager.SetComponentData(entity, new EdgeHandleData()
				{
					dirty = true,
					entity = entity,
					vertexIDA = edge.vertexA,
					vertexIDB = edge.vertexB,
				});

				manager.AddComponentData<NonUniformScale>(entity, new NonUniformScale());

				manager.SetName(entity, "EdgeHandle [" + edge.vertexA + "," + edge.vertexB + "]");
			}
			entities.Dispose();

			manager.DestroyEntity(prefabEntity);
			#endregion

			EdgeHandleUpdateSystem.RefreshAll();
			loaded = true;
		}
		#endregion

		#region

		#region Create
		/// <summary> Creates a new entity with a copy of the original component </summary>
		public static EdgeHandleData CreateCopy(EdgeHandleData original)
		{
			EntityManager manager = World.Active.EntityManager;

			Entity newEntity = manager.Instantiate(original.entity);

			EdgeHandleData result = new EdgeHandleData()
			{
				entity = newEntity,
				positionA = original.positionA,
				positionB = original.positionB,
				vertexIDA = original.vertexIDA,
				vertexIDB = original.vertexIDB,
				center = original.center,
				dirty = true
			};

			manager.SetComponentData(newEntity, result);
			return result;
		}

		public static EdgeHandleData Create(VertexHandleData vertexHandleA, VertexHandleData vertexHandleB)
		{
			EntityManager manager = World.Active.EntityManager;

			Entity newEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(edgeHandlePrefab, World.Active);

			EdgeHandleData edgeHandleData = new EdgeHandleData()
			{
				entity = newEntity,
				positionA = vertexHandleA.globalPosition,
				positionB = vertexHandleB.globalPosition,
				vertexIDA = vertexHandleA.vertexID,
				vertexIDB = vertexHandleB.vertexID,
				dirty = true
			};
			manager.SetComponentData(newEntity, edgeHandleData);

			manager.AddComponent<NonUniformScale>(newEntity);
			manager.RemoveComponent<Prefab>(newEntity);
			manager.SetName(newEntity, "New Edge Handle [" + edgeHandleData.vertexIDA + ", " + edgeHandleData.vertexIDB + "]");
			return edgeHandleData;
		}
		#endregion
		#endregion

		private struct Edge
		{
			public int vertexA;
			public int vertexB;

			public Edge(int vertexA, int vertexB)
			{
				this.vertexA = vertexA;
				this.vertexB = vertexB;
			}

			public bool Equals(Edge other)
			{
				return (vertexA == other.vertexA && vertexB == other.vertexB)
				|| (vertexA == other.vertexB && vertexB == other.vertexA);
			}
		}
	}
}