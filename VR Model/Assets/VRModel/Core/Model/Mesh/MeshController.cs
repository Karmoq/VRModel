using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using KAR.VRModel.Core.Meshes.Handles;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.VRModel.Core.Meshes
{
	public class MeshController : MonoBehaviour
	{
		public SubModelController subModelController;

		private Mesh mesh => subModelController?.mesh;

		public void LateUpdate()
		{
		}

		public void OnDestroy()
		{
			indexedControllers.Remove(meshID);
		}



		#region Indexed SubmodelController List
		public int meshID;
		public Mesh GetMesh()
		{
			return subModelController.mesh;
		}
		#endregion

		#region MeshControllers
		private static Dictionary<int, MeshController> indexedControllers = new Dictionary<int, MeshController>();
		public static MeshController Create(SubModelController subModelController)
		{
			MeshController result = subModelController.gameObject.AddComponent<MeshController>();
			subModelController.meshController = result;
			result.subModelController = subModelController;
			result.meshID = AddMeshController(result);
			return result;
		}

		private static int AddMeshController(MeshController meshController)
		{
			int instanceID = meshController.mesh.GetInstanceID();
			indexedControllers.Add(instanceID, meshController);
			return instanceID;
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



		#region Editor
#if UNITY_EDITOR
		public static void OnControlPanelGUI()
		{
			EditorGUILayout.LabelField("MeshController settings");
			using (new EditorGUI.IndentLevelScope())
			{

				using (new EditorGUI.IndentLevelScope())
				{
					using (new EditorGUI.IndentLevelScope())
					{
						foreach (var entry in indexedControllers)
						{
							EditorGUILayout.LabelField(entry.Value.name);
							using (new EditorGUI.IndentLevelScope())
							{
								Mesh mesh = entry.Value.mesh;
								EditorGUILayout.LabelField("" + mesh.GetInstanceID());
								EditorGUILayout.LabelField("" + entry.Key);
							}
						}
					}
				}
			}
		}
#endif


		#endregion
	}
}