using System;
using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Rendering;
using Unity.Transforms;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	[UpdateInGroup(typeof(PresentationSystemGroup))]
	[UpdateAfter(typeof(RenderMeshSystemV2))]
	[AlwaysUpdateSystem]
	[ExecuteInEditMode]
	public class HandleRenderSystem : ComponentSystem
	{
		/// <summary> Reserved for RigController </summary>
		public static float handleSizeMultiplier;
		private static bool refreshHandleColors = true;

		public static void RefreshHandleColors() { refreshHandleColors = true; }
		protected override void OnCreate()
		{
			CreateBatchBuffers();
			LoadTriangleAssets();
			LoadEdgeAssets();
			LoadVertexAssets();
		}

		public static bool renderWithJobs = true;
		protected override void OnUpdate()
		{
			if (!renderWithJobs)
			{
				RenderVertices();
				RenderEdges();
				RenderTriangles();
			}
			else
			{
				RenderVerticesWithJobs();
				RenderEdgesWithJobs();
				RenderTrianglesWithJobs();
			}

			if (refreshHandleColors)
			{
				// var vertexJob = new RefreshVertexHandleColorsJob()
				// {
				// 	defaultColor = SelectableData.defaultColor,
				// 	backgroundColor = SelectableData.backgroundColor,
				// 	handleMode = Handles.mode
				// }.Schedule(this);

				// var edgeJob = new RefreshEdgeHandleColorsJob()
				// {
				// 	defaultColor = SelectableData.defaultColor,
				// 	backgroundColor = SelectableData.backgroundColor,
				// 	handleMode = Handles.mode
				// }.Schedule(this);

				// var triangleJob = new RefreshTriangleHandleColorsJob()
				// {
				// 	defaultColor = SelectableData.defaultColor,
				// 	backgroundColor = SelectableData.backgroundColor,
				// 	handleMode = Handles.mode
				// }.Schedule(this);

				// vertexJob.Complete();
				// edgeJob.Complete();
				// triangleJob.Complete();

				Entities.WithAll<SelectableData, VertexHandleData>().ForEach((Entity entity, ref SelectableData selectable) =>
				{
					if (Handles.mode == HandleMode.Vertices)
					{
						EntityManager.SetComponentData(entity, new SelectableData(SelectableData.defaultColor));
					}
					else
					{
						EntityManager.SetComponentData(entity, new SelectableData(SelectableData.backgroundColor));
					}
				});

				Entities.WithAll<SelectableData, EdgeHandleData>().ForEach((Entity entity, ref SelectableData selectable) =>
				{
					if (Handles.mode == HandleMode.Edges)
					{
						EntityManager.SetComponentData(entity, new SelectableData(SelectableData.defaultColor));
					}
					else
					{
						EntityManager.SetComponentData(entity, new SelectableData(SelectableData.backgroundColor));
					}
				});

				Entities.WithAll<SelectableData, TriangleHandleData>().ForEach((Entity entity, ref SelectableData selectable) =>
				{
					if (Handles.mode == HandleMode.Triangles)
					{
						EntityManager.SetComponentData(entity, new SelectableData(SelectableData.defaultColor));
					}
					else
					{
						EntityManager.SetComponentData(entity, new SelectableData(SelectableData.backgroundColor));
					}
				});

				refreshHandleColors = false;
			}

		}


		#region Vertices
		private Material vertexMaterial;
		private Mesh vertexMesh;
		private MaterialPropertyBlock vertexPropertyBlock;
		private void LoadVertexAssets()
		{
			vertexMaterial = Resources.Load<Material>("VertexHandleMaterial");
			vertexMesh = Primitives.IcoSphere2;
			vertexPropertyBlock = new MaterialPropertyBlock();
		}

		protected void RenderVertices()
		{
			List<Vector4> colors = new List<Vector4>();
			List<Matrix4x4> matrices = new List<Matrix4x4>();
			Entities.WithAll<VertexHandleData, SelectableData>().ForEach((Entity entity, ref VertexHandleData vertexHandle, ref SelectableData selectable) =>
			{
				colors.Add(selectable.color);

				var matrix = Matrix4x4.TRS(
					vertexHandle.globalPosition,
					Quaternion.identity,
					Vector3.one * VRModelConfig.singleton.vertexHandleSize);
				matrices.Add(matrix);
			});


			RenderInstanced(vertexMesh, vertexMaterial, matrices.ToArray(), new MaterialProperty("_Color", colors.ToArray()));
		}

		[BurstCompile]
		public struct RenderVerticesJob : IJobForEachWithEntity<VertexHandleData, SelectableData>
		{
			[ReadOnly] public float handleSize;
			[ReadOnly] public HandleMode handleMode;
			[WriteOnly] public NativeArray<Matrix4x4> matrices;
			[WriteOnly] public NativeArray<Vector4> colors;

			public void Execute(Entity entity, int index, [ReadOnly] ref VertexHandleData vertexHandle, [ReadOnly]  ref SelectableData selectable)
			{
				colors[index] = selectable.color;

				matrices[index] = Matrix4x4.TRS(
					vertexHandle.globalPosition,
					quaternion.identity,
					new float3(handleSize, handleSize, handleSize)
				);
			}
		}

		public void RenderVerticesWithJobs()
		{
			int vertexCount = EntityManager.CreateEntityQuery(typeof(VertexHandleData), typeof(SelectableData)).CalculateEntityCount();

			NativeArray<Vector4> colors = new NativeArray<Vector4>(vertexCount, Allocator.TempJob);
			NativeArray<Matrix4x4> matrices = new NativeArray<Matrix4x4>(vertexCount, Allocator.TempJob);
			RenderVerticesJob vertexJob = new RenderVerticesJob()
			{
				handleSize = VRModelConfig.singleton.vertexHandleSize * handleSizeMultiplier,
				handleMode = Handles.mode,
				matrices = matrices,
				colors = colors
			};

			JobHandle jobHandle = vertexJob.Schedule(this);
			jobHandle.Complete();

			var colorProperty = new MaterialProperty("_Color", colors.ToArray());
			RenderInstanced(vertexMesh, vertexMaterial, matrices.ToArray(), colorProperty);

			colors.Dispose();
			matrices.Dispose();
		}
		#endregion

		#region Edges
		private Material edgeMaterial;
		private Mesh edgeMesh;
		private MaterialPropertyBlock edgePropertyBlock;
		private void LoadEdgeAssets()
		{
			edgeMaterial = Resources.Load<Material>("EdgeHandleMaterial");
			edgeMesh = Primitives.Cube;
			edgePropertyBlock = new MaterialPropertyBlock();
		}


		protected void RenderEdges()
		{
			List<Vector4> colors = new List<Vector4>();
			List<Matrix4x4> matrices = new List<Matrix4x4>();
			Entities.WithAll<EdgeHandleData, SelectableData, NonUniformScale, Rotation>().ForEach((Entity entity, ref EdgeHandleData edgeHandle, ref SelectableData selectable, ref NonUniformScale scale, ref Rotation rotation) =>
			{
				colors.Add(selectable.color);

				var matrix = Matrix4x4.TRS(
					edgeHandle.center,
					rotation.Value,
					scale.Value);
				matrices.Add(matrix);
			});

			var colorProperty = new MaterialProperty("_Color", colors.ToArray());
			RenderInstanced(edgeMesh, edgeMaterial, matrices.ToArray(), colorProperty);
		}

		[BurstCompile]
		public struct RenderEdgesJob : IJobForEachWithEntity<EdgeHandleData, SelectableData, NonUniformScale, Rotation>
		{

			[ReadOnly] public HandleMode handleMode;
			[WriteOnly] public NativeArray<Matrix4x4> matrices;
			[WriteOnly] public NativeArray<Vector4> colors;

			public void Execute(Entity entity, int index, [ReadOnly] ref EdgeHandleData edgeHandle, [ReadOnly]  ref SelectableData selectable, [ReadOnly]  ref NonUniformScale scale, [ReadOnly]  ref Rotation rotation)
			{
				colors[index] = selectable.color;

				matrices[index] = Matrix4x4.TRS(
					edgeHandle.center,
					rotation.Value,
					scale.Value
				);
			}
		}

		private void RenderEdgesWithJobs()
		{
			int edgeCount = EntityManager.CreateEntityQuery(typeof(EdgeHandleData), typeof(SelectableData), typeof(NonUniformScale), typeof(Rotation)).CalculateEntityCount();

			NativeArray<Vector4> colors = new NativeArray<Vector4>(edgeCount, Allocator.TempJob);
			NativeArray<Matrix4x4> matrices = new NativeArray<Matrix4x4>(edgeCount, Allocator.TempJob);
			RenderEdgesJob edgeJob = new RenderEdgesJob()
			{
				handleMode = Handles.mode,
				matrices = matrices,
				colors = colors,
			};

			JobHandle jobHandle = edgeJob.Schedule(this);
			jobHandle.Complete();

			var colorProperty = new MaterialProperty("_Color", colors.ToArray());
			RenderInstanced(edgeMesh, edgeMaterial, matrices.ToArray(), colorProperty);

			colors.Dispose();
			matrices.Dispose();
		}
		#endregion

		#region Triangles
		private Material triangleMaterial;
		private Mesh triangleMesh;
		private MaterialPropertyBlock trianglePropertyBlock;
		private void LoadTriangleAssets()
		{
			triangleMaterial = Resources.Load<Material>("TriangleHandleMaterial");
			triangleMesh = Resources.Load<Mesh>("TriangleHandleMesh");
			trianglePropertyBlock = new MaterialPropertyBlock();
		}

		protected void RenderTriangles()
		{
			List<Vector4> positionsA = new List<Vector4>();
			List<Vector4> positionsB = new List<Vector4>();
			List<Vector4> positionsC = new List<Vector4>();

			List<Vector4> colors = new List<Vector4>();

			List<Matrix4x4> matrices = new List<Matrix4x4>();

			// Selected Entities
			Entities.WithAll<TriangleHandleData, Rotation, SelectableData>().ForEach((Entity entity, ref TriangleHandleData triangleData, ref SelectableData selectable) =>
			{
				positionsA.Add((Vector3)triangleData.positionA);
				positionsB.Add((Vector3)triangleData.positionB);
				positionsC.Add((Vector3)triangleData.positionC);

				colors.Add(selectable.color);

				Vector3 center = triangleData.center;
				Matrix4x4 matrix = Matrix4x4.TRS(center, Quaternion.identity, Vector3.one);
				matrices.Add(matrix);
			});

			if (matrices.Count > 0)
			{
				List<MaterialProperty> properties = new List<MaterialProperty>();
				properties.Add(new MaterialProperty("_Pos0", positionsA.ToArray()));
				properties.Add(new MaterialProperty("_Pos1", positionsB.ToArray()));
				properties.Add(new MaterialProperty("_Pos2", positionsC.ToArray()));
				properties.Add(new MaterialProperty("_Color", colors.ToArray()));

				RenderInstanced(triangleMesh, triangleMaterial, matrices.ToArray(), properties.ToArray());
				// Graphics.DrawMeshInstanced(triangleMesh, 0, triangleMaterial, matrices, trianglePropertyBlock);
			}
		}

		[BurstCompile]
		public struct RenderTrianglesJob : IJobForEachWithEntity<TriangleHandleData, SelectableData>
		{
			[ReadOnly] public HandleMode handleMode;
			[WriteOnly] public NativeArray<Matrix4x4> matrices;
			[WriteOnly] public NativeArray<Vector4> colors;

			[WriteOnly] public NativeArray<Vector4> positions0;
			[WriteOnly] public NativeArray<Vector4> positions1;
			[WriteOnly] public NativeArray<Vector4> positions2;

			public void Execute(Entity entity, int index, [ReadOnly] ref TriangleHandleData triangleHandle, [ReadOnly]  ref SelectableData selectable)
			{
				colors[index] = selectable.color;

				matrices[index] = Matrix4x4.TRS(
					triangleHandle.center,
					quaternion.identity,
					Vector3.one
				);

				positions0[index] = (Vector3)triangleHandle.positionA;
				positions1[index] = (Vector3)triangleHandle.positionB;
				positions2[index] = (Vector3)triangleHandle.positionC;
			}
		}

		public void RenderTrianglesWithJobs()
		{
			int triangleCount = EntityManager.CreateEntityQuery(typeof(TriangleHandleData), typeof(SelectableData)).CalculateEntityCount();

			NativeArray<Matrix4x4> matrices = new NativeArray<Matrix4x4>(triangleCount, Allocator.TempJob);
			NativeArray<Vector4> colors = new NativeArray<Vector4>(triangleCount, Allocator.TempJob);
			NativeArray<Vector4> positions0 = new NativeArray<Vector4>(triangleCount, Allocator.TempJob);
			NativeArray<Vector4> positions1 = new NativeArray<Vector4>(triangleCount, Allocator.TempJob);
			NativeArray<Vector4> positions2 = new NativeArray<Vector4>(triangleCount, Allocator.TempJob);
			RenderTrianglesJob triangleJob = new RenderTrianglesJob()
			{
				handleMode = Handles.mode,
				matrices = matrices,
				colors = colors,
				positions0 = positions0,
				positions1 = positions1,
				positions2 = positions2
			};

			JobHandle jobHandle = triangleJob.Schedule(this);
			jobHandle.Complete();

			MaterialProperty[] properties = new MaterialProperty[] {
			new MaterialProperty("_Color", colors.ToArray()),
			new MaterialProperty("_Pos0", positions0.ToArray()),
			new MaterialProperty("_Pos1", positions1.ToArray()),
			new MaterialProperty("_Pos2", positions2.ToArray())
		};

			RenderInstanced(triangleMesh, triangleMaterial, matrices.ToArray(), properties);

			colors.Dispose();
			matrices.Dispose();
			positions0.Dispose();
			positions1.Dispose();
			positions2.Dispose();
		}
		#endregion

		#region Shared
		private Matrix4x4[] matrixBuffer;
		private MaterialPropertyBlock propertyBlock;
		private Vector4[] propertyValuesBuffer;
		private int batchSize = 1023;

		private void CreateBatchBuffers()
		{
			matrixBuffer = new Matrix4x4[batchSize];
			propertyBlock = new MaterialPropertyBlock();
			propertyValuesBuffer = new Vector4[batchSize];
		}
		private void RenderInstanced(Mesh mesh, Material material, Matrix4x4[] matrices, params MaterialProperty[] materialProperties)
		{
			for (int i = 0; i < matrices.Length; i += batchSize)
			{
				if (i + batchSize > matrices.Length)
				{
					batchSize = matrices.Length - i;
				}

				Array.Copy(matrices, i, matrixBuffer, 0, batchSize);
				// for (int j = 0; j < batchSize; j++)
				// {
				// 	matrixBuffer[j] = matrices[i + j];
				// }

				// Set all properties
				foreach (var property in materialProperties)
				{
					Array.Copy(property.values, i, propertyValuesBuffer, 0, batchSize);

					// for (int j = 0; j < batchSize; j++)
					// {
					// 	propertyValuesBuffer[j] = property.values[i + j];
					// }
					propertyBlock.SetVectorArray(property.name, propertyValuesBuffer);
				}

				Graphics.DrawMeshInstanced(mesh, 0, material, matrixBuffer, batchSize, propertyBlock);
			}
			batchSize = 1023; // reset the batchsize
		}

		private struct MaterialProperty
		{
			public MaterialProperty(string _name, Vector4[] _values)
			{
				name = _name;
				values = _values;
			}
			public string name;
			public Vector4[] values;
		}
		#endregion

		#region Refresh Color Jobs
		[BurstCompile]
		public struct RefreshVertexHandleColorsJob : IJobForEach<SelectableData, VertexHandleData>
		{
			public HandleMode handleMode;
			public Color defaultColor;
			public Color backgroundColor;
			public void Execute([WriteOnly] ref SelectableData selectable, [ReadOnly] ref VertexHandleData vertexHandle)
			{
				if (handleMode == HandleMode.Vertices)
				{
					selectable.color = defaultColor;
				}
				else
				{
					selectable.color = backgroundColor;
				}
			}
		}

		[BurstCompile]
		public struct RefreshEdgeHandleColorsJob : IJobForEach<SelectableData, EdgeHandleData>
		{
			public HandleMode handleMode;
			public Color defaultColor;
			public Color backgroundColor;
			public void Execute([WriteOnly] ref SelectableData selectable, [ReadOnly] ref EdgeHandleData edgeHandle)
			{
				if (handleMode == HandleMode.Edges)
				{
					selectable.color = defaultColor;
				}
				else
				{
					selectable.color = backgroundColor;
				}
			}
		}


		[BurstCompile]
		public struct RefreshTriangleHandleColorsJob : IJobForEach<SelectableData, TriangleHandleData>
		{
			public HandleMode handleMode;
			public Color defaultColor;
			public Color backgroundColor;
			public void Execute([WriteOnly] ref SelectableData selectable, [ReadOnly] ref TriangleHandleData triangleHandle)
			{
				if (handleMode == HandleMode.Triangles)
				{
					selectable.color = defaultColor;
				}
				else
				{
					selectable.color = backgroundColor;
				}
			}
		}
		#endregion
	}
}
