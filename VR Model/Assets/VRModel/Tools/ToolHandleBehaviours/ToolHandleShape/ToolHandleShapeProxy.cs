using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace KAR.VRModel.Tools
{
	[System.Serializable]
	public struct ToolHandleShapeData : IComponentData
	{
		public float maxDistance;
	}

	public class ToolHandleShapeProxy : MonoBehaviour, IConvertGameObjectToEntity
	{
		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{
			dstManager.AddComponentData<ToolHandleShapeData>(entity, new ToolHandleShapeData());
			dstManager.AddBuffer<HandleEntityBufferElement>(entity);
		}
	}
}