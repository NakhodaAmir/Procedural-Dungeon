using System;
using System.Collections.Generic;
using UnityEngine;

public static class Delaunay3D {
    public struct Edge : IEquatable<Edge> {
        public int A, B;

        public Edge(int a, int b) {
            if (a < b) { A = a; B = b; } else { A = b; B = a; }
        }

        public bool Equals(Edge other) => A == other.A && B == other.B;
        public override bool Equals(object obj) => obj is Edge other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(A, B);
    }

    private struct Face : IEquatable<Face> {
        public int A, B, C;

        // Sort indices so Face(1, 2, 3) == Face(3, 1, 2)
        public Face(int a, int b, int c) {
            if (a > b) (a, b) = (b, a);
            if (b > c) (b, c) = (c, b);
            if (a > b) (a, b) = (b, a);
            A = a; B = b; C = c;
        }

        public bool Equals(Face other) => A == other.A && B == other.B && C == other.C;
        public override bool Equals(object obj) => obj is Face other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(A, B, C);
    }

    private struct Tetrahedron {
        public int A, B, C, D;
        public Tetrahedron(int a, int b, int c, int d) {
            A = a; B = b; C = c; D = d;
        }
    }

    public static List<Edge> Triangulate(List<Vector3Int> roomCenters) {
        int count = roomCenters.Count;
        if (count < 2) return new List<Edge>();
        if (count == 2) return new List<Edge> { new Edge(0, 1) };
        if (count == 3) return new List<Edge> { new Edge(0, 1), new Edge(1, 2), new Edge(2, 0) };

        // 1. Copy room centers to Vector3 and find bounding box
        List<Vector3> points = new List<Vector3>(count + 4);
        Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);

        for (int i = 0; i < count; i++) {
            Vector3 p = roomCenters[i];
            points.Add(p);
            min = Vector3.Min(min, p);
            max = Vector3.Max(max, p);
        }

        // 2. Create the Super-Tetrahedron enclosing all points
        Vector3 size = max - min;
        float deltaMax = Mathf.Max(size.x, size.y, size.z, 10f) * 10f;
        Vector3 mid = (min + max) * 0.5f;

        int stA = count;
        int stB = count + 1;
        int stC = count + 2;
        int stD = count + 3;

        points.Add(mid + new Vector3(0f, 3f * deltaMax, 0f));
        points.Add(mid + new Vector3(-3f * deltaMax, -deltaMax, -3f * deltaMax));
        points.Add(mid + new Vector3(3f * deltaMax, -deltaMax, -3f * deltaMax));
        points.Add(mid + new Vector3(0f, -deltaMax, 3f * deltaMax));

        List<Tetrahedron> tetrahedra = new List<Tetrahedron> {
            new Tetrahedron(stA, stB, stC, stD)
        };

        // 3. Insert each room center one by one
        for (int i = 0; i < count; i++) {
            Vector3 p = points[i];
            List<Tetrahedron> badTets = new List<Tetrahedron>();

            foreach (Tetrahedron t in tetrahedra) {
                if (IsPointInCircumsphere(p, points[t.A], points[t.B], points[t.C], points[t.D])) {
                    badTets.Add(t);
                }
            }

            // Count how many times each triangular face appears in bad tetrahedra
            Dictionary<Face, int> faceCounts = new Dictionary<Face, int>();
            foreach (Tetrahedron t in badTets) {
                AddFaceCount(faceCounts, new Face(t.A, t.B, t.C));
                AddFaceCount(faceCounts, new Face(t.A, t.B, t.D));
                AddFaceCount(faceCounts, new Face(t.A, t.C, t.D));
                AddFaceCount(faceCounts, new Face(t.B, t.C, t.D));
            }

            // Remove bad tetrahedra
            tetrahedra.RemoveAll(t => badTets.Contains(t));

            // Faces seen only once form the outer boundary of the 3D hole
            foreach (var kvp in faceCounts) {
                if (kvp.Value == 1) {
                    Face f = kvp.Key;
                    tetrahedra.Add(new Tetrahedron(f.A, f.B, f.C, i));
                }
            }
        }

        // 4. Remove any tetrahedron connected to the Super-Tetrahedron and extract unique edges
        HashSet<Edge> uniqueEdges = new HashSet<Edge>();
        foreach (Tetrahedron t in tetrahedra) {
            if (t.A >= count || t.B >= count || t.C >= count || t.D >= count) continue;

            uniqueEdges.Add(new Edge(t.A, t.B));
            uniqueEdges.Add(new Edge(t.A, t.C));
            uniqueEdges.Add(new Edge(t.A, t.D));
            uniqueEdges.Add(new Edge(t.B, t.C));
            uniqueEdges.Add(new Edge(t.B, t.D));
            uniqueEdges.Add(new Edge(t.C, t.D));
        }

        return new List<Edge>(uniqueEdges);
    }

    private static void AddFaceCount(Dictionary<Face, int> counts, Face face) {
        if (counts.ContainsKey(face)) counts[face]++;
        else counts[face] = 1;
    }

    private static bool IsPointInCircumsphere(Vector3 p, Vector3 a, Vector3 b, Vector3 c, Vector3 d) {
        Vector3 ba = b - a;
        Vector3 ca = c - a;
        Vector3 da = d - a;

        Vector3 crossCD = Vector3.Cross(ca, da);
        float det = 2f * Vector3.Dot(ba, crossCD);

        // Coplanar points have a volume/determinant of 0
        if (Mathf.Abs(det) < 1e-6f) return false;

        Vector3 crossDB = Vector3.Cross(da, ba);
        Vector3 crossBC = Vector3.Cross(ba, ca);

        // Circumcenter relative to vertex 'a'
        Vector3 u = (ba.sqrMagnitude * crossCD + ca.sqrMagnitude * crossDB + da.sqrMagnitude * crossBC) / det;

        float rSq = u.sqrMagnitude;
        float distSq = ((p - a) - u).sqrMagnitude;

        return distSq <= rSq;
    }
}
