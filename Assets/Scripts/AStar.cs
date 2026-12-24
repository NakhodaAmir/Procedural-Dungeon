using System.Collections.Generic;
using UnityEngine;

public static class AStar {
    private static readonly Vector3Int[] FlatDirections = {
        new Vector3Int(1, 0, 0),  new Vector3Int(-1, 0, 0),
        new Vector3Int(0, 0, 1),  new Vector3Int(0, 0, -1)
    };

    private static readonly Vector3Int[] StairDirections = {
        new Vector3Int(1, 1, 0),  new Vector3Int(-1, 1, 0),
        new Vector3Int(0, 1, 1),  new Vector3Int(0, 1, -1),
        new Vector3Int(1, -1, 0), new Vector3Int(-1, -1, 0),
        new Vector3Int(0, -1, 1), new Vector3Int(0, -1, -1)
    };

    const float HALLWAY_PENALTY = 1f;
    const float STAIR_CELL_PENALTY = 2f;
    const float NONE_PENALTY = 5f;
    const float ROOM_PENALTY = 100f;
    const float REUSE_DOOR_PENALTY = 500f;

    const float TURN_PENALTY = 2f;
    const float STAIR_MOVE_PENALTY = 12f;
    const float LONG_STAIR_PENALTY = 25f;
    const int MAX_STRAIGHT_STAIRS = 3;

    public static List<Vector3Int> FindPath(VoxelGrid grid, Vector3Int start, Vector3Int end) {
        int maxNodes = grid.Bounds.x * grid.Bounds.y * grid.Bounds.z;
        DaryHeap<AStarNode> openList = new DaryHeap<AStarNode>(maxNodes, 4);
        HashSet<Vector3Int> closedList = new HashSet<Vector3Int>();
        Dictionary<Vector3Int, AStarNode> nodeLookup = new Dictionary<Vector3Int, AStarNode>();

        AStarNode startNode = new AStarNode(start, null, 0f, grid.HeuristicCost(start, end), 0);
        openList.Insert(startNode);
        nodeLookup[start] = startNode;

        while (!openList.IsEmpty) {
            AStarNode currentNode = openList.ExtractMin();
            closedList.Add(currentNode.position);

            if (currentNode.position == end) {
                return RetracePath(currentNode);
            }

            for (int i = 0; i < FlatDirections.Length; i++) {
                TryEvaluateNeighbor(grid, currentNode, FlatDirections[i], false, end, openList, closedList, nodeLookup);
            }

            for (int i = 0; i < StairDirections.Length; i++) {
                TryEvaluateNeighbor(grid, currentNode, StairDirections[i], true, end, openList, closedList, nodeLookup);
            }
        }

        return null;
    }

