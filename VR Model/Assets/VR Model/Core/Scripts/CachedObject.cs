using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace KAR.VRModel {
   [System.Serializable]
    public class CachedObject {
        public CachedObject(GameObject p, int ID) {
            prefab = p;
            instanceID = ID;
            originalAsset = null;
        }
        public int instanceID;
        public GameObject prefab;

        #region Saving
        public GameObject originalAsset;
        public string assetPath = "";

        public bool overwriteOriginal = false;
        #endregion
    }
}