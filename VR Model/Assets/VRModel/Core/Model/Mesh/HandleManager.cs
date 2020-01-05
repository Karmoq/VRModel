using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes.Handles
{
	public abstract class HandleManager : MonoBehaviour
	{

		public static int maxLoadFrameTimer = 5;
		public MeshController meshController;
		public int meshID => meshController.meshID;

		protected static EntityManager manager => World.DefaultGameObjectInjectionWorld.EntityManager;

		[Sirenix.OdinInspector.ReadOnly] protected bool loaded = false;

		public static T CreateManager<T>(MeshController _meshController) where T : HandleManager
		{
			T result = _meshController.gameObject.AddComponent<T>();
			result.meshController = _meshController;
			return result;
		}

		public abstract void Enable();
		public abstract void Disable();
	}
}