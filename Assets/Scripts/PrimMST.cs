using System.Collections.Generic;
using UnityEngine;

public static class PrimMST {
    public static List<Delaunay3D.Edge> BuildMST(
        List<Vector3Int> roomCenters,
        List<Delaunay3D.Edge> delaunayEdges,
        float extraLoopChance = 0.12f
    ) {
        List<Delaunay3D.Edge> mst = new List<Delaunay3D.Edge>();
        if (roomCenters.Count < 2 || delaunayEdges.Count == 0) return mst;

        HashSet<int> visited = new HashSet<int> { 0 }; // Start at room 0
        HashSet<Delaunay3D.Edge> mstSet = new HashSet<Delaunay3D.Edge>();

        while (visited.Count < roomCenters.Count) {
            bool foundEdge = false;
            Delaunay3D.Edge bestEdge = default;
            float shortestDistSq = float.MaxValue;

            foreach (Delaunay3D.Edge edge in delaunayEdges) {
                bool aVisited = visited.Contains(edge.A);
                bool bVisited = visited.Contains(edge.B);

                // We only want edges that bridge a visited room to an unvisited room
                if (aVisited == bVisited) continue;

                float distSq = (roomCenters[edge.A] - roomCenters[edge.B]).sqrMagnitude;
                if (distSq < shortestDistSq) {
                    shortestDistSq = distSq;
                    bestEdge = edge;
                    foundEdge = true;
                }
            }

            // Safety break in case the graph isn't fully connected
            if (!foundEdge) break;

            mst.Add(bestEdge);
            mstSet.Add(bestEdge);
            visited.Add(bestEdge.A);
            visited.Add(bestEdge.B);
        }

        // Optional: Add back a small percentage of discarded Delaunay edges to create dungeon loops
        if (extraLoopChance > 0f) {
            foreach (Delaunay3D.Edge edge in delaunayEdges) {
                if (!mstSet.Contains(edge) && Random.value < extraLoopChance) {
                    mst.Add(edge);
                }
            }
        }

        return mst;
    }
}
