using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;


namespace KAR.VRModel.Core.Meshes.Handles
{
	[System.Serializable]
	public struct SelectableData : IComponentData
	{
		public SelectState state;

		public SelectableData(SelectState state) : this()
		{
			this.state = state;
		}
	}

	public class Selectable : MonoBehaviour, IConvertGameObjectToEntity
	{
		public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
		{
			dstManager.AddComponentData(entity, new SelectableData());
		}
	}

	public enum SelectState
	{
		None,
		Selected,
		Hovered,
	}
}