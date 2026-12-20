using UnityEngine;

public static class RoomGenerator {
    public const int MIN_SIDE = 6;
    public const int MAX_SIDE = 12;
    public const int MAX_HEIGHT = 2;
    public static void GenerateRoom(VoxelGrid grid, int maxAttempts) {
        for (int i = 0; i < maxAttempts; i++) {
            Vector3Int size = new Vector3Int(Random.Range(MIN_SIDE, MAX_SIDE+1), MAX_HEIGHT, Random.Range(MIN_SIDE, MAX_SIDE + 1));
            Vector3Int corner = new Vector3Int(Random.Range(0, grid.Bounds.x - size.x+1), Random.Range(0, grid.Bounds.y - size.y + 1), Random.Range(0, grid.Bounds.z - size.z + 1));

            if (IsRoomNotCollidding(grid, corner, size)) {
                CarveRoom(grid, corner, size);
                Vector3Int center = new Vector3Int(corner.x + size.x / 2, corner.y, corner.z + size.z / 2);
                grid.RoomCenter.Add(center);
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
                    bool isCorner = (x == corner.x && z == corner.z) || (x == corner.x + size.x - 1 && z == corner.z) || (x == corner.x && z == corner.z + size.z - 1) || (x == corner.x + size.x - 1 && z == corner.z + size.z - 1);

                    VOXEL_TYPE type;
                    if (isCorner) {
                        type = y == corner.y ? VOXEL_TYPE.CORNER_FLOOR : VOXEL_TYPE.CORNER_CEILING;
                    } else if (isWall) {
                        type = y == corner.y ? VOXEL_TYPE.WALL_FLOOR : VOXEL_TYPE.WALL_CEILING;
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

    public static Quaternion GetCornerRotation(VoxelGrid grid, int x, int y, int z) {
        if (IsInterior(grid, x + 1, y, z + 1)) {
            return Quaternion.Euler(0f, 0f, 0f);   // Bottom-Left corner
        }
        if (IsInterior(grid, x + 1, y, z - 1)) {
            return Quaternion.Euler(0f, 90f, 0f);  // Top-Left corner
        }
        if (IsInterior(grid, x - 1, y, z - 1)) {
            return Quaternion.Euler(0f, 180f, 0f); // Top-Right corner
        }
        if (IsInterior(grid, x - 1, y, z + 1)) {
            return Quaternion.Euler(0f, 270f, 0f); // Bottom-Right corner
        }

        return Quaternion.identity;
    }

    private static bool IsInterior(VoxelGrid grid, int x, int y, int z) {
        if (!grid.IsInBounds(x, y, z)) return false;
        VOXEL_TYPE type = grid.GetVoxel(x, y, z).Type;
        return type == VOXEL_TYPE.FLOOR || type == VOXEL_TYPE.CEILING;
    }
}
