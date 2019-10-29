using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	[System.Serializable]
	public struct SelectedData : IComponentData
	{

	}

	public class Selected : MonoBehaviour, IConvertGameObjectToEntity
	{
		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{

		}
	}
}