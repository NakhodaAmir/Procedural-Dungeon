using UnityEngine;

public static class RoomGenerator {
    public const int MIN_SIDE = 6;
    public const int MAX_SIDE = 12;
    public const int MAX_HEIGHT = 2;
    public static void GenerateRoom(VoxelGrid grid, int maxAttempts) {
        for (int i = 0; i < maxAttempts; i++) {
            Vector3Int size = new Vector3Int(Random.Range(MIN_SIDE, MAX_SIDE+1), MAX_HEIGHT, Random.Range(MIN_SIDE, MAX_SIDE + 1));
            Vector3Int corner = new Vector3Int(Random.Range(0, grid.Bounds - size.x+1), Random.Range(0, grid.Bounds - size.y + 1), Random.Range(0, grid.Bounds - size.z + 1));

            if (IsRoomNotCollidding(grid, corner, size)) {
                CarveRoom(grid, corner, size);
                GenerateDoors(grid, corner, size);
                return;
            }
        }
    }

    private  static bool IsRoomNotCollidding(VoxelGrid grid, Vector3Int corner, Vector3Int size) {
        for (int z = corner.z; z < corner.z + size.z; z++) {
            for (int y = corner.y; y < corner.y + size.y; y++) {
                for (int x = corner.x; x < corner.x + size.x; x++) {
                    if (grid.GetVoxel(x, y, z).Type != VOXEL_TYPE.NONE) {
                        return false;
                    }
                }
            }
        }
        return true;
    }

    private static void CarveRoom(VoxelGrid grid, Vector3Int corner, Vector3Int size) {
        for (int z = corner.z; z < corner.z + size.z; z++) {
            for (int y = corner.y; y < corner.y + size.y; y++) {
                for (int x = corner.x; x < corner.x + size.x; x++) {
                    bool isFloor = y == corner.y;
                    bool isCeiling = y == corner.y + size.y - 1;
                    bool isWall = x == corner.x || x == corner.x + size.x - 1 || z == corner.z || z == corner.z + size.z - 1;

                    VOXEL_TYPE type;
                    if (isWall) {
                        type = VOXEL_TYPE.WALL;  
                    } else if (isCeiling) {
                        type = VOXEL_TYPE.CEILING;
                    } else if (isFloor) {
                        type = VOXEL_TYPE.FLOOR;
                    } else {
                        type = VOXEL_TYPE.NONE;
                    }

                    grid.SetVoxelType(x, y, z, type);
                }
            }
        }
    }

    private static void GenerateDoors(VoxelGrid grid, Vector3Int corner, Vector3Int size) {
        int[] walls = { 0, 1, 2, 3};

        for (int i = walls.Length - 1; i > 0; i--) {
            int j = Random.Range(0, i + 1);
            (walls[i], walls[j]) = (walls[j], walls[i]);
        }

        int targetDoors = Random.Range(1, 5);
        for (int d = 0; d < targetDoors; d++) {
            switch(walls[d]) {
                case 0:
                    Vector3Int position = new Vector3Int(Random.Range(corner.x + 1, corner.x + size.x - 1), corner.y, corner.z + size.z - 1);
                    grid.Doors.Add(position);
                    grid.SetVoxelType(position.x, position.y, position.z, VOXEL_TYPE.DOOR);
                    break;
                case 1:
                    position = new Vector3Int(Random.Range(corner.x + 1, corner.x + size.x - 1), corner.y, corner.z);
                    grid.Doors.Add(position);
                    grid.SetVoxelType(position.x, position.y, position.z, VOXEL_TYPE.DOOR);
                    break;
                case 2:
                    position = new Vector3Int(corner.x + size.x - 1, corner.y, Random.Range(corner.z + 1, corner.z + size.z - 1));
                    grid.Doors.Add(position);
                    grid.SetVoxelType(position.x, position.y, position.z, VOXEL_TYPE.DOOR);
                    break;
                case 3:
                    position = new Vector3Int(corner.x, corner.y, Random.Range(corner.z + 1, corner.z + size.z - 1));
                    grid.Doors.Add(position);
                    grid.SetVoxelType(position.x, position.y, position.z, VOXEL_TYPE.DOOR);
                    break;
            }
        }
    }

    public static Quaternion GetWallRotation(VoxelGrid grid, int x, int y, int z) {
        if (grid.IsInBounds(x + 1, y, z) && (grid.GetVoxel(x + 1, y, z).Type == VOXEL_TYPE.CEILING || grid.GetVoxel(x + 1, y, z).Type == VOXEL_TYPE.FLOOR)) {
            return Quaternion.LookRotation(Vector3.right);   // Room is to the East (+X)
        }
        if (grid.IsInBounds(x - 1, y, z) && (grid.GetVoxel(x - 1, y, z).Type == VOXEL_TYPE.CEILING || grid.GetVoxel(x - 1, y, z).Type == VOXEL_TYPE.FLOOR)) {
            return Quaternion.LookRotation(Vector3.left);    // Room is to the West (-X)
        }
        if (grid.IsInBounds(x, y, z + 1) && (grid.GetVoxel(x, y, z + 1).Type == VOXEL_TYPE.CEILING || grid.GetVoxel(x, y, z + 1).Type == VOXEL_TYPE.FLOOR)) {
            return Quaternion.LookRotation(Vector3.forward); // Room is to the North (+Z)
        }
        if (grid.IsInBounds(x, y, z - 1) && (grid.GetVoxel(x, y, z - 1).Type == VOXEL_TYPE.CEILING || grid.GetVoxel(x, y, z - 1).Type == VOXEL_TYPE.FLOOR)) {
            return Quaternion.LookRotation(Vector3.back);    // Room is to the South (-Z)
        }

        return Quaternion.identity; // Fallback for corner voxels
    }

    public static Vector3 GetWallDirection(VoxelGrid grid, int x, int y, int z) {
        if (grid.IsInBounds(x + 1, y, z) && (grid.GetVoxel(x + 1, y, z).Type == VOXEL_TYPE.CEILING || grid.GetVoxel(x + 1, y, z).Type == VOXEL_TYPE.FLOOR)) {
            return Vector3.right;   // Room is to the East (+X)
        }
        if (grid.IsInBounds(x - 1, y, z) && (grid.GetVoxel(x - 1, y, z).Type == VOXEL_TYPE.CEILING || grid.GetVoxel(x - 1, y, z).Type == VOXEL_TYPE.FLOOR)) {
            return Vector3.left;    // Room is to the West (-X)
        }
        if (grid.IsInBounds(x, y, z + 1) && (grid.GetVoxel(x, y, z + 1).Type == VOXEL_TYPE.CEILING || grid.GetVoxel(x, y, z + 1).Type == VOXEL_TYPE.FLOOR)) {
            return Vector3.forward; // Room is to the North (+Z)
        }
        if (grid.IsInBounds(x, y, z - 1) && (grid.GetVoxel(x, y, z - 1).Type == VOXEL_TYPE.CEILING || grid.GetVoxel(x, y, z - 1).Type == VOXEL_TYPE.FLOOR)) {
            return Vector3.back;    // Room is to the South (-Z)
        }

        return Vector3.zero; // Fallback for corner voxels
    }
}
