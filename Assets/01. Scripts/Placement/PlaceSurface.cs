// 물건을 내려놓을 수 있는 면. 같은 오브젝트의 BoxCollider 윗면(벽은 옆면)을 놓는 범위로 쓰고, 놓을 자리를 계산한다
using System.Collections.Generic;
using Dosirak.Cooking;
using UnityEngine;
using UnityEngine.Serialization;

namespace Dosirak.Placement
{
    public enum SurfaceKind
    {
        // 기구나 선반의 윗면. 물건과 조리 기구를 놓는다.
        Top,
        // 바닥. 물건과 조리 기구에 더해 가구, 바닥 장식, 깔개를 그리드로 놓는다.
        Floor,
        // 벽. 벽 장식을 BoxCollider의 옆면에 그리드로 붙인다.
        Wall,
    }

    // 그리드를 놓는 면 하나. Corner에서 U, V 방향으로 Width, Height만큼 펼쳐지고 Normal 쪽을 본다.
    public struct SurfaceFace
    {
        public Vector3 Corner;
        public Vector3 U;
        public Vector3 V;
        public Vector3 Normal;
        public float Width;
        public float Height;
    }

    [RequireComponent(typeof(BoxCollider))]
    public class PlaceSurface : MonoBehaviour
    {
        // 겹침 검사에서 면에 딱 붙은 물건까지 겹친다고 보지 않도록 줄이는 여유.
        [SerializeField] private float overlapMargin = 0.002f;
        // 벽이나 다른 물건에 겹칠 때 옆으로 밀어내기를 반복하는 최대 횟수.
        [SerializeField] private int pushIterations = 4;
        // 다른 물건을 가리켜 놓을 때 보는 쪽으로 물러나며 빈자리를 찾는 간격(m).
        [SerializeField] private float pullStep = 0.02f;
        // 옆에 나란히 선 것과의 겹침을 옆으로 풀 때 물건 상자를 위아래로 늘이는 길이(m). 어떤 물건 폭보다도 커야 한다.
        [SerializeField] private float tallProbe = 4f;
        // 다른 물건 윗면을 가리켜 놓을 때 앞면으로 보고 붙일 후보에서 빼는 기준. 면 바깥 방향과 보는 쪽 사이 cos가 이보다 크면 앞면이다.
        [SerializeField] private float frontDot = 0.7f;
        // 예전 bool isFloor(0, 1)가 그대로 Top, Floor로 읽힌다.
        [FormerlySerializedAs("isFloor")]
        [SerializeField] private SurfaceKind kind = SurfaceKind.Top;

        private BoxCollider box;
        private BoxCollider probe;
        private readonly Collider[] overlaps = new Collider[8];
        private readonly List<Vector3> pulls = new List<Vector3>();
        private readonly List<Movable> packs = new List<Movable>();
        private BoxCollider packProbe;
        // 마지막 PushOut이 밀려 붙은 물건이나 택배 상자 충돌체와 밀린 방향. 없으면 null.
        private Collider pushedBy;
        private Vector3 pushedDir;
        private readonly List<KeyValuePair<float, Vector3>> faces = new List<KeyValuePair<float, Vector3>>();

        public SurfaceKind Kind => kind;
        public bool IsFloor => kind == SurfaceKind.Floor;

        // 윗면의 최소 모서리(면 기준 왼쪽 뒤). 그리드 칸의 기준점이다.
        public Vector3 TopCorner
        {
            get
            {
                var t = transform;
                return t.TransformPoint(box.center + new Vector3(-box.size.x, box.size.y, -box.size.z) * 0.5f);
            }
        }

        // 윗면 전체. 바닥 그리드 표시에 쓴다.
        public SurfaceFace TopFace
        {
            get
            {
                var t = transform;
                var scale = t.lossyScale;
                return new SurfaceFace
                {
                    Corner = TopCorner, U = t.right, V = t.forward, Normal = t.up,
                    Width = box.size.x * Mathf.Abs(scale.x), Height = box.size.z * Mathf.Abs(scale.z),
                };
            }
        }

        private void Awake() => box = GetComponent<BoxCollider>();

        private void OnDestroy()
        {
            if (probe != null) Destroy(probe.gameObject);
            if (packProbe != null) Destroy(packProbe.gameObject);
        }

