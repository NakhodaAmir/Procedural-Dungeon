using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class DungeonManager : MonoBehaviour
{
    public int bounds;
    public GameObject floor;
    public GameObject wall;
    public GameObject ceiling;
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

        Grid = new VoxelGrid(bounds);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Grid.GenerateRoom(room_count);
        InstantiateDungeon();
    }

    // Update is called once per frame
    void Update() {
        
    }

    public void InstantiateDungeon() {
        for (int z = 0; z < bounds; z++) {
            for (int y = 0; y < bounds; y++) {
                for (int x = 0; x < bounds; x++) {
                    switch (Grid.GetVoxel(x,y,z).Type) {
                        case VOXEL_TYPE.WALL:
                            Vector3 direction = RoomGenerator.GetWallDirection(Grid, x, y, z);
                            if (direction != Vector3.zero) {
                                Instantiate(wall, Grid.GridToWorld(x, y, z) + direction * 1.5f, RoomGenerator.GetWallRotation(Grid, x, y, z));
                            }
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
