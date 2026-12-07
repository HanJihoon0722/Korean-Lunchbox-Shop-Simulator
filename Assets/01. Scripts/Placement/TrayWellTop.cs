// 작업대 상판. 인테리어 모드에서 공용 트레이를 꽂는 홈을 아무 자리에 파고 다시 메운다. 홈이 있으면 구멍 뚫린 상판 메시를 새로 만든다
using System.Collections.Generic;
using Dosirak.Cooking;
using UnityEngine;

namespace Dosirak.Placement
{
    public class TrayWellTop : MonoBehaviour
    {
        // 홈을 겨눈 결과. Hole이 0 이상이면 이미 파인 홈(메우기), -1이면 새로 팔 자리다.
        public struct Aim
        {
            public Pose Pose;
            public int Hole;
            public bool Valid;
            public Vector2 Center;
            public float Yaw;
        }

        private struct Hole
        {
            public Vector2 Center;
            public float Yaw;
            public TraySlot Slot;
        }

        [Tooltip("상판 메시. 홈이 없으면 원래 메시를, 있으면 구멍 뚫린 메시를 쓴다. 홈도 이 오브젝트 아래에 붙는다.")]
        [SerializeField] private MeshFilter top;
        [Tooltip("상판에 뚫는 구멍 크기(m). 트레이 테두리가 구멍 가장자리에 걸리도록 트레이 윗면보다 조금 작다.")]
        [SerializeField] private Vector2 holeSize = new Vector2(0.318f, 0.222f);
        [Tooltip("홈 벽 두께(m). 홈끼리, 상판 끝과의 거리를 잴 때 구멍 바깥으로 더한다.")]
        [SerializeField] private float wallThickness = 0.002f;
        [Tooltip("상판 가장자리에서 홈 벽까지 비워 둘 거리(m). 상판 아래 테두리와 겹치지 않게 한다.")]
        [SerializeField] private float edgeMargin = 0.02f;
        [Tooltip("상판 네 모서리에서 비워 둘 정사각형 한 변(m). 다리와 겹치지 않게 한다.")]
        [SerializeField] private float cornerKeepout = 0.07f;
        [Tooltip("홈과 홈 사이 최소 간격(m).")]
        [SerializeField] private float holeGap = 0.01f;
        [Tooltip("홈 위로 이 높이(m)까지 다른 물건이나 기구가 있으면 파지 못한다.")]
        [SerializeField] private float clearHeight = 0.08f;
        [Tooltip("새로 만드는 상판 메시의 UV 배율(1m당).")]
        [SerializeField] private float uvScale = 1f;
        [SerializeField] private TraySlot wellPrefab;
        [Tooltip("팔 자리 미리보기의 본. 렌더러는 그리지 않고 PlacementPreview가 복제해 쓴다.")]
        [SerializeField] private Transform holeGhost;
        [Tooltip("메울 자리 미리보기의 본.")]
        [SerializeField] private Transform patchGhost;

        private readonly List<Hole> holes = new List<Hole>();
        private readonly Collider[] overlaps = new Collider[16];
        private Mesh originalMesh;
        private Mesh cutMesh;
        // 상판 메시 기준 윗면 사각형과 아랫면, 윗면 높이.
        private Rect topRect;
        private float bottomY;
        private float topY;

        public Transform HoleGhost => holeGhost;
        public Transform PatchGhost => patchGhost;

        private void Awake()
        {
            originalMesh = top.sharedMesh;
            var b = originalMesh.bounds;
            topRect = Rect.MinMaxRect(b.min.x, b.min.z, b.max.x, b.max.z);
            bottomY = b.min.y;
            topY = b.max.y;
            foreach (var ghost in new[] { holeGhost, patchGhost })
                if (ghost != null)
                    foreach (var r in ghost.GetComponentsInChildren<Renderer>()) r.forceRenderingOff = true;
        }

        private void OnDestroy()
        {
            if (cutMesh != null) Destroy(cutMesh);
        }

        // 시선이 상판 윗면에 닿은 자리. yaw는 상판 기준으로 돌린 각도(도)다. 윗면 밖이면 false.
        public bool TryAim(Ray ray, float reach, float yaw, out Aim aim)
        {
            aim = default;
            var t = top.transform;
            var plane = new Plane(t.up, t.TransformPoint(new Vector3(0f, topY, 0f)));
            if (!plane.Raycast(ray, out var distance) || distance > reach) return false;
            var local = t.InverseTransformPoint(ray.GetPoint(distance));
            var point = new Vector2(local.x, local.z);
            if (!topRect.Contains(point)) return false;

            for (var i = 0; i < holes.Count; i++)
            {
                if (!Overlap(Corners(holes[i].Center, holes[i].Yaw, holeSize * 0.5f), new[] { point, point, point, point })) continue;
                aim = new Aim { Hole = i, Center = holes[i].Center, Yaw = holes[i].Yaw, Pose = HolePose(holes[i].Center, holes[i].Yaw), Valid = !holes[i].Slot.HasTray };
                return true;
            }
            aim = new Aim { Hole = -1, Center = point, Yaw = yaw, Pose = HolePose(point, yaw) };
            aim.Valid = Fits(point, yaw) && !Blocked(aim.Pose);
            return true;
        }

        public void Apply(Aim aim)
        {
            if (!aim.Valid) return;
            if (aim.Hole >= 0) Fill(aim.Hole);
            else Cut(aim.Center, aim.Yaw);
        }