        // 시선이 가리키는 곳에 물건을 놓을 자리. 미리보기와 실제 내려놓기가 모두 이 결과를 쓴다.
        // 시선이 면에 닿은 점이 물건 바닥 중심이 된다. 면 끝에서는 물건이 면 밖으로 걸쳐도 된다.
        // 벽이나 다른 물건과 겹치면 옆으로 밀어 딱 붙인다. 밀린 바닥 중심이 면 밖이면 놓지 못한다.
        // 이 파일의 TryGet들은 겹쳐서 놓지 못할 때도 마지막 자리를 pose에 넣는다(빨간 미리보기용). 자리를 계산하지 못했으면 pose는 기본값이다.
        // itemBox는 물건 루트 기준 충돌 상자다. pose는 물건 루트가 놓일 위치와 회전이다. yaw는 면 방향에서 더 돌리는 각도(도)다.
        // blockedAt은 시선이 이 면보다 먼저 다른 물건이나 기구에 맞은 점이다. 있으면 그 점 바로 아래 자리에서 물러나며
        // 겹치지 않는 첫 자리에 딱 붙인다(물건 바닥 윤곽 대각선만큼까지). 그 안에 빈자리가 없으면 그 자리를 pose에 넣고 false를 돌려준다(겹친 빨간 미리보기용).
        // blockedNormal은 맞은 면의 법선이다. 옆면을 가리켰으면 그 면에서 곧장 물러나(벽에 붙일 때처럼) 앞뒤로 어긋나지 않게 붙고, 윗면이면 가리킨 점에서 가까운 옆면 쪽부터, 그래도 안 되면 보는 쪽으로 물러난다.
        public bool TryGetPose(Ray ray, float maxDistance, Bounds itemBox, out Pose pose, float yaw = 0f, Vector3? blockedAt = null, Vector3 blockedNormal = default) =>
            TryGetPose(ray, maxDistance, itemBox, Quaternion.LookRotation(transform.forward, transform.up) * Quaternion.Euler(0f, yaw, 0f),
                new Vector3(itemBox.center.x, itemBox.min.y, itemBox.center.z), blockedAt, blockedNormal, out pose);

        // 조리 기구처럼 돌려서 놓는 것. rotation은 놓일 방향이다. 시선이 닿은 점에 충돌 상자 중심 대신 루트 원점(모델 바닥 중앙)을 놓아,
        // 돌려도 모델 몸통이 제자리에서 돈다. 손잡이 등으로 충돌 상자가 한쪽으로 치우친 모델도 흔들리지 않는다.
        public bool TryGetPose(Ray ray, float maxDistance, Bounds itemBox, Quaternion rotation, out Pose pose, Vector3? blockedAt = null, Vector3 blockedNormal = default) =>
            TryGetPose(ray, maxDistance, itemBox, rotation, new Vector3(0f, itemBox.min.y, 0f), blockedAt, blockedNormal, out pose);

        // 기본값 Pose는 회전 네 값이 모두 0이다. 계산된 자리의 회전은 단위 쿼터니언이라 0이 될 수 없다.
        public static bool HasPose(Pose pose) =>
            pose.rotation.x != 0f || pose.rotation.y != 0f || pose.rotation.z != 0f || pose.rotation.w != 0f;

        // 시선 앞의 물건과 기구를 통과해 그 뒤에서 처음 만나는 놓는 면(벽 제외)을 찾는다. 벽처럼 그 밖의 것에 먼저 막히면 null.
        // 화분이나 워머를 가리켜도 그 아래 테이블에 빨간 미리보기를 겹쳐 보이기 위해 쓴다. buffer는 부르는 쪽이 가진다.
        public static PlaceSurface FindBehind(Ray ray, float reach, RaycastHit[] buffer)
        {
            var count = Physics.RaycastNonAlloc(ray, buffer, reach);
            System.Array.Sort(buffer, 0, count, ByDistance);
            for (var i = 0; i < count; i++)
            {
                var c = buffer[i].collider;
                if (c.TryGetComponent<PlaceSurface>(out var surface)) return surface.kind == SurfaceKind.Wall ? null : surface;
                if (c.GetComponentInParent<Item>() == null && c.GetComponentInParent<Movable>() == null) return null;
            }
            return null;
        }

