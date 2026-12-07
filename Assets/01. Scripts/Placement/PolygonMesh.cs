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
            var polygon = new List<int>();
            for (var i = 0; i < loops[0].Count; i++)
            {
                polygon.Add(points.Count);
                points.Add(loops[0][i]);
            }
            var holes = new List<List<int>>();
            for (var h = 1; h < loops.Count; h++)
            {
                var hole = new List<int>();
                foreach (var p in loops[h])
                {
                    hole.Add(points.Count);
                    points.Add(p);
                }
                holes.Add(hole);
            }
            // 오른쪽 끝이 큰 구멍부터 바깥 테두리에 잇는다.
            holes.Sort((a, b) => MaxX(points, b).CompareTo(MaxX(points, a)));
            foreach (var hole in holes) Bridge(points, polygon, hole);
            var triangles = EarClip(points, polygon);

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
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
        }

        private static float MaxX(List<Vector2> points, List<int> loop)
        {
            var max = float.MinValue;
            foreach (var i in loop) max = Mathf.Max(max, points[i].x);
            return max;
        }

        // 구멍의 오른쪽 끝 점에서 오른쪽으로 쏜 선이 처음 만나는 바깥 고리의 보이는 점과 이어, 구멍을 바깥 고리 하나로 합친다.
        private static void Bridge(List<Vector2> points, List<int> polygon, List<int> hole)
        {
            var mi = 0;
            for (var i = 1; i < hole.Count; i++)
                if (points[hole[i]].x > points[hole[mi]].x) mi = i;
            var m = points[hole[mi]];

            var best = float.MaxValue;
            var edge = -1;
            var hit = Vector2.zero;
            for (var i = 0; i < polygon.Count; i++)
            {
                var a = points[polygon[i]];
                var b = points[polygon[(i + 1) % polygon.Count]];
                if ((a.y > m.y) == (b.y > m.y)) continue;
                var x = a.x + (m.y - a.y) * (b.x - a.x) / (b.y - a.y);
                if (x < m.x || x - m.x >= best) continue;
                best = x - m.x;
                edge = i;
                hit = new Vector2(x, m.y);
            }
            if (edge < 0) return;
            var pi = points[polygon[edge]].x > points[polygon[(edge + 1) % polygon.Count]].x ? edge : (edge + 1) % polygon.Count;
            var p = points[polygon[pi]];

            // 삼각형(m, hit, p) 안에 오목한 점이 있으면 그중 선과 각이 가장 작은 점과 잇는다.
            var bestAngle = float.MaxValue;
            for (var i = 0; i < polygon.Count; i++)
            {
                var v = points[polygon[i]];
                if (i == pi || v == p) continue;
                if (!IsReflex(points, polygon, i) || !InTriangle(v, m, hit, p)) continue;
                var dir = v - m;
                var angle = Mathf.Abs(Mathf.Atan2(dir.y, dir.x));
                if (angle < bestAngle || (Mathf.Approximately(angle, bestAngle) && dir.sqrMagnitude < (points[polygon[pi]] - m).sqrMagnitude))
                {
                    bestAngle = angle;
                    pi = i;
                }
            }

            var merged = new List<int>();
            for (var i = 0; i <= pi; i++) merged.Add(polygon[i]);
            for (var k = 0; k <= hole.Count; k++) merged.Add(hole[(mi + k) % hole.Count]);
            merged.Add(polygon[pi]);
            for (var i = pi + 1; i < polygon.Count; i++) merged.Add(polygon[i]);
            polygon.Clear();
            polygon.AddRange(merged);
        }

        private static bool IsReflex(List<Vector2> points, List<int> polygon, int i)
        {
            var a = points[polygon[(i - 1 + polygon.Count) % polygon.Count]];
            var b = points[polygon[i]];
            var c = points[polygon[(i + 1) % polygon.Count]];
            return Cross(b - a, c - b) < 0f;
        }

        private static List<int> EarClip(List<Vector2> points, List<int> polygon)
        {
            var result = new List<int>();
            var v = new List<int>(polygon);
            var guard = v.Count * v.Count + 16;
            while (v.Count > 3 && guard-- > 0)
            {
                var clipped = false;
                for (var i = 0; i < v.Count; i++)
                {
                    var ia = v[(i - 1 + v.Count) % v.Count];
                    var ib = v[i];
                    var ic = v[(i + 1) % v.Count];
                    var a = points[ia];
                    var b = points[ib];
                    var c = points[ic];
                    if (Cross(b - a, c - b) <= 1e-9f) continue;
                    var inside = false;
                    foreach (var j in v)
                    {
                        var q = points[j];
                        if (q == a || q == b || q == c) continue;
                        if (InTriangle(q, a, b, c)) { inside = true; break; }
                    }
                    if (inside) continue;
                    result.Add(ia);
                    result.Add(ib);
                    result.Add(ic);
                    v.RemoveAt(i);
                    clipped = true;
                    break;
                }
                if (clipped) continue;
                // 귀가 없으면 넓이 없는 점(이음선의 겹친 점, 일직선 점)을 하나 뺀다.
                var removed = false;
                for (var i = 0; i < v.Count; i++)
                {
                    var a = points[v[(i - 1 + v.Count) % v.Count]];
                    var b = points[v[i]];
                    var c = points[v[(i + 1) % v.Count]];
                    if (Mathf.Abs(Cross(b - a, c - b)) > 1e-9f) continue;
                    v.RemoveAt(i);
                    removed = true;
                    break;
                }
                if (!removed) break;
            }
            if (v.Count == 3 && Cross(points[v[1]] - points[v[0]], points[v[2]] - points[v[1]]) > 0f) result.AddRange(v);
            return result;
        }

        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        // 변 위의 점도 안으로 본다.
        private static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            var d1 = Cross(b - a, p - a);
            var d2 = Cross(c - b, p - b);
            var d3 = Cross(a - c, p - c);
            var neg = d1 < 0f || d2 < 0f || d3 < 0f;
            var pos = d1 > 0f || d2 > 0f || d3 > 0f;
            return !(neg && pos);
        }
    }
}
