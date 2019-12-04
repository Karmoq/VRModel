using System.Collections.Generic;
using KAR.VRModel.Core.Meshes.Handles;
using KAR.VRModel.Core.Meshes;
using UnityEngine;

namespace KAR.VRModel.Tools.Meshes
{
	public class MeshCutTool : MeshTool
	{
		public GameObject physicsEntityPrefabObject;


		/// <summary> Cuts the mesh at the physics handle with the rigidbodyindex </summary>
		public static List<int> Cut(int rigidbodyIndex)
		{
			var cutPoints = GetCutPoints(rigidbodyIndex); // Get all points where the mesh should be split

			MeshPart cutPart = new MeshPart();
			cutPart.Cut(cutPoints);


			List<int> meshIDs = cutPart.GetMeshIDs();
			MeshUpdateSystem.SetMeshesDirty(meshIDs);
			return meshIDs;
		}

		public static List<EdgecastHit> GetCutPoints(int rigidbodyIndex)
		{
			List<EdgecastHit> result = new List<EdgecastHit>();
			List<MeshEdge> allEdges = MeshEdge.GetAll();
			List<EdgecastHit> edgeHits = Edgecast.GetEdgeCastHits(allEdges);

			foreach (var hit in edgeHits)
			{
				if (hit.isHit && hit.hitInfo.RigidBodyIndex == rigidbodyIndex)
				{
					result.Add(hit);
				}
			}
			return result;
		}


	}
}