using System.ComponentModel;
using System.Collections.Generic;
using KAR.VRModel.Core;
using UnityEngine;
using KAR.VRModel.Core.Meshes;
using Unity.Entities;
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

	private static int nextIndex = 0;
	public int index;

	#region MeshControllers
	private static Dictionary<int, MeshController> indexedControllers = new Dictionary<int, MeshController>();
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
	#endregion


	#region Dirty Cache

	#endregion

	public Mesh GetMesh()
	{
		return subModelController.mesh;
	}
#endif
	#endregion
	private DirtySystem dirtySystem => World.Active.GetExistingSystem<DirtySystem>();
	private Dictionary<int, Vector3> globalPositionCache = new Dictionary<int, Vector3>(); // Used for updating the mesh itself

	public bool dirty = false;
	private static Dictionary<int, List<int>> dirtyCache = new Dictionary<int, List<int>>();

	/// <summary> Adds the global position of the vertex with index i</summary>
	public void SetVertex(int i, Vector3 globalPosition)
	{
		dirty = true;
		globalPositionCache.Add(i, globalPosition);

		if (!dirtyCache.ContainsKey(index))
		{
			dirtyCache.Add(index, new List<int>());
		}
		dirtyCache[index].Add(i);
	}

	public static Dictionary<int, List<int>> GetDirtyCache()
	{
		return dirtyCache;
	}

	public void LateUpdate()
	{
		#region Mesh
		UpdateMesh();
		#endregion
	}


	private void UpdateMesh()
	{
		// Update the Mesh itself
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
