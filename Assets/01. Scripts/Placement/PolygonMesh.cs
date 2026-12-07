// 구멍 난 다각형을 두께 있는 판 메시로 만든다. 바깥 테두리는 반시계, 구멍은 시계 방향 고리로 받는다 (x, z 평면)
using System.Collections.Generic;
using UnityEngine;

namespace Dosirak.Placement
{
    public static class PolygonMesh
    {
        // loops[0]은 바깥 테두리, 나머지는 구멍이다. 판은 bottom부터 top 높이까지다.
        public static void Build(Mesh mesh, List<List<Vector2>> loops, float bottom, float top, float uvScale)
        {
            var points = new List<Vector2>();
            var triangles = Slabs(loops, points);

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var indices = new List<int>();
            // 윗면과 아랫면. 반시계 삼각형은 Unity에서 위에서 볼 때 뒷면이라 윗면은 순서를 뒤집는다.
            foreach (var (y, up) in new[] { (top, true), (bottom, false) })
            {
                var start = vertices.Count;
                foreach (var p in points)
                {
                    vertices.Add(new Vector3(p.x, y, p.y));
                    normals.Add(up ? Vector3.up : Vector3.down);
                    uvs.Add(p * uvScale);
                }
                for (var i = 0; i < triangles.Count; i += 3)
                {
                    indices.Add(start + triangles[i]);
                    indices.Add(start + (up ? triangles[i + 2] : triangles[i + 1]));
                    indices.Add(start + (up ? triangles[i + 1] : triangles[i + 2]));
                }
            }
            // 옆면. 고리를 따라가는 방향의 오른쪽이 판 바깥(구멍 쪽)이다.
            foreach (var loop in loops)
                for (var i = 0; i < loop.Count; i++)
                {
                    var a = loop[i];
                    var b = loop[(i + 1) % loop.Count];
                    var d = b - a;
                    var n = new Vector3(d.y, 0f, -d.x).normalized;
                    var start = vertices.Count;
                    var length = d.magnitude;
                    vertices.Add(new Vector3(a.x, bottom, a.y));
                    vertices.Add(new Vector3(a.x, top, a.y));
                    vertices.Add(new Vector3(b.x, top, b.y));
                    vertices.Add(new Vector3(b.x, bottom, b.y));
                    for (var k = 0; k < 4; k++) normals.Add(n);
                    uvs.Add(new Vector2(0f, bottom) * uvScale);
                    uvs.Add(new Vector2(0f, top) * uvScale);
                    uvs.Add(new Vector2(length, top) * uvScale);
                    uvs.Add(new Vector2(length, bottom) * uvScale);
                    indices.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
                }

            mesh.Clear();
            mesh.indexFormat = vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
        }

        // 모든 꼭짓점의 x에서 세로로 잘라, 띠마다 판 안쪽 구간을 사다리꼴 두 삼각형으로 채운다.
        // 띠 안에서는 어느 변도 꺾이지 않으므로 구멍이 나란히 서거나 돌아가 있어도 빈틈이 생기지 않는다. 삼각형은 반시계 순서다.
        private static List<int> Slabs(List<List<Vector2>> loops, List<Vector2> points)
        {
            var xs = new List<float>();
            var edges = new List<(Vector2 a, Vector2 b)>();
            foreach (var loop in loops)
                for (var i = 0; i < loop.Count; i++)
                {
                    xs.Add(loop[i].x);
                    var a = loop[i];
                    var b = loop[(i + 1) % loop.Count];
                    if (Mathf.Abs(a.x - b.x) > 1e-7f) edges.Add(a.x < b.x ? (a, b) : (b, a));
                }
            xs.Sort();
            var cuts = new List<float>();
            foreach (var x in xs)
                if (cuts.Count == 0 || x - cuts[cuts.Count - 1] > 1e-6f) cuts.Add(x);

            var lookup = new Dictionary<Vector2, int>();
            var triangles = new List<int>();
            var crossing = new List<(float mid, float y0, float y1)>();
            for (var s = 0; s + 1 < cuts.Count; s++)
            {
                var x0 = cuts[s];
                var x1 = cuts[s + 1];
                var xm = (x0 + x1) * 0.5f;
                crossing.Clear();
                foreach (var (a, b) in edges)
                {
                    if (a.x > xm || b.x < xm) continue;
                    crossing.Add((At(a, b, xm), At(a, b, x0), At(a, b, x1)));
                }
                crossing.Sort((p, q) => p.mid.CompareTo(q.mid));
                // 아래에서부터 짝수 번째와 다음 선 사이가 판 안쪽이다.
                for (var k = 0; k + 1 < crossing.Count; k += 2)
                {
                    var lower = crossing[k];
                    var upper = crossing[k + 1];
                    var p0 = Index(points, lookup, new Vector2(x0, lower.y0));
                    var p1 = Index(points, lookup, new Vector2(x1, lower.y1));
                    var p2 = Index(points, lookup, new Vector2(x1, upper.y1));
                    var p3 = Index(points, lookup, new Vector2(x0, upper.y0));
                    AddTriangle(points, triangles, p0, p1, p2);
                    AddTriangle(points, triangles, p0, p2, p3);
                }
            }
            return triangles;
        }

        private static float At(Vector2 a, Vector2 b, float x) => Mathf.Lerp(a.y, b.y, (x - a.x) / (b.x - a.x));

        private static int Index(List<Vector2> points, Dictionary<Vector2, int> lookup, Vector2 p)
        {
            if (lookup.TryGetValue(p, out var i)) return i;
            lookup[p] = points.Count;
            points.Add(p);
            return points.Count - 1;
        }

        // 넓이 없는 삼각형(띠 끝에서 위아래 선이 만나는 곳)은 뺀다.
        private static void AddTriangle(List<Vector2> points, List<int> triangles, int a, int b, int c)
        {
            var pa = points[a];
            var pb = points[b];
            var pc = points[c];
            if ((pb.x - pa.x) * (pc.y - pa.y) - (pb.y - pa.y) * (pc.x - pa.x) <= 1e-12f) return;
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
        }
    }
}
