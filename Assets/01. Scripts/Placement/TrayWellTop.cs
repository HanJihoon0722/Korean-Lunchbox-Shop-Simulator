// 작업대 상판. 인테리어 모드에서 공용 트레이를 꽂는 홈을 아무 자리에 파고 다시 메운다. 홈이 있으면 구멍 뚫린 상판 메시를 새로 만든다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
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
            public int Kind;
        }

        private struct Hole
        {
            public Vector2 Center;
            public float Yaw;
            public int Kind;
            public TraySlot Slot;
        }

        // 공용 트레이 말고 더 팔 수 있는 홈 한 종류 (반찬 트레이).
        [System.Serializable]
        private struct WellKind
        {
            public Vector2 holeSize;
            public float cornerRadius;
            public TraySlot wellPrefab;
            public Transform holeGhost;
            public Transform patchGhost;
            [Tooltip("홈 파기에서 이 홈을 겨눌 때 띄우는 안내(UI 키).")]
            public string cutHint;
            [Tooltip("앞 종류에서 E로 이 홈으로 바꿀 때 띄우는 안내(UI 키).")]
            public string switchHint;
            [Tooltip("이 상품(그 홈에 꽂는 트레이)을 살 수 있는 레벨부터 판다. 비우면 처음부터 판다.")]
            public ShopItemData unlockItem;
        }

        [Tooltip("상판 메시. 홈이 없으면 원래 메시를, 있으면 구멍 뚫린 메시를 쓴다. 홈도 이 오브젝트 아래에 붙는다.")]
        [SerializeField] private MeshFilter top;
        [Tooltip("상판에 뚫는 구멍 크기(m). 트레이 테두리가 구멍 가장자리에 걸리도록 트레이 윗면보다 조금 작다.")]
        [SerializeField] private Vector2 holeSize = new Vector2(0.318f, 0.222f);
        [Tooltip("구멍 네 모서리의 둥근 반지름(m). 트레이 윗면 모서리에 맞춘다.")]
        [SerializeField] private float cornerRadius = 0.025f;
        [Tooltip("둥근 모서리 하나를 나누는 조각 수.")]
        [SerializeField] private int cornerSegments = 6;
        [Tooltip("홈 벽 두께(m). 홈끼리, 상판 끝과의 거리를 잴 때 구멍 바깥으로 더한다.")]
        [SerializeField] private float wallThickness = 0.002f;
        [Tooltip("상판 네 변에서 홈 벽까지 비워 둘 거리(m). 다리 기둥이 상판 끝에서 5.9cm 안쪽까지 오므로, 그 줄 전체를 비워 기둥과 상판 아래 테두리가 홈 안에 보이지 않게 한다.")]
        [SerializeField] private float edgeMargin = 0.065f;
        [Tooltip("상판 네 모서리에서 따로 더 비워 둘 정사각형 한 변(m). edgeMargin이 기둥 줄을 이미 비우므로 지금은 0이다.")]
        [SerializeField] private float cornerKeepout = 0f;
        [Tooltip("홈과 홈 사이 최소 간격(m).")]
        [SerializeField] private float holeGap = 0.01f;
        [Tooltip("팔 수 없는 자리를 겨누면 가장 가까운 팔 수 있는 자리로 이 거리(m)까지 밀어 붙인다(홈 가운데 기준이라 상판 구석을 겨눠도 붙도록 홈 크기보다 넉넉히). 상판 끝과 모서리, 다른 홈 옆에 딱 붙게 한다.")]
        [SerializeField] private float snapDistance = 0.3f;
        [Tooltip("정해 준 자리(Spot)의 홈 크기에서 이 비율 안쪽을 겨누면 그 자리에 딱 맞춘다.")]
        [SerializeField, Range(0f, 1f)] private float spotInside = 0.8f;
        [Tooltip("플레이어가 홈을 팔 때와 메울 때 나는 소리.")]
        [SerializeField] private SoundData cutSound;
        [SerializeField] private SoundData fillSound;
        [Tooltip("홈 위로 이 높이(m)까지 다른 물건이나 기구가 있으면 파지 못한다.")]
        [SerializeField] private float clearHeight = 0.08f;
        [Tooltip("새로 만드는 상판 메시의 UV 배율(1m당).")]
        [SerializeField] private float uvScale = 1f;
        [SerializeField] private TraySlot wellPrefab;
        [Tooltip("팔 자리 미리보기의 본. 렌더러는 그리지 않고 PlacementPreview가 복제해 쓴다.")]
        [SerializeField] private Transform holeGhost;
        [Tooltip("메울 자리 미리보기의 본.")]
        [SerializeField] private Transform patchGhost;
        [Tooltip("공용 트레이 홈(위 값, 0번) 다음으로 팔 수 있는 홈. 홈 파기에서 E를 누를 때마다 차례로 바꾼다 (1번 반찬 트레이).")]
        [SerializeField] private WellKind[] otherKinds = new WellKind[0];

        // 씬에 처음부터 파 둘 홈. center는 상판 메시 기준 (x, z), yaw는 상판 기준 각도(도)다.
        [System.Serializable]
        private struct StartHole
        {
            public Vector2 center;
            public float yaw;
            [Tooltip("홈 종류. 0은 공용 트레이, 1부터는 otherKinds 순서다.")]
            public int kind;
            [Tooltip("처음부터 꽂아 둘 트레이. 비워 두면 빈 홈이다.")]
            public Item tray;
        }

        [Tooltip("게임을 시작하면 미리 파 두는 홈과 거기 꽂을 트레이.")]
        [SerializeField] private StartHole[] startHoles = new StartHole[0];

        private readonly List<Hole> holes = new List<Hole>();
        private readonly Collider[] overlaps = new Collider[16];
        private Mesh originalMesh;
        private Mesh cutMesh;
        private readonly List<Mesh> ghostMeshes = new List<Mesh>();
        // 상판 메시 기준 윗면 사각형과 아랫면, 윗면 높이.
        private Rect topRect;
        private float bottomY;
        private float topY;

        // 튜토리얼이 정해 준 공용 트레이 홈 자리(상판 메시 기준 x, z). 그 안쪽을 겨누면 여기에 맞춘다. 없으면 null이다.
        public Vector2? Spot { get; set; }
        // 상판 메시 기준 자리의 월드 위치와 방향.
        public Pose PoseAt(Vector2 center) => HolePose(center, 0f);
        // 그 자리에 공용 트레이 홈을 돌리지 않고 팔 수 있는지.
        public bool CanCut(Vector2 center) => Fits(center, 0f, 0) && !Blocked(HolePose(center, 0f), 0);

        private bool InsideSpot(Vector2 off)
        {
            var half = Size(0) * (0.5f * spotInside);
            return Mathf.Abs(off.x) <= half.x && Mathf.Abs(off.y) <= half.y;
        }

        public int KindCount => 1 + otherKinds.Length;

        // level에서 팔 수 있는 홈 종류 수. 잠긴 종류부터는 고르지 못한다.
        public int OpenKinds(int level)
        {
            var count = 1;
            while (count < KindCount && (otherKinds[count - 1].unlockItem == null || otherKinds[count - 1].unlockItem.UnlockLevel <= level)) count++;
            return count;
        }

        private WellKind KindAt(int kind) => kind <= 0 || kind > otherKinds.Length
            ? new WellKind { holeSize = holeSize, cornerRadius = cornerRadius, wellPrefab = wellPrefab, holeGhost = holeGhost, patchGhost = patchGhost, cutHint = "hint.cutWell" }
            : otherKinds[kind - 1];

        private Vector2 Size(int kind) => KindAt(kind).holeSize;

        public Transform HoleGhostFor(int kind) => KindAt(kind).holeGhost;
        public Transform PatchGhostFor(int kind) => KindAt(kind).patchGhost;
        public string CutHint(int kind) => KindAt(kind).cutHint;
        public string SwitchHint(int kind) => KindAt(kind).switchHint;

        private void Awake()
        {
            originalMesh = top.sharedMesh;
            var b = originalMesh.bounds;
            topRect = Rect.MinMaxRect(b.min.x, b.min.z, b.max.x, b.max.z);
            bottomY = b.min.y;
            topY = b.max.y;
            // 미리보기 판을 구멍과 같은 둥근 사각형으로 바꾼다. 메움 판은 홈 벽까지 덮도록 벽 두께만큼 크다.
            for (var k = 0; k < KindCount; k++)
            {
                var kind = KindAt(k);
                ShapeGhost(kind.holeGhost, kind.holeSize * 0.5f, kind.cornerRadius);
                ShapeGhost(kind.patchGhost, kind.holeSize * 0.5f + Vector2.one * wallThickness, kind.cornerRadius + wallThickness);
            }
            // 미리보기 판은 본으로만 쓰므로 작업대에서 떼어 둔다. 자식으로 두면 작업대를 옮길 때 미리보기에 함께 복제되고,
            // 내려놓으며 숨김(forceRenderingOff)이 풀려 상판 아래에 판이 보인다.
            for (var k = 0; k < KindCount; k++)
            {
                var kind = KindAt(k);
                if (kind.holeGhost != null) kind.holeGhost.SetParent(null, true);
                if (kind.patchGhost != null) kind.patchGhost.SetParent(null, true);
            }
        }

        // 트레이 Item.Awake가 끝난 뒤에 꽂아야 해서 Start에서 판다.
        private void Start()
        {
            foreach (var start in startHoles)
            {
                Cut(start.center, start.yaw, start.kind);
                if (start.tray != null) holes[holes.Count - 1].Slot.Receive(start.tray);
            }
        }

        private void OnDestroy()
        {
            if (cutMesh != null) Destroy(cutMesh);
            foreach (var m in ghostMeshes) Destroy(m);
            for (var k = 0; k < KindCount; k++)
            {
                var kind = KindAt(k);
                if (kind.holeGhost != null) Destroy(kind.holeGhost.gameObject);
                if (kind.patchGhost != null) Destroy(kind.patchGhost.gameObject);
            }
        }


        // 본의 판 렌더러(Quad)를 위를 보는 둥근 사각형 판으로 바꾸고 숨긴다.
        private void ShapeGhost(Transform ghost, Vector2 half, float radius)
        {
            if (ghost == null) return;
            var loop = RoundedLoop(Vector2.zero, 0f, half, radius);
            var vertices = new List<Vector3> { Vector3.zero };
            foreach (var p in loop) vertices.Add(new Vector3(p.x, 0f, p.y));
            var indices = new List<int>();
            // 반시계 고리라 위에서 보이도록 (0, i+1, i) 순서로 잇는다.
            for (var i = 0; i < loop.Count; i++)
            {
                indices.Add(0);
                indices.Add((i + 1) % loop.Count + 1);
                indices.Add(i + 1);
            }
            var mesh = new Mesh { name = "WellGhost" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            ghostMeshes.Add(mesh);
            foreach (var r in ghost.GetComponentsInChildren<Renderer>())
            {
                var filter = r.GetComponent<MeshFilter>();
                if (filter != null)
                {
                    filter.sharedMesh = mesh;
                    r.transform.localRotation = Quaternion.identity;
                    r.transform.localScale = Vector3.one;
                }
                // 편집 중 씬 창에 보이지 않게 렌더러를 꺼 두고, 플레이에서는 켜되 그리지 않는다.
                r.enabled = true;
                r.forceRenderingOff = true;
            }
        }

        // 둥근 사각형 윤곽. 반시계(위에서 볼 때 x에서 z 방향)로 돈다.
        private List<Vector2> RoundedLoop(Vector2 center, float yaw, Vector2 half, float radius)
        {
            var rad = yaw * Mathf.Deg2Rad;
            var u = new Vector2(Mathf.Cos(rad), -Mathf.Sin(rad));
            var v = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
            var r = Mathf.Min(radius, half.x, half.y);
            var segments = Mathf.Max(1, cornerSegments);
            var loop = new List<Vector2>();
            var corners = new[] { new Vector2(1f, 1f), new Vector2(-1f, 1f), new Vector2(-1f, -1f), new Vector2(1f, -1f) };
            for (var c = 0; c < 4; c++)
            {
                var o = new Vector2(corners[c].x * (half.x - r), corners[c].y * (half.y - r));
                for (var i = 0; i <= segments; i++)
                {
                    var a = (c * 90f + 90f * i / segments) * Mathf.Deg2Rad;
                    var p = o + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                    loop.Add(center + u * p.x + v * p.y);
                }
            }
            return loop;
        }

        // 시선이 상판 윗면에 닿은 자리. yaw는 상판 기준으로 돌린 각도(도), kind는 팔 홈 종류다. 윗면 밖이면 false.
        public bool TryAim(Ray ray, float reach, float yaw, int kind, out Aim aim)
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
                if (!Overlap(Corners(holes[i].Center, holes[i].Yaw, Size(holes[i].Kind) * 0.5f), new[] { point, point, point, point })) continue;
                aim = new Aim { Hole = i, Center = holes[i].Center, Yaw = holes[i].Yaw, Kind = holes[i].Kind, Pose = HolePose(holes[i].Center, holes[i].Yaw), Valid = true };
                return true;
            }
            var center = Snap(point, yaw, kind);
            if (kind == 0 && Spot is Vector2 spot && InsideSpot(point - spot) && Fits(spot, 0f, kind))
            {
                center = spot;
                yaw = 0f;
            }
            aim = new Aim { Hole = -1, Center = center, Yaw = yaw, Kind = kind, Pose = HolePose(center, yaw) };
            aim.Valid = Fits(center, yaw, kind) && !Blocked(aim.Pose, kind);
            return true;
        }

        public void Apply(Aim aim)
        {
            if (!aim.Valid) return;
            var sound = aim.Hole >= 0 ? fillSound : cutSound;
            if (sound != null) sound.Play(aim.Pose.position);
            if (aim.Hole >= 0) Fill(aim.Hole);
            else Cut(aim.Center, aim.Yaw, aim.Kind);
        }

        // 파 둔 홈 하나. 저장할 때 읽는다.
        public struct Well
        {
            public Vector2 Center;
            public float Yaw;
            public int Kind;
            public TraySlot Slot;
        }

        public IEnumerable<Well> Wells
        {
            get
            {
                foreach (var h in holes) yield return new Well { Center = h.Center, Yaw = h.Yaw, Kind = h.Kind, Slot = h.Slot };
            }
        }

        public void ClearWells()
        {
            while (holes.Count > 0) Fill(holes.Count - 1);
        }

        // 저장한 홈을 다시 파고, 트레이를 꽂을 칸을 돌려준다.
        public TraySlot Restore(Vector2 center, float yaw, int kind)
        {
            Cut(center, yaw, kind);
            return holes[holes.Count - 1].Slot;
        }

        private void Cut(Vector2 center, float yaw, int kind)
        {
            var slot = Instantiate(KindAt(kind).wellPrefab, top.transform);
            slot.transform.localPosition = new Vector3(center.x, topY, center.y);
            slot.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            holes.Add(new Hole { Center = center, Yaw = yaw, Kind = kind, Slot = slot });
            Rebuild();
        }

        private void Fill(int index)
        {
            // 꽂혀 있던 트레이는 메운 상판 위 같은 자리에 그대로 놓인다.
            var slot = holes[index].Slot;
            if (slot.HasTray)
            {
                var tray = slot.Tray;
                var pose = HolePose(holes[index].Center, holes[index].Yaw);
                tray.PlaceAt(new Pose(pose.position - pose.rotation * Vector3.up * tray.LocalBox.min.y, tray.transform.rotation));
            }
            Destroy(slot.gameObject);
            holes.RemoveAt(index);
            Rebuild();
        }

        private Pose HolePose(Vector2 center, float yaw)
        {
            var t = top.transform;
            return new Pose(t.TransformPoint(new Vector3(center.x, topY, center.y)), t.rotation * Quaternion.Euler(0f, yaw, 0f));
        }

        // 홈 벽까지 상판 가장자리와 다리 자리 안쪽에 들어가고 다른 홈과 떨어져 있는지.
        private bool Fits(Vector2 center, float yaw, int kind)
        {
            var half = Size(kind) * 0.5f + Vector2.one * wallThickness;
            var corners = Corners(center, yaw, half);
            foreach (var c in corners)
                if (c.x < topRect.xMin + edgeMargin || c.x > topRect.xMax - edgeMargin || c.y < topRect.yMin + edgeMargin || c.y > topRect.yMax - edgeMargin) return false;
            var k = Vector2.one * (cornerKeepout * 0.5f);
            foreach (var corner in new[] { topRect.min, topRect.max, new Vector2(topRect.xMin, topRect.yMax), new Vector2(topRect.xMax, topRect.yMin) })
                if (Overlap(corners, Corners(corner, 0f, k))) return false;
            var spaced = Corners(center, yaw, half + Vector2.one * (holeGap * 0.5f));
            foreach (var h in holes)
                if (Overlap(spaced, Corners(h.Center, h.Yaw, Size(h.Kind) * 0.5f + Vector2.one * (wallThickness + holeGap * 0.5f)))) return false;
            return true;
        }

        // 팔 수 없는 자리면 상판 끝, 모서리 다리 자리, 다른 홈에서 겹친 만큼 밀어낸다. 너무 멀리 밀려야 하면 겨눈 자리를 그대로 돌려준다.
        private Vector2 Snap(Vector2 point, float yaw, int kind)
        {
            if (Fits(point, yaw, kind)) return point;
            var half = Size(kind) * 0.5f + Vector2.one * wallThickness;
            var rad = yaw * Mathf.Deg2Rad;
            var cos = Mathf.Abs(Mathf.Cos(rad));
            var sin = Mathf.Abs(Mathf.Sin(rad));
            // 돌린 홈을 감싸는 축 정렬 사각형의 반 크기.
            // 끝에 딱 맞춘 값이 계산 오차로 밖에 걸리지 않게 0.5mm 안쪽으로 둔다.
            var extent = new Vector2(cos * half.x + sin * half.y, sin * half.x + cos * half.y) + Vector2.one * 0.0005f;
            var c = point;
            for (var pass = 0; pass < 4; pass++)
            {
                c.x = ClampAxis(c.x, topRect.xMin + edgeMargin + extent.x, topRect.xMax - edgeMargin - extent.x);
                c.y = ClampAxis(c.y, topRect.yMin + edgeMargin + extent.y, topRect.yMax - edgeMargin - extent.y);
                var k = cornerKeepout * 0.5f;
                // 모서리 다리 자리에서는 홈의 긴 변 방향으로 민다. 구석 홈이 끝에 붙은 채 옆으로 비켜 다른 홈과 한 줄로 선다.
                foreach (var corner in new[] { topRect.min, topRect.max, new Vector2(topRect.xMin, topRect.yMax), new Vector2(topRect.xMax, topRect.yMin) })
                {
                    var dx = k + extent.x - Mathf.Abs(c.x - corner.x);
                    var dy = k + extent.y - Mathf.Abs(c.y - corner.y);
                    if (dx <= 0f || dy <= 0f) continue;
                    if (extent.x >= extent.y) c.x += Mathf.Sign(c.x - corner.x) * dx;
                    else c.y += Mathf.Sign(c.y - corner.y) * dy;
                }
                var spaced = half + Vector2.one * (holeGap * 0.5f);
                foreach (var h in holes)
                    c += PushOut(Corners(c, yaw, spaced), c, Corners(h.Center, h.Yaw, Size(h.Kind) * 0.5f + Vector2.one * (wallThickness + holeGap * 0.5f)), h.Center);
                if (Fits(c, yaw, kind)) break;
            }
            return Fits(c, yaw, kind) && (c - point).magnitude <= snapDistance ? c : point;
        }

        // 범위가 뒤집혀 있으면(상판보다 홈이 크면) 가운데로 둔다.
        private static float ClampAxis(float value, float min, float max) =>
            min > max ? (min + max) * 0.5f : Mathf.Clamp(value, min, max);

        // 볼록 사각형 a가 b와 겹치면, a를 b 밖으로 내보내는 가장 짧은 이동(분리축 기준). 겹치지 않으면 0.
        private static Vector2 PushOut(Vector2[] a, Vector2 aCenter, Vector2[] b, Vector2 bCenter)
        {
            var best = float.MaxValue;
            var push = Vector2.zero;
            foreach (var poly in new[] { a, b })
                for (var i = 0; i < 4; i++)
                {
                    var e = poly[(i + 1) % 4] - poly[i];
                    if (e.sqrMagnitude < 1e-12f) continue;
                    var axis = new Vector2(-e.y, e.x).normalized;
                    Project(a, axis, out var aMin, out var aMax);
                    Project(b, axis, out var bMin, out var bMax);
                    var overlap = Mathf.Min(aMax - bMin, bMax - aMin);
                    if (overlap <= 0f) return Vector2.zero;
                    if (overlap >= best) continue;
                    best = overlap;
                    push = axis * ((Vector2.Dot(aCenter - bCenter, axis) < 0f ? -1f : 1f) * (overlap + 0.0005f));
                }
            return push;
        }

        // 홈 위에 이 작업대 밖의 물건이나 기구가 걸쳐 있는지.
        private bool Blocked(Pose pose, int kind)
        {
            var size = Size(kind);
            var half = new Vector3(size.x * 0.5f, clearHeight * 0.5f, size.y * 0.5f);
            var center = pose.position + pose.rotation * new Vector3(0f, clearHeight * 0.5f + 0.002f, 0f);
            var count = Physics.OverlapBoxNonAlloc(center, half, overlaps, pose.rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
                // 플레이어 몸(CharacterController)은 작업대 앞에 붙어 서 있어도 막지 않는다.
                if (!overlaps[i].transform.IsChildOf(transform) && !(overlaps[i] is CharacterController)) return true;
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
                // 구멍은 모서리가 둥근 사각형이고, 바깥 테두리와 반대 방향(시계 방향)으로 돈다.
                var loop = RoundedLoop(h.Center, h.Yaw, Size(h.Kind) * 0.5f, KindAt(h.Kind).cornerRadius);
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
