using System.Collections.Generic;
using KAR.VRModel.Core;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MeshController : MonoBehaviour
{
	public SubModelController subModelController;

	private Mesh mesh => subModelController?.mesh;


	#region Visibility
	public static bool showVertices = false;
	public static bool showEdges = false;
	public static bool showTriangles = false;

	#endregion


	#region Indexed SubmodelController List
#if ECS
	private static Dictionary<int, MeshController> indexedControllers = new Dictionary<int, MeshController>();
	private static int nextIndex = 0;
	public int index;

	public static MeshController Create(SubModelController controller)
	{
		MeshController result = controller.gameObject.AddComponent<MeshController>();
		controller.meshController = result;
		result.subModelController = controller;


		return result;
	}

	public static int AddMeshController(MeshController meshController)
	{
		int index = nextIndex++;
		indexedControllers.Add(index, meshController);
		return index;
	}

	public static MeshController GetMeshController(int index)
	{
		if (indexedControllers.ContainsKey(index))
		{
			return indexedControllers[index];
		}
		return null;
	}

	public Mesh GetMesh()
	{
		return subModelController.mesh;
	}
#endif


	private Dictionary<int, Vector3> globalPositionCache = new Dictionary<int, Vector3>();
	public bool dirty = false;

	/// <summary> Adds the global position of the vertex with index i</summary>
	public void SetVertex(int i, Vector3 globalPosition)
	{
		dirty = true;
		globalPositionCache.Add(i, globalPosition);
	}

	public void LateUpdate()
	{
		if (dirty)
		{
			Vector3[] vertices = mesh.vertices;
			foreach (var entry in globalPositionCache)
			{
				vertices[entry.Key] = entry.Value - transform.position; // we have to subtract the position of the mesh controller as the vertex position in the mesh is local space and not global space
			}

			mesh.vertices = vertices;

			globalPositionCache.Clear();
		}
	}


	#endregion


	#region Editor
#if UNITY_EDITOR


	public static void OnControlPanelGUI()
	{
		EditorGUILayout.LabelField("MeshController settings");
		using (new EditorGUI.IndentLevelScope())
		{
			showVertices = EditorGUILayout.Toggle("Show Vertices", showVertices);
			showEdges = EditorGUILayout.Toggle("Show Edges", showEdges);
			showTriangles = EditorGUILayout.Toggle("Show Triangles", showTriangles);
		}
	}
#endif


	#endregion
}
