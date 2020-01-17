using System.Collections;
using System.Collections.Generic;
using KAR.VRModel.Core.Meshes;
using Unity.Entities;
using UnityEngine;

[UpdateBefore(typeof(VertexUpdateSystem))]
public class ToolSystemGroup : ComponentSystemGroup { }
