using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	[System.Serializable]
	public struct SelectableData : IComponentData
	{
		public static Color defaultColor => VRModelConfig.singleton.defaultHandleColor;
		public static Color backgroundColor => VRModelConfig.singleton.backgroundHandleColor;
		public Color color;

		public SelectableData(Color color)
		{
			this.color = color;
		}
	}

	public class Selectable : MonoBehaviour, IConvertGameObjectToEntity
	{
		public Color color => SelectableData.defaultColor;
		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{
			dstManager.AddComponentData(entity, new SelectableData(color));
		}
	}
}