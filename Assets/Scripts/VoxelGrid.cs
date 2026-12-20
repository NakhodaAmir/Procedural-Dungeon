using System.Collections.Generic;
using UnityEngine;

public class VoxelGrid {
    const float VOXEL_SIZE = 4; 
    public int Bounds { get => bounds; private set => bounds = value; }
    public List<Vector3Int> Doors { get => doors; private set => doors = value; }

    int bounds;
    Voxel[] grid;
    List<Vector3Int> doors;
    public VoxelGrid (int bounds) {
        this.bounds = bounds;
        grid = new Voxel[bounds*bounds*bounds];
        doors = new List<Vector3Int>();
    }

    public void GenerateRoom(int roomCount) {
        for (int i = 0; i < roomCount; i++) {
            RoomGenerator.GenerateRoom(this, 50);
        }
    }

    int GetIndex(int x, int y, int z) {
        return x + (y * bounds) + (z * bounds * bounds);
    }
    public Voxel GetVoxel (int x, int y, int z) {
        return grid[GetIndex(x, y, z)];
    }

    public void SetVoxelType (int x, int y, int z, VOXEL_TYPE type) {
        grid[GetIndex(x, y, z)].SetType(type);
    }

    public float voxelSize = 4f;

    public Vector3 GridToWorld(int x, int y, int z) {
        float halfOffset = (bounds - 1) * 0.5f * VOXEL_SIZE;

        return new Vector3(
            (x * VOXEL_SIZE) - halfOffset,
            (y * VOXEL_SIZE) - halfOffset,
            (z * VOXEL_SIZE) - halfOffset
        );
    }

    public bool IsInBounds(int x, int y, int z) {
        return x >= 0 && x < bounds &&
               y >= 0 && y < bounds &&
               z >= 0 && z < bounds;
    }
}
