using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Rendering;
using Unity.Transforms;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	[UpdateInGroup(typeof(PresentationSystemGroup))]
	[UpdateAfter(typeof(RenderMeshSystemV2))]
	public class TriangleHandleRenderSystem : ComponentSystem
	{
		private Material triangleMaterial;
		private Mesh triangleMesh;
		private MaterialPropertyBlock propertyBlock;

		protected override void OnCreate()
		{
			triangleMaterial = Resources.Load<Material>("TriangleMaterial");
			triangleMesh = Resources.Load<Mesh>("TriangleMesh");
			propertyBlock = new MaterialPropertyBlock();
		}

		protected override void OnUpdate()
		{
			if (MeshController.showTriangles)
			{
				List<Vector4> positionsA = new List<Vector4>();
				List<Vector4> positionsB = new List<Vector4>();
				List<Vector4> positionsC = new List<Vector4>();

				List<Matrix4x4> matrices = new List<Matrix4x4>();

				Entities.WithAll<TriangleHandleData, Rotation>().ForEach((Entity entity, ref TriangleHandleData triangleData, ref Rotation rotation) =>
				{
					positionsA.Add((Vector3)triangleData.positionA);
					positionsB.Add((Vector3)triangleData.positionB);
					positionsC.Add((Vector3)triangleData.positionC);


					Vector3 center = triangleData.center;
					center += (Quaternion)rotation.Value * (Vector3.forward * 0.001f); // To avoid Z-Fighting with the actual mesh
					Matrix4x4 matrix = Matrix4x4.TRS(center, Quaternion.identity, Vector3.one);
					matrices.Add(matrix);
				});

				if (matrices.Count > 0)
				{
					propertyBlock.SetVectorArray("_Pos0", positionsA);
					propertyBlock.SetVectorArray("_Pos1", positionsB);
					propertyBlock.SetVectorArray("_Pos2", positionsC);

					Graphics.DrawMeshInstanced(triangleMesh, 0, triangleMaterial, matrices, propertyBlock);
				}
			}
		}
	}
}
