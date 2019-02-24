using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEditor;

namespace KAR.Utility {
    public class ScriptableObjectUtility : MonoBehaviour
    {
        public static T Create<T>(string path) where T : ScriptableObject {
            T result = ScriptableObject.CreateInstance<T>();
            UnityEditor.AssetDatabase.SaveAssets();
            return result;
        }

        public static T Find<T>(string folder) where T : ScriptableObject {
            T result = null;
            string[] GUIDs = AssetDatabase.FindAssets("t:" + typeof(T).ToString(), new string[] {folder});
            if(GUIDs.Length == 0) return null;
            string assetPath = AssetDatabase.GUIDToAssetPath(GUIDs[0]);
            result = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            return result;
        }
    }
}