        // 기구 안쪽 벽이나 천장(냉장고 맨 위 칸의 뒷벽 등)을 가리켰을 때 그 점 바로 아래의 선반을, 바깥 옆면이나 문, 가게 벽(Wall)을 가리켰을 때 그 앞 바닥을 찾는다.
        // start는 맞은 점에서 벽 바깥쪽으로 놓을 물건 바닥 윤곽의 짧은 변 절반(itemBox)만큼 떨어진 점이다. 선반과 뒷벽 사이 틈으로 빠지지 않게 한다.
        // start에서 아래로 쏜 시선으로 TryGetPose를 부르면 바닥에 시선을 댄 것처럼 옆으로 밀려(구석이면 두 벽에) 딱 붙는다.
        public static PlaceSurface FindBelow(RaycastHit hit, float reach, RaycastHit[] buffer, Bounds itemBox, out Vector3 start)
        {
            var outward = Vector3.ProjectOnPlane(hit.normal, Vector3.up);
            var inset = Mathf.Min(itemBox.extents.x, itemBox.extents.z);
            start = hit.point + hit.normal * 0.001f + (outward.sqrMagnitude > 1e-4f ? outward.normalized * inset : Vector3.zero);
            var owner = hit.collider.GetComponentInParent<Movable>();
            var wall = hit.collider.TryGetComponent<PlaceSurface>(out var hitSurface) && hitSurface.kind == SurfaceKind.Wall;
            if ((owner == null && !wall) || hit.collider.GetComponentInParent<Item>() != null) return null;
            var count = Physics.RaycastNonAlloc(new Ray(start, Vector3.down), buffer, reach);
            System.Array.Sort(buffer, 0, count, ByDistance);
            for (var i = 0; i < count; i++)
            {
                var c = buffer[i].collider;
                if (c.TryGetComponent<PlaceSurface>(out var surface))
                    return surface.kind != SurfaceKind.Wall ? surface : null;
                // 선반 위의 물건이나 다른 기구는 지나치고, 그 밖의 것(기구의 다른 벽 등)에 막히면 없다.
                var mover = c.GetComponentInParent<Movable>();
                if (c.GetComponentInParent<Item>() == null && (mover == null || mover == owner)) return null;
            }
            return null;
        }

