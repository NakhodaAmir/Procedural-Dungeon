using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class DungeonManager : MonoBehaviour
{
    public int xz_bounds;
    public int y_bounds;
    public GameObject floor;
    public GameObject wall_floor;
    public GameObject wall_ceiling;
    public GameObject ceiling;
    public GameObject corner_floor;
    public GameObject corner_ceiling;
    public int room_count;

    public static DungeonManager Instance { get; private set; }
    public VoxelGrid Grid { get; private set; }

    private void Awake() {
        if (Instance != null && Instance != this)
         {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Grid = new VoxelGrid(xz_bounds, y_bounds);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Grid.GenerateRoom(room_count);
        GenerateCorridor(0.0f);
        InstantiateDungeon();
    }

    // Update is called once per frame
    void Update() {
        
    }

    public void GenerateCorridor(float randomness) {
        List<Delaunay3D.Edge> delaunayEdges = Delaunay3D.Triangulate(Grid.RoomCenter);
        List<Delaunay3D.Edge> mstEdges = PrimMST.BuildMST(Grid.RoomCenter, delaunayEdges, randomness);

        foreach (var edge in mstEdges) {
            Vector3Int roomA = Grid.RoomCenter[edge.A];
            Vector3Int roomB = Grid.RoomCenter[edge.B];

            Vector3 worldA = Grid.GridToWorld(roomA.x, roomA.y, roomA.z);
            Vector3 worldB = Grid.GridToWorld(roomB.x, roomB.y, roomB.z);

            Debug.DrawLine(worldA, worldB, Color.green, 100f);
        }
    }

    public void InstantiateDungeon() {
        for (int z = 0; z < xz_bounds; z++) {
            for (int y = 0; y < y_bounds; y++) {
                for (int x = 0; x < xz_bounds; x++) {
                    switch (Grid.GetVoxel(x,y,z).Type) {
                        case VOXEL_TYPE.WALL_FLOOR:
                            Instantiate(wall_floor, Grid.GridToWorld(x, y, z), Quaternion.LookRotation(RoomGenerator.GetWallDirection(Grid, x, y, z)));
                            break;
                        case VOXEL_TYPE.WALL_CEILING:
                            Instantiate(wall_ceiling, Grid.GridToWorld(x, y, z), Quaternion.LookRotation(RoomGenerator.GetWallDirection(Grid, x, y, z)));
                            break;
                        case VOXEL_TYPE.CORNER_FLOOR:
                            Instantiate(corner_floor, Grid.GridToWorld(x, y, z), RoomGenerator.GetCornerRotation(Grid, x, y, z));
                            break;
                        case VOXEL_TYPE.CORNER_CEILING:
                            Instantiate(corner_ceiling, Grid.GridToWorld(x, y, z), RoomGenerator.GetCornerRotation(Grid, x, y, z));
                            break;
                        case VOXEL_TYPE.FLOOR:
                            Instantiate(floor, Grid.GridToWorld(x, y, z), floor.transform.rotation);
                            break;
                        case VOXEL_TYPE.CEILING:
                            Instantiate(ceiling, ceiling.transform.position + Grid.GridToWorld(x, y, z), ceiling.transform.rotation);
                            break;
                    }
                }
            }
        }
    }
}
