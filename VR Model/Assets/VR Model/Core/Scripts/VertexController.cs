using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KAR.VRModel {
    public class VertexController
    {
        public Mesh currentMesh;
        public List<Vector3> vertices = new List<Vector3>();



        private void LoadMesh(Mesh mesh) {
            currentMesh = mesh;
            LoadVertices();
        }

        private void LoadVertices() {
            vertices.Clear();

            vertices.AddRange(currentMesh.vertices);
        }
    }
}