#if UNITY_EDITOR
using UnityEditor;
#endif
using Unity.Entities;
using Unity.Transforms;
using Unity.Collections;
using UnityEngine;
using Unity.Mathematics;
using System.Collections.Generic;

namespace KAR.VRModel.Core.Meshes.Handles
{
	public class VertexHandleManager : HandleManager
	{

		private static GameObject _vertexHandlePrefab;
		public static GameObject vertexHandlePrefab
		{
			get
			{
				if (_vertexHandlePrefab == null) _vertexHandlePrefab = Resources.Load<GameObject>("VertexHandle");
				return _vertexHandlePrefab;
			}
		}

		protected void Awake()
		{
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

		#region Vertex ID Counter
		// Used to create unique vertexIDs
		private static int nextVertexID = 1;
		public static int GetNextVertexID() => nextVertexID++;
		#endregion

		#region Load
		protected override void LoadHandles(MeshController meshController)
		{
			if (vertexHandlePrefab == null) return;

			Mesh mesh = meshController.GetMesh();
			if (mesh == null) return;

			var manager = World.Active.EntityManager;

			Vector3[] vertices = mesh.vertices;

			#region Pregrouping
			// Merge all vertices with the same positions together into groups
			Dictionary<Vector3, List<int>> vertexGroups = new Dictionary<Vector3, List<int>>();
			for (int i = 0; i < vertices.Length; i++)
			{
				Vector3 position = meshController.transform.localToWorldMatrix.MultiplyPoint(vertices[i]);
				if (vertexGroups.ContainsKey(position))
				{
					vertexGroups[position].Add(i);
				}
				else
				{
					vertexGroups.Add(position, new List<int> { i });
				}
			}
			#endregion

			// Create a prefab entity for cloning
			Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(vertexHandlePrefab, World.Active);

			// Create Entities
			NativeArray<Entity> vertexHandleEntityArray = new NativeArray<Entity>(vertexGroups.Count, Allocator.Temp);
			manager.Instantiate(prefabEntity, vertexHandleEntityArray);

			int e = 0;
			foreach (var group in vertexGroups)
			{
				Entity entity = vertexHandleEntityArray[e];

				VertexHandleData vertexHandleData = new VertexHandleData();

				manager.SetComponentData(vertexHandleEntityArray[e], new VertexHandleData
				{
					entity = entity,
					vertexID = GetNextVertexID(),
					meshID = meshController.meshID,
					globalPosition = group.Key,
					dirty = true
				});

				manager.SetComponentData(entity, new Translation
				{
					Value = vertexHandleData.globalPosition
				});

				var indexBuffer = manager.AddBuffer<VertexAddressBufferElement>(entity);
				foreach (var index in group.Value)
				{
					indexBuffer.Add(new VertexAddress(meshController.meshID, index));
				}

				manager.AddComponentData<NonUniformScale>(entity, new NonUniformScale());
				manager.SetName(entity, "Vertex Handle " + vertexHandleData.vertexID);
				e++;
			}


			vertexHandleEntityArray.Dispose();

			manager.DestroyEntity(prefabEntity);
			loaded = true;

			Debug.Log("Loaded " + vertexGroups.Count + " VertexHandles");
		}
		#endregion

		#region Create
		/// <summary> Creates a new entity with a copy of the original component (except for vertexID and entity). </summary>
		public static VertexHandleData CreateCopy(VertexHandleData original, List<VertexAddress> vertexAdresses)
		{
			EntityManager manager = World.Active.EntityManager;

			Entity newEntity = manager.Instantiate(original.entity);

			VertexHandleData result = new VertexHandleData(
				newEntity,
				GetNextVertexID(),
				original.meshID,
				original.globalPosition,
				true
			);

			manager.SetComponentData(newEntity, result);

			var buffer = manager.GetBuffer<VertexAddressBufferElement>(newEntity);
			buffer.Clear();
			foreach (var address in vertexAdresses)
			{
				buffer.Add(address);
			}
			return result;
		}
		#endregion



		#region Editor
#if UNITY_EDITOR
		public void OnControlPanelUI()
		{
		}
#endif
		#endregion
	}
}