using System.Collections.Generic;
using Unity.Entities;
using Unity.Rendering;
using Unity.Transforms;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	[UpdateInGroup(typeof(PresentationSystemGroup))]
	[UpdateAfter(typeof(RenderMeshSystemV2))]
	[AlwaysUpdateSystem]
	public class HandleRenderSystem : ComponentSystem
	{
		public Color selectedColor;
		public Color defaultColor;

		protected override void OnCreate()
		{
			LoadTriangleAssets();
			LoadEdgeAssets();
			LoadVertexAssets();
		}

		protected override void OnUpdate()
		{
			defaultColor = VRModelConfig.singleton.defaultHandleColor;
			selectedColor = VRModelConfig.singleton.selectedHandleColor;

			RenderVertices();
			RenderEdges();
			RenderTriangles();
		}


		#region Vertices
		private Material vertexMaterial;
		private Mesh vertexMesh;
		private MaterialPropertyBlock vertexPropertyBlock;
		private void LoadVertexAssets()
		{
			vertexMaterial = Resources.Load<Material>("VertexHandleMaterial");
			vertexMesh = Resources.Load<Mesh>("VertexHandleMesh");
			vertexPropertyBlock = new MaterialPropertyBlock();
		}

		protected void RenderVertices()
		{
			if (Handles.mode == HandleMode.Vertices)
			{
				List<Vector4> colors = new List<Vector4>();
				List<Matrix4x4> matrices = new List<Matrix4x4>();
				Entities.WithAll<VertexHandleData, SelectedData>().ForEach((Entity entity, ref VertexHandleData vertexHandle) =>
				{
					colors.Add(selectedColor);
					var matrix = Matrix4x4.TRS(
						vertexHandle.globalPosition,
						Quaternion.identity,
						Vector3.one * VRModelConfig.singleton.vertexHandleSize);
					matrices.Add(matrix);
				});

				Entities.WithAll<VertexHandleData>().WithNone<SelectedData>().ForEach((Entity entity, ref VertexHandleData vertexHandle) =>
				{
					colors.Add(defaultColor);

					var matrix = Matrix4x4.TRS(
						vertexHandle.globalPosition,
						Quaternion.identity,
						Vector3.one * VRModelConfig.singleton.vertexHandleSize);
					matrices.Add(matrix);
				});

				if (colors.Count != 0)
				{
					vertexPropertyBlock.SetVectorArray("_Color", colors);
				}
				Graphics.DrawMeshInstanced(vertexMesh, 0, vertexMaterial, matrices, vertexPropertyBlock);
			}
		}
		#endregion

		#region Edges
		private Material edgeMaterial;
		private Mesh edgeMesh;
		private MaterialPropertyBlock edgePropertyBlock;
		private void LoadEdgeAssets()
		{
			edgeMaterial = Resources.Load<Material>("EdgeHandleMaterial");
			edgeMesh = Resources.Load<Mesh>("EdgeHandleMesh");
			edgePropertyBlock = new MaterialPropertyBlock();
		}

		protected void RenderEdges()
		{
			if (Handles.mode == HandleMode.Edges)
			{
				List<Vector4> colors = new List<Vector4>();
				List<Matrix4x4> matrices = new List<Matrix4x4>();
				Entities.WithAll<EdgeHandleData, SelectedData, NonUniformScale, Rotation>().ForEach((Entity entity, ref EdgeHandleData edgeHandle, ref NonUniformScale scale, ref Rotation rotation) =>
				{
					colors.Add(selectedColor);
					var matrix = Matrix4x4.TRS(
						edgeHandle.center,
						rotation.Value,
						scale.Value);
					matrices.Add(matrix);
				});

				Entities.WithAll<EdgeHandleData, NonUniformScale, Rotation>().WithNone<SelectedData>().ForEach((Entity entity, ref EdgeHandleData edgeHandle, ref NonUniformScale scale, ref Rotation rotation) =>
				{
					colors.Add(defaultColor);

					var matrix = Matrix4x4.TRS(
						edgeHandle.center,
						rotation.Value,
						scale.Value);
					matrices.Add(matrix);
				});

				if (colors.Count != 0)
				{
					edgePropertyBlock.SetVectorArray("_Color", colors);
				}
				Graphics.DrawMeshInstanced(edgeMesh, 0, edgeMaterial, matrices, edgePropertyBlock);
			}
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
			if (Handles.mode == HandleMode.Triangles)
			{
				List<Vector4> positionsA = new List<Vector4>();
				List<Vector4> positionsB = new List<Vector4>();
				List<Vector4> positionsC = new List<Vector4>();

				List<Vector4> colors = new List<Vector4>();

				List<Matrix4x4> matrices = new List<Matrix4x4>();

				// Selected Entities
				Entities.WithAll<TriangleHandleData, Rotation, SelectedData>().ForEach((Entity entity, ref TriangleHandleData triangleData, ref Rotation rotation) =>
				{
					positionsA.Add((Vector3)triangleData.positionA);
					positionsB.Add((Vector3)triangleData.positionB);
					positionsC.Add((Vector3)triangleData.positionC);

					colors.Add(selectedColor);

					Vector3 center = triangleData.center;
					center += (Quaternion)rotation.Value * (Vector3.forward * 0.001f); // To avoid Z-Fighting with the actual mesh
					Matrix4x4 matrix = Matrix4x4.TRS(center, Quaternion.identity, Vector3.one);
					matrices.Add(matrix);
				});

				// Not selected entities
				Entities.WithAll<TriangleHandleData, Rotation>().WithNone<SelectedData>().ForEach((Entity entity, ref TriangleHandleData triangleData, ref Rotation rotation) =>
				{
					positionsA.Add((Vector3)triangleData.positionA);
					positionsB.Add((Vector3)triangleData.positionB);
					positionsC.Add((Vector3)triangleData.positionC);

					colors.Add(defaultColor);

					Vector3 center = triangleData.center;
					center += (Quaternion)rotation.Value * (Vector3.forward * 0.001f); // To avoid Z-Fighting with the actual mesh
					Matrix4x4 matrix = Matrix4x4.TRS(center, Quaternion.identity, Vector3.one);
					matrices.Add(matrix);
				});

				if (matrices.Count > 0)
				{
					trianglePropertyBlock.SetVectorArray("_Pos0", positionsA);
					trianglePropertyBlock.SetVectorArray("_Pos1", positionsB);
					trianglePropertyBlock.SetVectorArray("_Pos2", positionsC);
					trianglePropertyBlock.SetVectorArray("_Color", colors);

					Graphics.DrawMeshInstanced(triangleMesh, 0, triangleMaterial, matrices, trianglePropertyBlock);
				}
			}
		}
		#endregion
	}
}
