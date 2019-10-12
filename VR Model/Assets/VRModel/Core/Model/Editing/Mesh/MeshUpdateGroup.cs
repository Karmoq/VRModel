using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using UnityEngine.PlayerLoop;
using Unity.Transforms;

[UpdateAfter(typeof(TransformSystemGroup))]
public class MeshUpdateGroup : ComponentSystemGroup { }
