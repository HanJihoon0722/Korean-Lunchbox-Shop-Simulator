// 꺾이는 점을 둥글린 거리 위의 길. 시작에서 잰 거리로 길 위의 점을 찾는다
using System.Collections.Generic;
using UnityEngine;

namespace Dosirak.Street
{
    public class StreetPath
    {
        private const int CornerSteps = 10;
        private readonly List<Vector3> points = new List<Vector3>();

        public float Length { get; }

        // corners의 꺾이는 점마다 앞뒤 cornerDistance를 곡선으로 바꾼다. 점 사이가 짧으면 그 절반까지만 쓴다.
        public StreetPath(IReadOnlyList<Vector3> corners, float cornerDistance)
        {
            points.Add(corners[0]);
            for (var i = 1; i < corners.Count - 1; i++)
            {
                var cut = Mathf.Min(cornerDistance, Vector3.Distance(corners[i - 1], corners[i]) * 0.5f, Vector3.Distance(corners[i], corners[i + 1]) * 0.5f);
                var from = Vector3.MoveTowards(corners[i], corners[i - 1], cut);
                var to = Vector3.MoveTowards(corners[i], corners[i + 1], cut);
                for (var s = 0; s <= CornerSteps; s++)
                {
                    var t = s / (float)CornerSteps;
                    points.Add(Vector3.Lerp(Vector3.Lerp(from, corners[i], t), Vector3.Lerp(corners[i], to, t), t));
                }
            }
            points.Add(corners[corners.Count - 1]);
            for (var i = 1; i < points.Count; i++) Length += Vector3.Distance(points[i - 1], points[i]);
        }

        // 시작에서 distance만큼 간 점. 길 밖이면 첫 구간이나 끝 구간을 곧게 늘린다.
        public Vector3 PointAt(float distance)
        {
            var i = 1;
            for (; i < points.Count - 1; i++)
            {
                var step = Vector3.Distance(points[i - 1], points[i]);
                if (distance <= step) break;
                distance -= step;
            }
            return points[i - 1] + (points[i] - points[i - 1]).normalized * distance;
        }

        // 길에서 point와 가장 가까운 곳까지의 거리.
        public float DistanceTo(Vector3 point)
        {
            float walked = 0f, best = 0f, nearest = float.MaxValue;
            for (var i = 1; i < points.Count; i++)
            {
                var step = points[i] - points[i - 1];
                var along = Mathf.Clamp(Vector3.Dot(point - points[i - 1], step.normalized), 0f, step.magnitude);
                var gap = Vector3.Distance(points[i - 1] + step.normalized * along, point);
                if (gap < nearest)
                {
                    nearest = gap;
                    best = walked + along;
                }
                walked += step.magnitude;
            }
            return best;
        }
    }
}
