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
		public Color defaultColor;
		public Color hoveredColor;
		public Color selectedColor;
		public Color backgroundColor;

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
			hoveredColor = VRModelConfig.singleton.hoveredHandleColor;
			backgroundColor = VRModelConfig.singleton.backgroundHandleColor;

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
			List<Vector4> colors = new List<Vector4>();
			List<Matrix4x4> matrices = new List<Matrix4x4>();
			Entities.WithAll<VertexHandleData, SelectableData>().ForEach((Entity entity, ref VertexHandleData vertexHandle, ref SelectableData selectable) =>
			{
				if (Handles.mode == HandleMode.Vertices)
				{
					switch (selectable.state)
					{
						case SelectState.None:
							colors.Add(defaultColor);
							break;
						case SelectState.Hovered:
							colors.Add(hoveredColor);
							break;
						case SelectState.Selected:
							colors.Add(selectedColor);
							break;
					}
				}
				else
				{
					colors.Add(backgroundColor);
				}

				var matrix = Matrix4x4.TRS(
					vertexHandle.globalPosition,
					Quaternion.identity,
					Vector3.one * VRModelConfig.singleton.vertexHandleSize);
				matrices.Add(matrix);
			});

			// if (colors.Count != 0)
			// {
			// 	vertexPropertyBlock.SetVectorArray("_Color", colors);
			// }

			RenderInstanced(vertexMesh, vertexMaterial, matrices, new MaterialProperty("_Color", colors));
			// Graphics.DrawMeshInstanced(vertexMesh, 0, vertexMaterial, matrices, vertexPropertyBlock);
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
			List<Vector4> colors = new List<Vector4>();
			List<Matrix4x4> matrices = new List<Matrix4x4>();
			Entities.WithAll<EdgeHandleData, SelectableData, NonUniformScale, Rotation>().ForEach((Entity entity, ref EdgeHandleData edgeHandle, ref SelectableData selectable, ref NonUniformScale scale, ref Rotation rotation) =>
			{
				if (Handles.mode == HandleMode.Edges)
				{
					switch (selectable.state)
					{
						case SelectState.None:
							colors.Add(defaultColor);
							break;
						case SelectState.Hovered:
							colors.Add(hoveredColor);
							break;
						case SelectState.Selected:
							colors.Add(selectedColor);
							break;
					}
				}
				else
				{
					colors.Add(backgroundColor);
				}

				var matrix = Matrix4x4.TRS(
					edgeHandle.center,
					rotation.Value,
					scale.Value);
				matrices.Add(matrix);
			});

			// Graphics.DrawMeshInstanced(edgeMesh, 0, edgeMaterial, matrices, edgePropertyBlock);

			var colorProperty = new MaterialProperty("_Color", colors);
			RenderInstanced(edgeMesh, edgeMaterial, matrices, colorProperty);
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
			Entities.WithAll<TriangleHandleData, Rotation, SelectableData>().ForEach((Entity entity, ref TriangleHandleData triangleData, ref SelectableData selectable, ref Rotation rotation) =>
			{
				positionsA.Add((Vector3)triangleData.positionA);
				positionsB.Add((Vector3)triangleData.positionB);
				positionsC.Add((Vector3)triangleData.positionC);

				if (Handles.mode == HandleMode.Triangles)
				{
					switch (selectable.state)
					{
						case SelectState.None:
							colors.Add(defaultColor);
							break;
						case SelectState.Hovered:
							colors.Add(hoveredColor);
							break;
						case SelectState.Selected:
							colors.Add(selectedColor);
							break;
					}
				}
				else
				{
					colors.Add(backgroundColor);
				}
				Vector3 center = triangleData.center;
				center += (Quaternion)rotation.Value * (Vector3.forward * 0.001f); // To avoid Z-Fighting with the actual mesh
				Matrix4x4 matrix = Matrix4x4.TRS(center, Quaternion.identity, Vector3.one);
				matrices.Add(matrix);
			});

			if (matrices.Count > 0)
			{
				List<MaterialProperty> properties = new List<MaterialProperty>();
				properties.Add(new MaterialProperty("_Pos0", positionsA));
				properties.Add(new MaterialProperty("_Pos1", positionsB));
				properties.Add(new MaterialProperty("_Pos2", positionsC));
				properties.Add(new MaterialProperty("_Color", colors));

				RenderInstanced(triangleMesh, triangleMaterial, matrices, properties.ToArray());
				// Graphics.DrawMeshInstanced(triangleMesh, 0, triangleMaterial, matrices, trianglePropertyBlock);
			}
		}
		#endregion

		#region Shared
		private static void RenderInstanced(Mesh mesh, Material material, List<Matrix4x4> matrices, params MaterialProperty[] materialProperties)
		{
			for (int i = 0; i < matrices.Count; i += 1023)
			{
				int batchSize = Mathf.Clamp(1023, 0, matrices.Count - i);

				Matrix4x4[] batchMatrices = matrices.GetRange(i, batchSize).ToArray();

				// Set all properties
				MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
				foreach (var property in materialProperties)
				{
					Vector4[] propertyValues = property.values.GetRange(i, batchSize).ToArray(); // Get the property values for this batch
					propertyBlock.SetVectorArray(property.name, propertyValues);
				}

				Graphics.DrawMeshInstanced(mesh, 0, material, batchMatrices, batchMatrices.Length, propertyBlock);
			}
		}

		private struct MaterialProperty
		{
			public MaterialProperty(string _name, List<Vector4> _values)
			{
				name = _name;
				values = _values;
			}
			public string name;
			public List<Vector4> values;
		}
		#endregion
	}
}