        private void Cut(Vector2 center, float yaw)
        {
            var slot = Instantiate(wellPrefab, top.transform);
            slot.transform.localPosition = new Vector3(center.x, topY, center.y);
            slot.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            holes.Add(new Hole { Center = center, Yaw = yaw, Slot = slot });
            Rebuild();
        }

        private void Fill(int index)
        {
            Destroy(holes[index].Slot.gameObject);
            holes.RemoveAt(index);
            Rebuild();
        }

        private Pose HolePose(Vector2 center, float yaw)
        {
            var t = top.transform;
            return new Pose(t.TransformPoint(new Vector3(center.x, topY, center.y)), t.rotation * Quaternion.Euler(0f, yaw, 0f));
        }

        // 홈 벽까지 상판 가장자리와 다리 자리 안쪽에 들어가고 다른 홈과 떨어져 있는지.
        private bool Fits(Vector2 center, float yaw)
        {
            var half = holeSize * 0.5f + Vector2.one * wallThickness;
            var corners = Corners(center, yaw, half);
            foreach (var c in corners)
                if (c.x < topRect.xMin + edgeMargin || c.x > topRect.xMax - edgeMargin || c.y < topRect.yMin + edgeMargin || c.y > topRect.yMax - edgeMargin) return false;
            var k = Vector2.one * (cornerKeepout * 0.5f);
            foreach (var corner in new[] { topRect.min, topRect.max, new Vector2(topRect.xMin, topRect.yMax), new Vector2(topRect.xMax, topRect.yMin) })
                if (Overlap(corners, Corners(corner, 0f, k))) return false;
            var spaced = Corners(center, yaw, half + Vector2.one * (holeGap * 0.5f));
            foreach (var h in holes)
                if (Overlap(spaced, Corners(h.Center, h.Yaw, holeSize * 0.5f + Vector2.one * (wallThickness + holeGap * 0.5f)))) return false;
            return true;
        }

        // 홈 위에 이 작업대 밖의 물건이나 기구가 걸쳐 있는지.
        private bool Blocked(Pose pose)
        {
            var half = new Vector3(holeSize.x * 0.5f, clearHeight * 0.5f, holeSize.y * 0.5f);
            var center = pose.position + pose.rotation * new Vector3(0f, clearHeight * 0.5f + 0.002f, 0f);
            var count = Physics.OverlapBoxNonAlloc(center, half, overlaps, pose.rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
                if (!overlaps[i].transform.IsChildOf(transform)) return true;
            return false;
        }

        private static Vector2[] Corners(Vector2 center, float yaw, Vector2 half)
        {
            // 상판 기준 y축 회전. Unity의 Euler(0, yaw, 0)는 위에서 볼 때 시계 방향이다.
            var rad = yaw * Mathf.Deg2Rad;
            var u = new Vector2(Mathf.Cos(rad), -Mathf.Sin(rad));
            var v = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
            return new[]
            {
                center - u * half.x - v * half.y,
                center + u * half.x - v * half.y,
                center + u * half.x + v * half.y,
                center - u * half.x + v * half.y,
            };
        }

        // 볼록 사각형 둘이 겹치는지(분리축 검사). 맞닿기만 한 것은 겹치지 않는다.
        private static bool Overlap(Vector2[] a, Vector2[] b)
        {
            foreach (var poly in new[] { a, b })
                for (var i = 0; i < 4; i++)
                {
                    var e = poly[(i + 1) % 4] - poly[i];
                    if (e.sqrMagnitude < 1e-12f) continue;
                    var axis = new Vector2(-e.y, e.x);
                    Project(a, axis, out var aMin, out var aMax);
                    Project(b, axis, out var bMin, out var bMax);
                    if (aMax < bMin || bMax < aMin) return false;
                }
            return true;
        }

        private static void Project(Vector2[] poly, Vector2 axis, out float min, out float max)
        {
            min = max = Vector2.Dot(poly[0], axis);
            for (var i = 1; i < poly.Length; i++)
            {
                var d = Vector2.Dot(poly[i], axis);
                if (d < min) min = d;
                if (d > max) max = d;
            }
        }

        private void Rebuild()
        {
            if (holes.Count == 0)
            {
                top.sharedMesh = originalMesh;
                return;
            }
            if (cutMesh == null) cutMesh = new Mesh { name = originalMesh.name + "_Cut" };
            var outer = new List<Vector2> { topRect.min, new Vector2(topRect.xMax, topRect.yMin), topRect.max, new Vector2(topRect.xMin, topRect.yMax) };
            var loops = new List<List<Vector2>> { outer };
            foreach (var h in holes)
            {
                // 구멍은 바깥 테두리와 반대 방향(시계 방향)으로 돈다.
                var c = Corners(h.Center, h.Yaw, holeSize * 0.5f);
                var loop = new List<Vector2>(c);
                if (SignedArea(loop) > 0f) loop.Reverse();
                loops.Add(loop);
            }
            if (SignedArea(outer) < 0f) outer.Reverse();
            PolygonMesh.Build(cutMesh, loops, bottomY, topY, uvScale);
            top.sharedMesh = cutMesh;
        }

        private static float SignedArea(List<Vector2> loop)
        {
            var a = 0f;
            for (var i = 0; i < loop.Count; i++)
            {
                var p = loop[i];
                var q = loop[(i + 1) % loop.Count];
                a += p.x * q.y - q.x * p.y;
            }
            return a * 0.5f;
        }
    }
}
