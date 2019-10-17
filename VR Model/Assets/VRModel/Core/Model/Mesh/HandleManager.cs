using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Core.Meshes
{
	public abstract class HandleManager : MonoBehaviour
	{
		public SubModelController subModelController;
		public MeshController meshController => subModelController?.meshController;

		protected EntityManager manager => World.Active.EntityManager;

		[Sirenix.OdinInspector.ReadOnly] protected bool loaded = false;

		public static T Create<T>(SubModelController _submodelController) where T : HandleManager
		{
			T result = _submodelController.gameObject.AddComponent<T>();
			result.subModelController = _submodelController;
			return result;
		}

		public abstract void Enable();
		public abstract void Disable();

		protected abstract void Load(Mesh mesh);


	}
}