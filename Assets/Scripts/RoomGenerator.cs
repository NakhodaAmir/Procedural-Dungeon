using UnityEngine;

public static class RoomGenerator {
    public const int MIN_SIDE = 2;
    public const int MAX_SIDE = 8;
    public const int ROOM_HEIGHT = 1;

    public static void GenerateRoom(VoxelGrid grid, int maxAttempts) {
        for (int i = 0; i < maxAttempts; i++) {
            Vector3Int size = new Vector3Int(
                Random.Range(MIN_SIDE, MAX_SIDE + 1),
                ROOM_HEIGHT,
                Random.Range(MIN_SIDE, MAX_SIDE + 1)
            );

            Vector3Int corner = new Vector3Int(
                Random.Range(0, grid.Bounds.x - size.x + 1),
                Random.Range(0, grid.Bounds.y - size.y + 1),
                Random.Range(0, grid.Bounds.z - size.z + 1)
            );

            Room room = new Room(corner, size);
            if (IsRoomNotColliding(grid, room)) {          
                CarveRoom(grid, room);
                grid.Rooms.Add(room);
                return;
            }
        }
    }

    private static bool IsRoomNotColliding(VoxelGrid grid, Room candidate) {
        foreach (Room existing in grid.Rooms) {
            if (candidate.Intersects(existing)) {
                return false;
            }
        }
        return true;
    }

    private static void CarveRoom(VoxelGrid grid, Room room) {
        foreach (Vector3Int pos in room.Bounds.allPositionsWithin) {
            grid.SetVoxelType(pos, VOXEL_TYPE.ROOM);
        }
    }
}