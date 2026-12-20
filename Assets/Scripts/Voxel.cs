using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
public enum VOXEL_TYPE {
    NONE,
    WALL_FLOOR,
    WALL_CEILING,
    CORNER_FLOOR,
    CORNER_CEILING,
    FLOOR,
    CEILING,
    DOOR
}
public struct Voxel {
    public VOXEL_TYPE Type { get; private set; }
    
    public void SetType(VOXEL_TYPE type) {
        Type = type;
    }
}