    private static void TryEvaluateNeighbor(
        VoxelGrid grid,
        AStarNode currentNode,
        Vector3Int dir,
        bool isStair,
        Vector3Int end,
        DaryHeap<AStarNode> openList,
        HashSet<Vector3Int> closedList,
        Dictionary<Vector3Int, AStarNode> nodeLookup
    ) {
        Vector3Int neighbourPos = currentNode.position + dir;

        if (!grid.IsInBounds(neighbourPos.x, neighbourPos.y, neighbourPos.z)
            || closedList.Contains(neighbourPos)) {
            return;
        }

        Vector3Int prevDir = currentNode.parent != null
            ? currentNode.position - currentNode.parent.position
            : Vector3Int.zero;

        if (isStair) {
            // Force horizontal entry/exit through room sides (no ceiling/floor stairs)
            if (grid.GetVoxel(currentNode.position).Type == VOXEL_TYPE.ROOM ||
                grid.GetVoxel(neighbourPos).Type == VOXEL_TYPE.ROOM) {
                return;
            }

            // Require a flat landing before changing staircase direction
            if (currentNode.consecutiveStairs > 0 && dir != prevDir) {
                return;
            }

            // Headroom check: don't let stairs clip into a room directly above the lower step
            Vector3Int lowerStep = dir.y > 0 ? currentNode.position : neighbourPos;
            Vector3Int headroomPos = lowerStep + Vector3Int.up;
            if (!grid.IsInBounds(headroomPos) || grid.GetVoxel(headroomPos).Type == VOXEL_TYPE.ROOM) {
                return;
            }
        }

        float moveCost = GetPenaltyCost(grid.GetVoxel(neighbourPos).Type);

        // Penalize entering or exiting a room through an existing doorway
        bool isReusingDoor =
            (grid.GetVoxel(currentNode.position).Type == VOXEL_TYPE.ROOM && grid.GetVoxel(neighbourPos).Type == VOXEL_TYPE.HALLWAY) ||
            (grid.GetVoxel(currentNode.position).Type == VOXEL_TYPE.HALLWAY && grid.GetVoxel(neighbourPos).Type == VOXEL_TYPE.ROOM);

        if (isReusingDoor) {
            moveCost += REUSE_DOOR_PENALTY;
        }

        int nextStairCount = isStair ? currentNode.consecutiveStairs + 1 : 0;

        if (isStair) {
            moveCost += STAIR_MOVE_PENALTY;
            if (nextStairCount > MAX_STRAIGHT_STAIRS) {
                moveCost += LONG_STAIR_PENALTY;
            }
        } else if (prevDir != Vector3Int.zero && prevDir != dir) {
            moveCost += TURN_PENALTY;
        }

        float tentativeGCost = currentNode.gCost + moveCost;

        if (!nodeLookup.TryGetValue(neighbourPos, out AStarNode neighbourNode)) {
            neighbourNode = new AStarNode(
                neighbourPos,
                currentNode,
                tentativeGCost,
                grid.HeuristicCost(neighbourPos, end),
                nextStairCount
            );
            nodeLookup[neighbourPos] = neighbourNode;
            openList.Insert(neighbourNode);
        } else if (tentativeGCost < neighbourNode.gCost) {
            neighbourNode.gCost = tentativeGCost;
            neighbourNode.parent = currentNode;
            neighbourNode.consecutiveStairs = nextStairCount;
            openList.Update(neighbourNode);
        }
    }

    public static void CarvePath(VoxelGrid grid, List<Vector3Int> path) {
        if (path == null) return;

        for (int i = 0; i < path.Count; i++) {
            Vector3Int pos = path[i];

            if (grid.GetVoxel(pos).Type == VOXEL_TYPE.ROOM) continue;

            bool isStair = (i > 0 && path[i - 1].y != pos.y);
            grid.SetVoxelType(pos, isStair ? VOXEL_TYPE.STAIRS : VOXEL_TYPE.HALLWAY);
        }
    }

    private static float GetPenaltyCost(VOXEL_TYPE type) {
        return type switch {
            VOXEL_TYPE.HALLWAY => HALLWAY_PENALTY,
            VOXEL_TYPE.STAIRS => STAIR_CELL_PENALTY,
            VOXEL_TYPE.NONE => NONE_PENALTY,
            VOXEL_TYPE.ROOM => ROOM_PENALTY,
            _ => NONE_PENALTY
        };
    }

    private static List<Vector3Int> RetracePath(AStarNode endNode) {
        List<Vector3Int> path = new List<Vector3Int>();
        AStarNode current = endNode;

        while (current != null) {
            path.Add(current.position);
            current = current.parent;
        }

        path.Reverse();
        return path;
    }
}

public class AStarNode : IDaryHeap<AStarNode> {
    public Vector3Int position;
    public AStarNode parent;
    public float gCost;
    public float hCost;
    public int consecutiveStairs;

    public float fCost => gCost + hCost;

    public int HeapIndex { get; set; } = -1;

    public AStarNode(Vector3Int position, AStarNode parent, float gCost, float hCost, int consecutiveStairs) {
        this.position = position;
        this.parent = parent;
        this.gCost = gCost;
        this.hCost = hCost;
        this.consecutiveStairs = consecutiveStairs;
    }

    public int CompareTo(AStarNode other) {
        int compare = fCost.CompareTo(other.fCost);
        if (compare == 0) {
            compare = hCost.CompareTo(other.hCost);
        }
        return compare;
    }
}
