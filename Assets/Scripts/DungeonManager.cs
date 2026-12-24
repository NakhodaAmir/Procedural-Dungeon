using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class DungeonManager : MonoBehaviour
{
    public int xz_bounds;
    public int y_bounds;
    public int room_count;

    [SerializeField] private GameObject centerTilePrefab; // 0 walls
    [SerializeField] private GameObject wallTilePrefab;   // 1 wall (+Z)
    [SerializeField] private GameObject cornerTilePrefab; // 2 walls (+Z and -X)

    [Header("Gizmos")]
    public bool showBorder;
    public bool showEdges;
    public bool showHallway;
    public bool showRooms;

    public static DungeonManager Instance { get; private set; }
    public VoxelGrid Grid { get; private set; }

    List<Delaunay3D.Edge> mstEdges;

    private void Awake() {
        if (Instance != null && Instance != this)
         {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Grid = new VoxelGrid(xz_bounds, y_bounds, 6, 8);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Grid.GenerateRoom(room_count);
        List<Vector3Int> roomCenters = Grid.Rooms.ConvertAll(r => r.Center);
        mstEdges = PrimMST.BuildMST(roomCenters, Delaunay3D.Triangulate(roomCenters));
        foreach(var edge in mstEdges) {
            List<Vector3Int> path = AStar.FindPath(Grid, roomCenters[edge.A], roomCenters[edge.B]);
            AStar.CarvePath(Grid, path);
        }
        SpawnRooms();
    }

    public void SpawnRooms() {
        foreach (Room room in Grid.Rooms) {
            foreach (Vector3Int pos in room.Bounds.allPositionsWithin) {
                SpawnRoomTile(pos);
            }
        }
    }

    private void SpawnRoomTile(Vector3Int pos) {
        int mask = 0b0;
        if (IsWall(pos + new Vector3Int(0, 0, 1))) mask |= 0b1; // North (+Z)
        if (IsWall(pos + new Vector3Int(1, 0, 0))) mask |= 0b10; // East  (+X)
        if (IsWall(pos + new Vector3Int(0, 0, -1))) mask |= 0b100; // South (-Z)
        if (IsWall(pos + new Vector3Int(-1, 0, 0))) mask |= 0b1000; // West  (-X)

        GameObject prefab = null;
        float yRotation = 0f;

        switch (mask) {
            // 0 walls (center)
            case 0: prefab = centerTilePrefab; yRotation = 0f; break;

            // 1 wall (edge)
            case 0b1: prefab = wallTilePrefab; yRotation = 0f; break; // N
            case 0b10: prefab = wallTilePrefab; yRotation = 90f; break; // E
            case 0b100: prefab = wallTilePrefab; yRotation = 180f; break; // S
            case 0b1000: prefab = wallTilePrefab; yRotation = 270f; break; // W

            // 2 adjacent walls (corner)
            case 0b1001: prefab = cornerTilePrefab; yRotation = 90f; break; // N + W
            case 0b11: prefab = cornerTilePrefab; yRotation = 180f; break; // N + E
            case 0b110: prefab = cornerTilePrefab; yRotation = 270f; break; // E + S
            case 0b1100: prefab = cornerTilePrefab; yRotation = 0f; break; // S + W
        }

        if (prefab != null) {
            Vector3 worldPos = Grid.GridToWorld(pos);
            Instantiate(prefab, worldPos, Quaternion.Euler(0f, yRotation, 0f), transform);
        }
    }

    private bool IsWall(Vector3Int pos) {
        if (!Grid.IsInBounds(pos)) return true;
        return Grid.GetVoxel(pos).Type == VOXEL_TYPE.NONE;
    }

    void OnDrawGizmos() {
        if (Grid == null) { return;  }
        if (showBorder) {
            Gizmos.color = new Color(1f, 0, 0);
            Vector3 gridSize = new Vector3(
            Grid.Bounds.x * Grid.VOXEL_WIDTH,
            Grid.Bounds.y * Grid.VOXEL_HEIGHT,
            Grid.Bounds.z * Grid.VOXEL_WIDTH
        );
            Gizmos.DrawWireCube(Vector3.zero, gridSize);
        }
        
        if (showRooms) {
            Gizmos.color = new Color(0, 1, 0, 0.8f);
            foreach (Room room in Grid.Rooms) {
                Vector3 minWorld = Grid.GridToWorld(room.Bounds.min);
                Vector3 maxWorld = Grid.GridToWorld(room.Bounds.max - Vector3Int.one);

                Vector3 center = (minWorld + maxWorld) * 0.5f;
                Vector3 size = new Vector3(
                    room.Bounds.size.x * Grid.VOXEL_WIDTH,
                    room.Bounds.size.y * Grid.VOXEL_HEIGHT,
                    room.Bounds.size.z * Grid.VOXEL_WIDTH
                );

                Gizmos.DrawCube(center, size);
                Gizmos.DrawWireCube(center, size);
            }
        } 

        if (showEdges) {
            Gizmos.color = new Color(1, 0, 0);
            foreach (Delaunay3D.Edge edge in mstEdges) {
                Gizmos.DrawLine(Grid.GridToWorld(Grid.Rooms[edge.A].Center), Grid.GridToWorld(Grid.Rooms[edge.B].Center));
            }
        }

        if (showHallway) {
            Vector3 voxelSize = new Vector3(Grid.VOXEL_WIDTH, Grid.VOXEL_HEIGHT, Grid.VOXEL_WIDTH);

            for (int x = 0; x < Grid.Bounds.x; x++) {
                for (int y = 0; y < Grid.Bounds.y; y++) {
                    for (int z = 0; z < Grid.Bounds.z; z++) {
                        VOXEL_TYPE type = Grid.GetVoxel(x, y, z).Type;
                        if (type == VOXEL_TYPE.HALLWAY) {
                            Gizmos.color = new Color(0f, 0.5f, 1f, 0.6f);
                            Gizmos.DrawCube(Grid.GridToWorld(x, y, z), voxelSize);
                        } else if (type == VOXEL_TYPE.STAIRS) {
                            Gizmos.color = new Color(1f, 0.8f, 0f, 0.8f);
                            Gizmos.DrawCube(Grid.GridToWorld(x, y, z), voxelSize);
                        }
                    }
                }
            }
        }
    }

}
