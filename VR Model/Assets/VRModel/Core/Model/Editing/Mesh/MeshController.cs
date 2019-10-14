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
	public static bool showVertices = false; // Show Vertices
	public static bool showEdges = false; // Show Edges
	public static bool showTriangles = false; // Show Faces

	public static bool editVertices = true; // Allow editing ertices
	public static bool editEdges = false; // Allow editing edges
	public static bool editTriangles = false; // Allow editing faces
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
	#endregion


	private Dictionary<int, Vector3> globalPositionCache = new Dictionary<int, Vector3>();
	private List<MeshVertexIndex> dirtyCache = new List<MeshVertexIndex>(); // This list contains all indices of dirty vertices. This is used for dirtying edges and triangles
	public bool dirty = false;

	/// <summary> Adds the global position of the vertex with index i</summary>
	public void SetVertex(int i, Vector3 globalPosition)
	{
		dirty = true;
		globalPositionCache.Add(i, globalPosition);

		dirtyCache.Add(new MeshVertexIndex(index, i)); // Add to the dirtyCache for use in the dirty systems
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
		dirtyCache.Clear();
	}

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

[System.Serializable]
public struct MeshVertexIndex
{
	public int meshIndex;
	public int vertexIndex;

	public MeshVertexIndex(int meshIndex, int vertexIndex)
	{
		this.meshIndex = meshIndex;
		this.vertexIndex = vertexIndex;
	}
}
