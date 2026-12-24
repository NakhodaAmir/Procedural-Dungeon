using System.Collections.Generic;
using UnityEngine;

public class VoxelGrid {
    public float VOXEL_WIDTH { get; private set; }
    public float VOXEL_HEIGHT { get; private set; }
    public Vector3Int Bounds { get => bounds; private set => bounds = value; }
    public List<Room> Rooms { get => rooms; private set => rooms = value; }

    Vector3Int bounds;
    Voxel[] grid;
    List<Room> rooms;
    public VoxelGrid (int xz_bounds, int y_bounds, float voxel_width, float voxel_height) {
        VOXEL_WIDTH = voxel_width;
        VOXEL_HEIGHT = voxel_height;
        this.bounds = new Vector3Int(xz_bounds, y_bounds, xz_bounds);
        grid = new Voxel[xz_bounds*y_bounds*xz_bounds];
        rooms = new List<Room>();
    }

    public void GenerateRoom(int roomCount) {
        rooms = new List<Room>(roomCount);
        for (int i = 0; i < roomCount; i++) {
            RoomGenerator.GenerateRoom(this, 50);
        }
    }

    int GetIndex(int x, int y, int z) {
        if (!IsInBounds(x, y, z)) {
            throw new System.IndexOutOfRangeException($"Voxel ({x}, {y}, {z}) is outside grid bounds {bounds}.");
        }
        return x + (y * bounds.x) + (z * bounds.x * bounds.y);
    }
    int GetIndex(Vector3Int pos) {
        return GetIndex(pos.x, pos.y, pos.z);
    }
    public Voxel GetVoxel (int x, int y, int z) {
        return grid[GetIndex(x, y, z)];
    }
    public Voxel GetVoxel(Vector3Int pos) {
        return GetVoxel(pos.x, pos.y, pos.z);
    }

    public void SetVoxelType (int x, int y, int z, VOXEL_TYPE type) {
        grid[GetIndex(x, y, z)].SetType(type);
    }
    public void SetVoxelType(Vector3Int pos, VOXEL_TYPE type) {
        grid[GetIndex(pos)].SetType(type);
    }

    public Vector3 GridToWorld(int x, int y, int z) {
        float halfX = (bounds.x - 1) * 0.5f * VOXEL_WIDTH;
        float halfY = (bounds.y - 1) * 0.5f * VOXEL_HEIGHT;
        float halfZ = (bounds.z - 1) * 0.5f * VOXEL_WIDTH;

        return new Vector3(
            (x * VOXEL_WIDTH) - halfX,
            (y * VOXEL_HEIGHT) - halfY,
            (z * VOXEL_WIDTH) - halfZ
        );
    }

    public Vector3 GridToWorld(Vector3Int pos) => GridToWorld(pos.x, pos.y, pos.z);

    public bool IsInBounds(int x, int y, int z) {
        return x >= 0 && x < bounds.x &&
               y >= 0 && y < bounds.y &&
               z >= 0 && z < bounds.z;
    }
    public bool IsInBounds(Vector3Int pos) => IsInBounds(pos.x, pos.y, pos.z);
    public float HeuristicCost(Vector3Int a, Vector3Int b) {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) + Mathf.Abs(a.z - b.z);
    }
}
