using System.Collections.Generic;
using UnityEngine;

public class VoxelGrid {
    const float VOXEL_SIZE = 4; 
    public Vector3Int Bounds { get => bounds; private set => bounds = value; }
    public List<Vector3Int> RoomCenter { get => roomCenter; private set => roomCenter = value; }

    Vector3Int bounds;
    Voxel[] grid;
    List<Vector3Int> roomCenter;
    public VoxelGrid (int xz_bounds, int y_bounds) {
        this.bounds = new Vector3Int(xz_bounds, y_bounds, xz_bounds);
        grid = new Voxel[xz_bounds*y_bounds*xz_bounds];
    }

    public void GenerateRoom(int roomCount) {
        roomCenter = new List<Vector3Int>(roomCount);
        for (int i = 0; i < roomCount; i++) {
            RoomGenerator.GenerateRoom(this, 50);
        }
    }

    int GetIndex(int x, int y, int z) {
        return x + (y * bounds.x) + (z * bounds.x * bounds.y);
    }
    public Voxel GetVoxel (int x, int y, int z) {
        return grid[GetIndex(x, y, z)];
    }

    public void SetVoxelType (int x, int y, int z, VOXEL_TYPE type) {
        grid[GetIndex(x, y, z)].SetType(type);
    }

    public float voxelSize = 4f;

    public Vector3 GridToWorld(int x, int y, int z) {
        float halfX = (bounds.x - 1) * 0.5f * VOXEL_SIZE;
        float halfY = (bounds.y - 1) * 0.5f * VOXEL_SIZE;
        float halfZ = (bounds.z - 1) * 0.5f * VOXEL_SIZE;

        return new Vector3(
            (x * VOXEL_SIZE) - halfX,
            (y * VOXEL_SIZE) - halfY,
            (z * VOXEL_SIZE) - halfZ
        );
    }

    public bool IsInBounds(int x, int y, int z) {
        return x >= 0 && x < bounds.x &&
               y >= 0 && y < bounds.y &&
               z >= 0 && z < bounds.z;
    }
}