        // 아래 것(below 루트, belowBox는 그 루트 위치와 방향 기준 상자) 윗면 가운데에 방향까지 맞춰 올리는 자리.
        // 택배 상자 위의 상자, 쌀 포대 위의 포대에 쓴다. 올린 자리가 다른 것(위 선반, 천장)과 겹치면 그 자리를 pose에 넣고 false다.
        // margin은 아래 것 윗면에 딱 붙은 것을 겹침으로 보지 않도록 줄이는 여유다.
        public static bool TryGetStackPose(Transform below, Bounds belowBox, Bounds itemBox, float margin, out Pose pose)
        {
            var rotation = below.rotation;
            var top = below.position + rotation * new Vector3(belowBox.center.x, belowBox.max.y, belowBox.center.z);
            var position = top - rotation * new Vector3(itemBox.center.x, itemBox.min.y, itemBox.center.z);
            pose = new Pose(position, rotation);
            var center = position + rotation * (itemBox.center + Vector3.up * margin);
            var half = itemBox.extents - Vector3.one * margin;
            return !Physics.CheckBox(center, half, rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }

        private static readonly IComparer<RaycastHit> ByDistance = Comparer<RaycastHit>.Create((a, b) => a.distance.CompareTo(b.distance));

        // pivot은 시선이 닿은 점에 놓을 물건 기준 점이다.
        private bool TryGetPose(Ray ray, float maxDistance, Bounds itemBox, Quaternion rotation, Vector3 pivot, Vector3? blockedAt, Vector3 blockedNormal, out Pose pose)
        {
            pose = default;
            if (kind == SurfaceKind.Wall) return false;
            var t = transform;
            var top = t.TransformPoint(box.center + Vector3.up * (box.size.y * 0.5f));

            var aim = blockedAt.HasValue ? new Ray(blockedAt.Value + t.up * 0.001f, -t.up) : ray;
            if (!new Plane(t.up, top).Raycast(aim, out var distance) || distance > maxDistance) return false;
            var point = aim.GetPoint(distance);
            if (!IsOnTop(point, top)) return false;

            var position = point - rotation * pivot;
            if (!blockedAt.HasValue)
            {
                var start = position;
                var pushed = PushOut(ref position, rotation, itemBox, Physics.DefaultRaycastLayers, t.up, Vector3.up, false);
                // 옆 물건이나 상자에 밀려 붙었으면 그것과 안쪽 끝을 맞춰 줄을 세운다.
                if (pushed && Align(position, pushedDir, rotation, itemBox, pushedBy, t.up, ViewOn(ray, t.up), out var lined)
                    && IsOnTop(lined + rotation * pivot, top))
                    position = lined;
                pose = new Pose(position, rotation);
                if (pushed && IsOnTop(position + rotation * pivot, top)) return true;
                // 옆으로 밀어 풀지 못하면(냉장고 문 아래 턱처럼 위아래로 빠지는 겹침) 아래 방법대로 blockedNormal 쪽(없으면 보는 쪽)으로 물러나 붙인다.
                position = start;
            }

            // 가리킨 면에서 곧장 물러나며 처음 빈 자리를 찾고, 그 사이를 반씩 좁혀 딱 붙인다.
            // 윗면을 가리켰으면 가리킨 점에서 가까운 옆면 쪽부터 차례로 해 본다. 내 쪽을 보는 앞면은 빼서, 상자 왼쪽을 가리키면 왼쪽에 붙는다.
            // 상자를 줄 맞춰 붙일 때 옆 상자 윗면을 조금 가리켜도 내 쪽으로 튀어나오지 않게 하기 위해서다. 다 안 되면 보는 쪽으로 물러난다.
            // 앞에 붙이려면 앞면이나 그 앞 바닥을 가리킨다.
            pose = new Pose(position, rotation);
            if (pullStep <= 0f) return false;
            pulls.Clear();
            var side = Vector3.ProjectOnPlane(blockedNormal, t.up);
            var view = ViewOn(ray, t.up);
            var other = blockedAt.HasValue ? BoxBelow(blockedAt.Value, blockedNormal) : null;
            if (side.sqrMagnitude >= 0.25f) pulls.Add(side.normalized);
            else if (other != null) NearFaces(other, blockedAt.Value, t.up, view);
            var faceCount = pulls.Count;
            if (view != Vector3.zero) pulls.Add(view);
            for (var i = 0; i < pulls.Count; i++)
            {
                var back = pulls[i];
                if (!Pull(position, back, rotation, itemBox, out var pulled)) continue;
                // 다른 물건 옆면에 붙었으면 그 물건의 안쪽(보는 쪽 반대) 끝에 줄을 맞춘다. 맞춘 자리가 겹치면 그대로 둔다.
                if (other != null && i < faceCount && Align(pulled, back, rotation, itemBox, other, t.up, view, out var aligned)
                    && IsOnTop(aligned + rotation * pivot, top))
                    pulled = aligned;
                pose = new Pose(pulled, rotation);
                if (IsOnTop(pulled + rotation * pivot, top)) return true;
            }
            return false;
        }

        // 보는 쪽(시선의 수평 반대 방향). 똑바로 내려다보면 영 벡터.
        private static Vector3 ViewOn(Ray ray, Vector3 up)
        {
            var view = Vector3.ProjectOnPlane(-ray.direction, up);
            return view.sqrMagnitude > 1e-6f ? view.normalized : Vector3.zero;
        }

        // position에서 back 쪽으로 물러나며 처음 빈 자리를 찾아 딱 붙인 자리. 물건 바닥 윤곽 대각선만큼까지 빈자리가 없으면 false.
        private bool Pull(Vector3 position, Vector3 back, Quaternion rotation, Bounds itemBox, out Vector3 pulled)
        {
            pulled = position;
            var limit = new Vector2(itemBox.size.x, itemBox.size.z).magnitude;
            float free = -1f, blocked = 0f;
            for (var s = 0f; s <= limit; s += pullStep)
            {
                if (Overlaps(position + back * s, rotation, itemBox, Physics.DefaultRaycastLayers, Vector3.up, false)) { blocked = s; continue; }
                free = s;
                break;
            }
            if (free < 0f) return false;
            for (var i = 0; i < 6 && free > 0f; i++)
            {
                var mid = (blocked + free) * 0.5f;
                if (Overlaps(position + back * mid, rotation, itemBox, Physics.DefaultRaycastLayers, Vector3.up, false)) blocked = mid;
                else free = mid;
            }
            // 겹침 검사는 상자를 여유만큼 줄여 보므로, 물러난 경우 그만큼 더 물러나야 실제 상자가 파고들지 않고 딱 붙는다.
            pulled = position + back * (free > 0f ? free + overlapMargin : 0f);
            return true;
        }

        // 시선이 맞은 점(normal은 맞은 면의 법선)의 상자 충돌체. 상자가 아니면 null.
        private static BoxCollider BoxBelow(Vector3 point, Vector3 normal)
        {
            if (!Physics.Raycast(point + normal * 0.005f, -normal, out var hit, 0.02f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return null;
            return hit.collider as BoxCollider;
        }

        // 물건이나 택배 상자 충돌체(c)가 속한 상자. 택배 상자는 판 대신 상자 전체, 물건은 그 충돌 상자다. 그 밖의 것(기구 벽 등)이면 false.
        private static bool BoxOf(Collider c, out Vector3 center, out Quaternion rotation, out Vector3 half)
        {
            center = default; rotation = Quaternion.identity; half = default;
            var pack = c.GetComponentInParent<Movable>();
            var item = c.GetComponentInParent<Item>();
            if (item == null && pack != null && pack.IsPack)
            {
                var box = pack.LocalBox;
                rotation = pack.transform.rotation;
                center = pack.transform.position + rotation * box.center;
                half = box.extents;
                return true;
            }
            if (item == null || !(c is BoxCollider b)) return false;
            var t = b.transform;
            var scale = t.lossyScale;
            rotation = t.rotation;
            center = t.TransformPoint(b.center);
            half = Vector3.Scale(b.size * 0.5f, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
            return true;
        }

        // pulled는 other(물건이나 택배 상자)의 back 쪽 옆면에 붙은 자리다. 면을 따라 옮겨, 물건과 other의 안쪽(보는 쪽 반대) 끝을 맞춘 자리.
        // 정면에 붙었거나(따라 옮길 방향이 보는 쪽과 직각), 너무 멀리 옮겨야 하거나, 옮긴 자리가 겹치면 false.
        private bool Align(Vector3 pulled, Vector3 back, Quaternion rotation, Bounds itemBox, Collider other, Vector3 up, Vector3 view, out Vector3 aligned)
        {
            aligned = pulled;
            if (other == null || !BoxOf(other, out var otherCenter, out var otherRotation, out var otherHalf)) return false;
            var axis = Vector3.Cross(up, back).normalized;
            var away = -Vector3.Dot(axis, view);
            if (Mathf.Abs(away) < 0.3f) return false;
            if (away < 0f) axis = -axis;
            var otherFar = Vector3.Dot(otherCenter, axis) + Along(otherRotation, otherHalf, axis);
            var itemFar = Vector3.Dot(pulled + rotation * itemBox.center, axis) + Along(rotation, itemBox.extents, axis);
            var shift = otherFar - itemFar;
            if (Mathf.Abs(shift) > new Vector2(itemBox.size.x, itemBox.size.z).magnitude) return false;
            aligned = pulled + axis * shift;
            return !Overlaps(aligned, rotation, itemBox, Physics.DefaultRaycastLayers, Vector3.up, false);
        }

        // rotation으로 돈 상자(반 크기 half)가 axis 방향으로 가운데에서 뻗은 길이.
        private static float Along(Quaternion rotation, Vector3 half, Vector3 axis) =>
            Mathf.Abs(Vector3.Dot(rotation * Vector3.right, axis)) * half.x
            + Mathf.Abs(Vector3.Dot(rotation * Vector3.up, axis)) * half.y
            + Mathf.Abs(Vector3.Dot(rotation * Vector3.forward, axis)) * half.z;

        // other의 옆면 바깥 방향을, 가리킨 점(point)에서 가까운 면부터 pulls에 넣는다. 보는 쪽(view)을 향한 앞면은 넣지 않는다.
        private void NearFaces(BoxCollider other, Vector3 point, Vector3 up, Vector3 view)
        {
            var ot = other.transform;
            var local = ot.InverseTransformPoint(point) - other.center;
            var half = other.size * 0.5f;
            var scale = ot.lossyScale;
            faces.Clear();
            void Add(Vector3 axis, float gap)
            {
                var dir = Vector3.ProjectOnPlane(ot.TransformDirection(axis), up);
                if (dir.sqrMagnitude < 0.25f || Vector3.Dot(dir.normalized, view) > frontDot) return;
                faces.Add(new KeyValuePair<float, Vector3>(gap, dir.normalized));
            }
            Add(Vector3.right, (half.x - local.x) * Mathf.Abs(scale.x));
            Add(Vector3.left, (half.x + local.x) * Mathf.Abs(scale.x));
            Add(Vector3.forward, (half.z - local.z) * Mathf.Abs(scale.z));
            Add(Vector3.back, (half.z + local.z) * Mathf.Abs(scale.z));
            Add(Vector3.up, (half.y - local.y) * Mathf.Abs(scale.y));
            Add(Vector3.down, (half.y + local.y) * Mathf.Abs(scale.y));
            faces.Sort((x, y) => x.Key.CompareTo(y.Key));
            foreach (var f in faces) pulls.Add(f.Value);
        }

        // 가구를 놓을 자리. 시선이 닿은 점 근처에서, 가구 바닥 윤곽의 모서리를 TopCorner 기준 cell 칸에 맞춘다. cell이 0이면 칸에 맞추지 않는다.
        // yaw는 면의 위 방향을 축으로 한 월드 기준 회전 각도(도)다. 비스듬히 돌린 가구는 돌아간 바닥 윤곽을 감싸는 사각형을 칸에 맞춘다. 다른 충돌체(플레이어 포함)와 겹치면 밀어 붙이고, 그래도 겹치면 놓지 못한다.
        // rugsOnly가 켜져 있으면(깔개를 놓을 때) 다른 깔개하고만 겹침을 검사한다. 깔개는 트리거라 다른 가구의 검사에는 잡히지 않는다.
        public bool TryGetGridPose(Ray ray, float maxDistance, Bounds itemBox, float yaw, float cell, bool rugsOnly, out Pose pose)
        {
            pose = default;
            if (kind == SurfaceKind.Wall) return false;
            var t = transform;
            var up = t.up;
            var right = t.right;
            var forward = t.forward;
            var top = t.TransformPoint(box.center + Vector3.up * (box.size.y * 0.5f));
            if (!new Plane(up, top).Raycast(ray, out var distance) || distance > maxDistance) return false;
            var point = ray.GetPoint(distance);
            if (!IsOnTop(point, top)) return false;

            var rotation = Quaternion.AngleAxis(yaw, up) * Quaternion.FromToRotation(Vector3.up, up);
            var itemRight = rotation * Vector3.right;
            var itemForward = rotation * Vector3.forward;
            var halfU = Mathf.Abs(Vector3.Dot(itemRight, right)) * itemBox.extents.x + Mathf.Abs(Vector3.Dot(itemForward, right)) * itemBox.extents.z;
            var halfV = Mathf.Abs(Vector3.Dot(itemRight, forward)) * itemBox.extents.x + Mathf.Abs(Vector3.Dot(itemForward, forward)) * itemBox.extents.z;
            var scale = t.lossyScale;
            var width = box.size.x * Mathf.Abs(scale.x);
            var depth = box.size.z * Mathf.Abs(scale.z);
            if (halfU * 2f > width || halfV * 2f > depth) return false;

            var corner = TopCorner;
            var offset = point - corner;
            var minU = Mathf.Clamp(Snap(Vector3.Dot(offset, right) - halfU, cell), 0f, width - halfU * 2f);
            var minV = Mathf.Clamp(Snap(Vector3.Dot(offset, forward) - halfV, cell), 0f, depth - halfV * 2f);
            var bottomCenter = new Vector3(itemBox.center.x, itemBox.min.y, itemBox.center.z);
            var position = corner + right * (minU + halfU) + forward * (minV + halfV) - rotation * bottomCenter;

            // 벽이나 다른 기구에 겹치면 밀어 붙인다. 밀린 방향은 칸에 다시 맞추지 않고 딱 붙은 자리를 쓴다.
            // 폭이 10cm 단위가 아닌 기구도 벽에 틈 없이 붙고, 밀리지 않은 방향은 칸에 맞은 채로 남는다.
            var pushed = PushOut(ref position, rotation, itemBox, ~0, up, Vector3.up, rugsOnly);
            pose = new Pose(position, rotation);
            return pushed && !Overlaps(position, rotation, itemBox, ~0, Vector3.up, rugsOnly);
        }

        // 시선이 닿은 벽 옆면. normal은 레이캐스트가 맞은 면의 법선이다. 윗면이나 아랫면이면 false.
        public bool TryGetWallFace(Vector3 normal, out SurfaceFace face)
        {
            face = default;
            if (kind != SurfaceKind.Wall) return false;
            var t = transform;
            var scale = t.lossyScale;
            var size = Vector3.Scale(box.size, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
            var alongX = Vector3.Dot(normal, t.right);
            var alongZ = Vector3.Dot(normal, t.forward);
            float depth, width;
            Vector3 outward;
            if (Mathf.Abs(alongX) > 0.9f) { outward = t.right * Mathf.Sign(alongX); depth = size.x; width = size.z; }
            else if (Mathf.Abs(alongZ) > 0.9f) { outward = t.forward * Mathf.Sign(alongZ); depth = size.z; width = size.x; }
            else return false;

            var up = t.up;
            // 벽 장식의 오른쪽(회전의 X축)과 같은 방향이다.
            var u = Vector3.Cross(up, outward);
            var center = t.TransformPoint(box.center) + outward * (depth * 0.5f);
            face = new SurfaceFace
            {
                Corner = center - u * (width * 0.5f) - up * (size.y * 0.5f),
                U = u, V = up, Normal = outward, Width = width, Height = size.y,
            };
            return true;
        }

        // 벽 장식을 놓을 자리. 장식의 뒷면(LocalBox의 -Z면)이 벽에 닿고 앞(+Z)이 벽 바깥을 본다.
        // 시선이 닿은 점 근처에서 장식 윤곽의 모서리를 face.Corner 기준 cell 칸에 맞춘다. 벽을 따라서만 밀어 붙인다.
        public bool TryGetWallPose(SurfaceFace face, Vector3 point, Bounds itemBox, float cell, out Pose pose)
        {
            pose = default;
            var halfU = itemBox.extents.x;
            var halfV = itemBox.extents.y;
            if (halfU * 2f > face.Width || halfV * 2f > face.Height) return false;

            var rotation = Quaternion.LookRotation(face.Normal, face.V);
            var offset = point - face.Corner;
            var minU = Mathf.Clamp(Snap(Vector3.Dot(offset, face.U) - halfU, cell), 0f, face.Width - halfU * 2f);
            var minV = Mathf.Clamp(Snap(Vector3.Dot(offset, face.V) - halfV, cell), 0f, face.Height - halfV * 2f);
            var back = new Vector3(itemBox.center.x, itemBox.center.y, itemBox.min.z);
            var position = face.Corner + face.U * (minU + halfU) + face.V * (minV + halfV) - rotation * back;

            var pushed = PushOut(ref position, rotation, itemBox, ~0, face.Normal, Vector3.forward, false);
            pose = new Pose(position, rotation);
            if (!pushed || Overlaps(position, rotation, itemBox, ~0, Vector3.forward, false)) return false;
            // 밀려서 벽 끝(문, 창구 자리) 밖으로 나가면 놓지 못한다.
            var u = Vector3.Dot(position + rotation * back - face.Corner, face.U);
            return u >= halfU - overlapMargin && u <= face.Width - halfU + overlapMargin;
        }

        // 다른 충돌체와 겹치면 면을 따라 옆으로 밀어 딱 붙인다. 풀 수 없으면 false.
        // up은 면의 법선(이 방향으로는 밀지 않는다), lift는 면에 딱 붙은 것을 겹침으로 보지 않도록 띄우는 물건 기준 방향이다.
        private bool PushOut(ref Vector3 position, Quaternion rotation, Bounds itemBox, int mask, Vector3 up, Vector3 lift, bool rugsOnly)
        {
            pushedBy = null;
            var probeBox = Probe();
            probeBox.center = itemBox.center + lift * overlapMargin;
            probeBox.size = itemBox.size - Vector3.one * (overlapMargin * 2f);

            for (var step = 0; step <= pushIterations; step++)
            {
                var count = Physics.OverlapBoxNonAlloc(position + rotation * probeBox.center, probeBox.size * 0.5f, overlaps, rotation, mask, Triggers(rugsOnly));
                var blocked = false;
                packs.Clear();
                for (var i = 0; i < count; i++)
                {
                    var other = overlaps[i];
                    if (Skip(other, rugsOnly)) continue;
                    if (step == pushIterations) return false;
                    // 택배 상자는 얇은 판(바닥, 옆면, 날개) 여러 장으로 된 충돌체라, 판 하나하나로 재면 바닥 판과 위아래로 살짝 겹친 것만 보고
                    // 옆으로 밀기를 포기한다. 판 대신 상자 전체 크기(LocalBox)로 한 번만 잰다.
                    var hit = other;
                    var pack = other.GetComponentInParent<Movable>();
                    var otherCenter = other.bounds.center;
                    var otherHalf = Vector3.Dot(Abs(up), other.bounds.extents);
                    if (pack != null && pack.IsPack && other.GetComponentInParent<Item>() == null)
                    {
                        if (packs.Contains(pack)) continue;
                        packs.Add(pack);
                        other = PackProbe(pack);
                        var packBox = pack.LocalBox;
                        otherCenter = pack.transform.position + pack.transform.rotation * packBox.center;
                        otherHalf = Along(pack.transform.rotation, packBox.extents, up);
                    }
                    if (!Physics.ComputePenetration(probeBox, position, rotation, other, other.transform.position, other.transform.rotation, out var direction, out var depth)) continue;
                    var side = direction - up * Vector3.Dot(direction, up);
                    // 같은 높이로 나란히 놓인 납작한 것(옆 상자)과 겹치면 위아래 겹침이 가장 얕아 위아래로 빠지는 방향이 나온다.
                    // 다른 것이 물건 높이 가운데를 가로지르면 옆에 선 것이니, 물건을 위아래로 길게 늘인 상자로 다시 재어 옆으로 빠지는 방향을 쓴다.
                    if (side.sqrMagnitude < 0.25f && Spans(otherCenter, otherHalf, position + rotation * probeBox.center, up))
                    {
                        var size = probeBox.size;
                        probeBox.size = size + Abs(lift) * tallProbe;
                        var found = Physics.ComputePenetration(probeBox, position, rotation, other, other.transform.position, other.transform.rotation, out direction, out depth);
                        probeBox.size = size;
                        if (!found) continue;
                        side = direction - up * Vector3.Dot(direction, up);
                    }
                    // 위아래로만 빠져나갈 수 있는 겹침(물건 위에 걸린 선반 등)은 옆으로 밀어 풀 수 없다.
                    if (side.sqrMagnitude < 0.25f) return false;
                    // 검사 상자를 여유만큼 줄였으므로, 그만큼 더 밀어야 실제 상자가 딱 붙는다.
                    position += side.normalized * (depth / side.magnitude + overlapMargin);
                    blocked = true;
                    if (BoxOf(hit, out _, out _, out _))
                    {
                        pushedBy = hit;
                        pushedDir = side.normalized;
                    }
                }
                if (!blocked) return true;
            }
            return true;
        }

        // center에서 up 방향으로 위아래 half만큼 뻗은 것이 point를 지나는 높이를 가로지르는지.
        private static bool Spans(Vector3 center, float half, Vector3 point, Vector3 up) =>
            Mathf.Abs(Vector3.Dot(point - center, up)) < half;

        private static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        private bool Overlaps(Vector3 position, Quaternion rotation, Bounds itemBox, int mask, Vector3 lift, bool rugsOnly)
        {
            var center = position + rotation * (itemBox.center + lift * overlapMargin);
            var half = itemBox.extents - Vector3.one * overlapMargin;
            var count = Physics.OverlapBoxNonAlloc(center, half, overlaps, rotation, mask, Triggers(rugsOnly));
            for (var i = 0; i < count; i++)
                if (!Skip(overlaps[i], rugsOnly)) return true;
            return false;
        }

        // cell 칸에 맞춘다. cell이 0이면(그리드 끔) 그대로 둔다.
        private static float Snap(float value, float cell) => cell > 0f ? Mathf.Round(value / cell) * cell : value;

        private static QueryTriggerInteraction Triggers(bool rugsOnly) => rugsOnly ? QueryTriggerInteraction.Collide : QueryTriggerInteraction.Ignore;

        // 겹침 검사에서 빼는 충돌체. 이 면 자신, 깔개끼리 검사할 때는 깔개가 아닌 것.
        private bool Skip(Collider other, bool rugsOnly)
        {
            if (other == box) return true;
            if (!rugsOnly) return false;
            var movable = other.GetComponentInParent<Movable>();
            return !other.isTrigger || movable == null || movable.Kind != MoveKind.Rug;
        }

        private bool IsOnTop(Vector3 point, Vector3 top)
        {
            var t = transform;
            var scale = t.lossyScale;
            var offset = point - top;
            return Mathf.Abs(Vector3.Dot(offset, t.right)) <= box.size.x * Mathf.Abs(scale.x) * 0.5f
                && Mathf.Abs(Vector3.Dot(offset, t.forward)) <= box.size.z * Mathf.Abs(scale.z) * 0.5f;
        }

        // 상자(pack) 전체 크기와 자리에 맞춘 겹침 계산용 상자.
        private BoxCollider PackProbe(Movable pack)
        {
            if (packProbe == null)
            {
                var go = new GameObject("상자 겹침 검사") { layer = LayerMask.NameToLayer("Ignore Raycast") };
                packProbe = go.AddComponent<BoxCollider>();
                packProbe.isTrigger = true;
            }
            var box = pack.LocalBox;
            packProbe.transform.SetPositionAndRotation(pack.transform.position, pack.transform.rotation);
            packProbe.center = box.center;
            packProbe.size = box.size;
            return packProbe;
        }

        // 겹침 깊이 계산(ComputePenetration)은 켜진 충돌체가 있어야 해서, 시선에 맞지 않는 층의 트리거 상자를 따로 둔다.
        private BoxCollider Probe()
        {
            if (probe != null) return probe;
            var go = new GameObject("놓기 겹침 검사") { layer = LayerMask.NameToLayer("Ignore Raycast") };
            probe = go.AddComponent<BoxCollider>();
            probe.isTrigger = true;
            return probe;
        }
    }
}
