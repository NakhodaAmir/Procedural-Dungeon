using UnityEngine;

public struct Room {
    public BoundsInt Bounds { get; private set; }
    public Vector3Int Center { get; private set; }
    
    public Room(Vector3Int corner, Vector3Int size) {
        Bounds = new BoundsInt(corner, size);
        Center = new Vector3Int(corner.x + size.x/2, corner.y + size.y/2, corner.z + size.z / 2);
    }

    public bool Contains(Vector3Int pos) => Bounds.Contains(pos);

    public bool Intersects(Room other) {
        return Bounds.xMin < other.Bounds.xMax && Bounds.xMax > other.Bounds.xMin
            && Bounds.yMin < other.Bounds.yMax && Bounds.yMax > other.Bounds.yMin
            && Bounds.zMin < other.Bounds.zMax && Bounds.zMax > other.Bounds.zMin;
    }
}
