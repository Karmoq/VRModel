using System.ComponentModel;
using System.Collections.Generic;
using KAR.VRModel.Core;
using UnityEngine;
using KAR.VRModel.Core.Meshes;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MeshController : MonoBehaviour
{
	public SubModelController subModelController;

	private Mesh mesh => subModelController?.mesh;

	#region Indexed SubmodelController List
#if ECS

	public int meshIndex;

	public Mesh GetMesh()
	{
		return subModelController.mesh;
	}
#endif
	#endregion


	#region Static
	private static List<VertexAddress> dirtyIndices = new List<VertexAddress>();
	private static List<MeshVertexPosition> dirtyGlobalVertexPositions = new List<MeshVertexPosition>();

	public static List<VertexAddress> GetDirtyIndices() => dirtyIndices;

	/// <summary> Returns all vertex positions of all meshcontrollers in the scene </summary>
	public static List<MeshVertexPosition> GetMeshVertexPositions()
	{
		List<MeshVertexPosition> result = new List<MeshVertexPosition>();
		foreach (var meshController in indexedControllers.Values)
		{
			Vector3[] vertices = meshController.GetMesh().vertices;
			for (int i = 0; i < vertices.Length; i++)
			{
				var address = new VertexAddress(meshController.meshIndex, i);
				result.Add(new MeshVertexPosition(address, vertices[i] + meshController.transform.position));
			}
		}
		return result;
	}

	/// <summary> Returns all dirty vertex positions of all meshcontrollers in the scene </summary>
	public static List<MeshVertexPosition> GetDirtyMeshVertexPositions()
	{
		return dirtyGlobalVertexPositions;
	}


	#region Visibility
	public static bool showVertices = false; // Show Vertices
	public static bool showEdges = false; // Show Edges
	public static bool showTriangles = false; // Show Faces

	public static bool editVertices = true; // Allow editing ertices
	public static bool editEdges = false; // Allow editing edges
	public static bool editTriangles = false; // Allow editing faces
	#endregion

	#region MeshControllers
	private static int nextMeshIndex = 0;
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
		int index = nextMeshIndex++;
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
	#endregion

	private DirtySystem dirtySystem => World.Active.GetExistingSystem<DirtySystem>();
	private Dictionary<int, Vector3> positionCache = new Dictionary<int, Vector3>(); // Used for updating the mesh itself

	public bool dirty = false;

	/// <summary> Adds the global position of the vertex with index i</summary>
	public void SetVertex(int i, Vector3 globalPosition)
	{
		dirty = true;
		positionCache.Add(i, globalPosition);

		VertexAddress vertexAddress = new VertexAddress(meshIndex, i);
		dirtyIndices.Add(vertexAddress);
		dirtyGlobalVertexPositions.Add(new MeshVertexPosition(vertexAddress, globalPosition));
	}

	public void LateUpdate()
	{
		UpdateMesh();

		dirtyIndices.Clear();
		dirtyGlobalVertexPositions.Clear();
	}

	private void UpdateMesh()
	{
		// Update the Mesh itself
		if (dirty)
		{
			Vector3[] vertices = mesh.vertices;
			foreach (var entry in positionCache)
			{
				vertices[entry.Key] = entry.Value - transform.position; // we have to subtract the position of the mesh controller as the vertex position in the mesh is local space and not global space
			}

			mesh.vertices = vertices;

			positionCache.Clear();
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


/// <summary> A combination of a meshIndex and a vertex Index </summary>
public struct VertexAddress
{
	[Unity.Collections.ReadOnly] public int meshIndex;
	[Unity.Collections.ReadOnly] public int vertexIndex;

	public VertexAddress(int meshIndex, int vertexIndex)
	{
		this.meshIndex = meshIndex;
		this.vertexIndex = vertexIndex;
	}
}

/// <summary> A representation of a vertexAddress and a globalPosition </summary>
public struct MeshVertexPosition
{
	[Unity.Collections.ReadOnly] public VertexAddress address;
	[Unity.Collections.ReadOnly] public Unity.Mathematics.float3 globalPosition;

	public MeshVertexPosition(VertexAddress address, float3 globalPosition)
	{
		this.address = address;
		this.globalPosition = globalPosition;
	}
}