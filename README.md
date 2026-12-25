# 3D Procedural Dungeon Generator (Unity)

A voxel-based 3D procedural dungeon generator built in Unity (C#) to explore how graph theory and constrained 3D pathfinding work together to build multi-floor levels.

https://github.com/user-attachments/assets/caf6fda7-6a34-4ad2-abd4-099324ad878a

## Generation Pipeline

1. **Room Placement:** Randomly places non-overlapping 3D rooms onto a custom `VoxelGrid`.
2. **3D Delaunay Triangulation:** Connects nearby rooms in 3D space to form a graph of potential hallways.
3. **Minimum Spanning Tree (Prim's):** Prunes the graph so every room is guaranteed to be reachable without excessive loops.
4. **Constrained 3D A\* Pathfinding:** Carves hallways and staircases between connected rooms using a custom `DaryHeap` priority queue.
5. **Animated Spawning:** Builds the dungeon step-by-step using Unity coroutines (`IEnumerator`) to visualize rooms, hallways, and staircases as they generate.

## Key Technical Highlights

* **Directional State-Space A\*:** Tracks `(position, direction)` tuples in the closed set and node lookup rather than just coordinates, allowing the pathfinder to respect entry/exit directions around staircases.
* **Architectural Staircase Constraints:** Enforces 2-voxel headroom above stairs, straight-line entry/exit, flat landings between consecutive flights, and collision checks against both carved and in-progress paths so hallways never dead-end into stair side walls.
* **Custom Data Structures:** Implements a cache-friendly, flattened 1D `VoxelGrid`, a custom `DaryHeap` priority queue, and bitmask-based doorway tracking (`DoorMask`)

## References

* Inspired by Vazgriz’s [Procedurally Generated 3D Dungeons](http://www.youtube.com/watch?v=rBY2Dzej03A)
