using System.Collections;
using System.Collections.Generic;
using KAR.Utility;
using UnityEngine;

namespace KAR.VRModel
{
	public abstract class ModuleConfig : ScriptableObject
	{
		public static T GetConfig<T>() where T : ModuleConfig
		{
			foreach (var config in VRModelConfig.singleton.moduleConfigs)
			{
				if (config is T)
				{
					return config as T;
				}
			}

			T result = ScriptableObjectUtility.Create<T>();
			VRModelConfig.singleton.moduleConfigs.Add(result);
			return result;
		}
	}
}