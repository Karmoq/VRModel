using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel {
    public class MeshUtility
    {
        public static Mesh Copy(Mesh original, string name = "") {
            Mesh result = new Mesh();
            if(string.IsNullOrEmpty(name)) result.name = original.name;
            else result.name = name;
            result.vertices = original.vertices;
            result.triangles = original.triangles;
            result.normals = original.normals;
            result.tangents = original.tangents;
            result.subMeshCount = original.subMeshCount;
            result.uv = original.uv;
            result.uv2 = original.uv2;
            result.uv3 = original.uv3;
            result.uv4 = original.uv4;
            result.uv5 = original.uv5;
            result.uv6 = original.uv6;
            result.uv7 = original.uv7;
            result.uv8 = original.uv8;
            result.colors = original.colors;
            result.boneWeights = original.boneWeights;
            result.RecalculateBounds();
            return result;
        }
    }
}