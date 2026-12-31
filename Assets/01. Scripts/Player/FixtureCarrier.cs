// 기구를 들고 옮기는 동안의 상태를 맡는 컴포넌트. 올려진 것까지 함께 들고, 가구와 깔개는 바닥 그리드, 벽 장식은 벽 그리드, 작은 기구는 손에 들고 놓는다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Placement;
using Dosirak.Shop;
using UnityEngine;

namespace Dosirak.Player
{
    public class FixtureCarrier : MonoBehaviour
    {
        [SerializeField] private Transform holdPoint;
        [SerializeField] private PlacementPreview preview;
        [SerializeField] private PlacementGrid grid;
        [SerializeField] private float cellSize = 0.1f;
        // 손에 든 조리 기구의 왼쪽 위 모서리가 놓일 화면 위치(뷰포트 0~1, 아래 왼쪽이 0). 이 점의 오른쪽 아래만 가린다.
        // 기본값은 화면의 약 1/7(0.38 x 0.38)이다. 1/5을 넘지 않게 둔다.
        [SerializeField] private Vector2 heldScreenCorner = new Vector2(0.62f, 0.38f);
        // 손에 든 조리 기구 앞면까지의 거리(m).
        [SerializeField] private float heldNearDistance = 0.5f;
        // 켜져 있으면 가구, 깔개, 벽 장식을 그리드 칸에 맞춰 놓는다. G로 켜고 끈다.
        [SerializeField] private bool gridOn = true;
        // 기구 윗면 위에서 함께 옮길 것을 찾는 높이.
        [SerializeField] private float riderHeight = 1.5f;
        // 윗면에 닿아 있다고 보는 바닥 높이 차이.
        [SerializeField] private float riderTolerance = 0.03f;
        // 허공을 겨눴을 때 시선 끝 아래 바닥을 찾으려고 발밑 높이에서 이만큼 위에서 아래로 쏜다.
        [SerializeField] private float aimDropHeight = 0.5f;
        [Tooltip("택배 상자 위에 상자를 올릴 때, 아래 상자 윗면에 딱 붙은 것을 겹침으로 보지 않는 여유(m).")]
        [SerializeField] private float stackMargin = 0.002f;
        [Header("소리. 통째로 드는 것(택배 상자, 디스펜서)은 packSound, 나머지 가구는 liftSound와 setSound")]
        [SerializeField] private SoundData liftSound;
        [SerializeField] private SoundData setSound;
        [SerializeField] private SoundData packSound;

        private Movable carried;
        private Transform carriedParent;
        private Pose carriedPose;
        // 월드 기준 회전 각도(도). 돌릴 수 있는 것을 들었을 때만 쓴다.
        private float yaw;
        // 마우스로 돌리는 동안에는 시작할 때의 자리에서 제자리 회전만 한다. 칸 맞추기와 겹침 검사는 R을 뗀 뒤에 한다.
        private bool freeRotating;
        private bool hasAnchor;
        private Vector3 anchor;
        private Pose lastPose;
        private bool lastValid;
        private readonly List<Transform> riders = new List<Transform>();
        private readonly List<Transform> riderParents = new List<Transform>();
        // 함께 든 것마다 든 것 기준 자리와 방향, 자기 상자. 쌓은 것이 천장이나 선반에 닿는지 잴 때 쓴다.
        private readonly List<(Vector3 offset, Quaternion turn, Bounds box)> riderBoxes = new List<(Vector3, Quaternion, Bounds)>();
        private readonly List<Collider> candidates = new List<Collider>();
        private readonly List<Transform> candidateRoots = new List<Transform>();
        private readonly List<float> supports = new List<float>();
        private readonly List<Collider> colliders = new List<Collider>();
        private readonly List<bool> colliderStates = new List<bool>();
        private readonly List<Renderer> hidden = new List<Renderer>();
        // 옮기는 동안 끈 화면(PC와 주문 모니터의 월드 캔버스). 렌더러가 아니라서 따로 끈다.
        private readonly List<Canvas> hiddenScreens = new List<Canvas>();
        // 손에 든 동안 HeldItem 층으로 옮긴 오브젝트와 원래 층.
        private readonly List<Transform> layered = new List<Transform>();
        private readonly List<int> layers = new List<int>();
        private readonly Collider[] found = new Collider[256];
        private readonly RaycastHit[] hits = new RaycastHit[16];

        public bool IsCarrying => carried != null;
        public bool CanRotate => carried != null && carried.CanRotate;
        public bool UsesGrid => carried != null && carried.UsesGrid;
        public bool GridOn => gridOn;
        // 그리드를 쓸 수 있는지. 인테리어 모드에서 들었거나 모드 전용 기구일 때만 켠다. 꺼져 있으면 칸에 맞추지 않고 그리드도 보이지 않는다.
        public bool GridAllowed { get; set; }

        // 이 자리 근처를 겨누면 여기에 맞춰 놓는다. 튜토리얼이 정해진 기구를 든 동안만 정한다.
        public SnapSpot Spot { get; set; }

        public void ToggleGrid() => gridOn = !gridOn;
        public Movable Carried => carried;

        public void PickUp(Movable movable)
        {
            carried = movable;
            PlaySound(liftSound, movable.transform.position);
            lastValid = false;
            freeRotating = false;
            var t = movable.transform;
            // 지금 놓인 방향에서 돌리기 시작한다.
            yaw = t.eulerAngles.y;
            carriedParent = t.parent;
            carriedPose = new Pose(t.position, t.rotation);

            GatherRiders(movable);
            foreach (var rider in riders)
            {
                riderBoxes.Add((Quaternion.Inverse(t.rotation) * (rider.position - t.position), Quaternion.Inverse(t.rotation) * rider.rotation,
                    rider.TryGetComponent<Movable>(out var stackedBox) ? stackedBox.LocalBox : rider.GetComponent<Item>().LocalBox));
                riderParents.Add(rider.parent);
                rider.SetParent(t, true);
            }

            movable.GetComponentsInChildren(true, colliders);
            foreach (var c in colliders)
            {
                colliderStates.Add(c.enabled);
                c.enabled = false;
            }

            if (movable.UsesGrid)
            {
                movable.GetComponentsInChildren(true, hidden);
                foreach (var r in hidden) r.forceRenderingOff = true;
                foreach (var screen in movable.GetComponentsInChildren<Canvas>())
                {
                    if (!screen.enabled) continue;
                    screen.enabled = false;
                    hiddenScreens.Add(screen);
                }
            }
            else
            {
                PlaceInHand(t, movable.LocalBox);
            }
        }

        // 손에 든 기구를 화면 오른쪽 아래로 내려, 왼쪽 위 모서리만 보이게 한다. 크기와 상관없이 화면을 가리는 넓이가 같다.
        // 원근 때문에 뒤쪽 모서리가 화면 가운데에 더 가까우므로, 뒷면 왼쪽 위 모서리를 기준 점에 맞춘다.
        private void PlaceInHand(Transform t, Bounds box)
        {
            var cam = holdPoint.GetComponentInParent<Camera>();
            var camTransform = cam.transform;
            var corner = cam.ViewportToWorldPoint(new Vector3(heldScreenCorner.x, heldScreenCorner.y, heldNearDistance + box.size.z));
            var rotation = camTransform.rotation;
            t.SetPositionAndRotation(corner - rotation * new Vector3(box.min.x, box.max.y, box.max.z), rotation);
            t.SetParent(holdPoint, true);

            // 손에 든 기구는 HeldItem 층으로 옮긴다. 주 카메라는 이 층을 그리지 않고, 위에 겹친 손 카메라가 따로 그려서 벽을 뚫고 보이지 않는다.
            var held = LayerMask.NameToLayer(HeldLayer);
            t.GetComponentsInChildren(true, layered);
            foreach (var child in layered)
            {
                layers.Add(child.gameObject.layer);
                if (!HeldClipsWalls) child.gameObject.layer = held;
            }
        }

        public const string HeldLayer = "HeldItem";

        // 켜져 있으면 손에 든 것을 HeldItem 층으로 옮기지 않아 벽에 잘리고 벽을 뚫고 보인다(옛 방식). LegacyHeldClipMode가 켠다.
        public static bool HeldClipsWalls;

        // 켜져 있으면 택배 상자나 쌀 포대 윗면을 겨눠도 위에 맞춰 올리지 않는다. 겹치면 빨간 실루엣으로 놓지 못한다(옛 방식). LegacyNoStackMode가 켠다.
        public static bool StackSnapOff;

        // 드는 동안 매 프레임 부른다. 놓을 수 있으면 미리보기를 보여 주고, place면 놓는다. 안내 문구용으로 놓을 수 있는지 돌려준다.
        public bool Tick(Ray ray, float reach, bool place)
        {
            // 마우스로 돌리는 중. 시작한 자리에서 루트 원점을 축으로 매끄럽게 돌려 보여 주기만 하고 놓지는 않는다.
            if (freeRotating)
            {
                if (hasAnchor)
                {
                    var rotation = Quaternion.Euler(0f, yaw, 0f);
                    preview.Show(carried.transform, new Pose(anchor, rotation));
                }
                return false;
            }

            var canPlace = false;
            var pose = default(Pose);
            var cell = gridOn && GridAllowed ? cellSize : 0f;
            if (Spot != null && Spot.TrySnap(ray, reach, carried.LocalBox, out var spotPose, out var spotFree))
            {
                pose = spotPose;
                canPlace = spotFree;
            }
            else if (carried.Kind == MoveKind.Wall)
            {
                if (TryFindSurface(ray, reach, SurfaceKind.Wall, out var wall, out var hit, out _) && wall.TryGetWallFace(hit.normal, out var face))
                {
                    ShowGrid(face, hit.point);
                    canPlace = wall.TryGetWallPose(face, hit.point, carried.LocalBox, cell, out pose);
                }
                else grid.Hide();
            }
            else if (carried.UsesGrid)
            {
                if (TryFindSurface(ray, reach, SurfaceKind.Floor, out var floor, out var hit, out var blocked))
                {
                    ShowGrid(floor.TopFace, hit.point);
                    canPlace = floor.TryGetGridPose(ray, reach, carried.LocalBox, yaw, cell, carried.Kind == MoveKind.Rug, out pose);
                }
                else
                {
                    // 허공을 겨눠도 시선 끝(벽 등에 막히면 그 앞) 바로 아래가 바닥이면 그 자리에 놓는다.
                    var down = new Ray(AimPoint(ray, Mathf.Min(reach, blocked)) + Vector3.up * aimDropHeight, Vector3.down);
                    if (TryFindSurface(down, aimDropHeight * 2f, SurfaceKind.Floor, out floor, out hit, out _))
                    {
                        ShowGrid(floor.TopFace, hit.point);
                        canPlace = floor.TryGetGridPose(down, aimDropHeight * 2f, carried.LocalBox, yaw, cell, carried.Kind == MoveKind.Rug, out pose);
                    }
                    else grid.Hide();
                }
            }
            else if (Physics.Raycast(ray, out var hit, reach))
            {
                // 다른 물건이나 기구, 가게 벽을 가리키면 그 뒤(벽이면 그 앞 바닥)의 면에서 옆으로 밀어 붙인다. 너무 멀리 밀어야 하면 빨간 미리보기로 겹쳐 보인다.
                var push = hit.collider.TryGetComponent<PlaceSurface>(out var surface) && surface.Kind != SurfaceKind.Wall;
                var blockedAt = push ? (Vector3?)null : hit.point;
                // 택배 상자를 들고 놓인 상자의 윗면을 보면 아래 상자 가운데에 긴 쪽끼리 맞춰 올린다. 아래 상자보다 넓으면 빨간 미리보기로만 보인다.
                if (!StackSnapOff && StackBelow(hit) is Movable below)
                {
                    canPlace = PlaceSurface.TryGetStackPose(below.transform, below.LocalBox, carried.LocalBox, stackMargin, out pose, StackTurn(below)) && FitsOn(below) && BothClosed(below);
                    surface = null;
                }
                else
                {
                    if (!push) surface = PlaceSurface.FindBehind(ray, reach, hits);
                    if (surface != null) canPlace = PoseOn(surface, ray, reach, blockedAt, hit.normal, out pose);
                    // 뒤의 면에 자리를 못 구하면(냉장고 맨 위 칸의 뒷벽이나 천장, 냉장고 바깥 옆면이나 문) 그 점 바로 아래 면에 벽에 붙여 놓는다.
                    if (!push && !PlaceSurface.HasPose(pose) && PlaceSurface.FindBelow(hit, reach, hits, carried.LocalBox, out var start) is PlaceSurface under)
                        canPlace = PoseOn(under, new Ray(start, Vector3.down), reach, null, hit.normal, out pose);
                }
            }

            // 쌓아 든 택배 상자는 맨 위까지 들어갈 자리가 있어야 한다. 천장에 닿으면 빨간 미리보기로 보인다.
            if (canPlace && carried.TryGetComponent<CardboardBox>(out _) && RidersBlocked(pose)) canPlace = false;
            lastPose = pose;
            lastValid = canPlace;
            if (!canPlace)
            {
                // 자리는 계산됐지만 겹쳐서 놓지 못하면 그 자리에 빨간 미리보기로 알려 준다.
                // 가구, 깔개, 벽 장식은 손에 보이지 않으므로, 놓을 면을 못 찾아도(허공 등) 시선 끝에 빨갛게 보여 들고 있다는 것을 알린다.
                if (PlaceSurface.HasPose(pose)) preview.Show(carried.transform, pose, true);
                else if (carried.UsesGrid) preview.Show(carried.transform, AimPose(ray, Mathf.Min(reach, BlockDistance(ray, reach))), true);
                else preview.Hide();
                return false;
            }
            if (place)
            {
                PlaySound(setSound, pose.position);
                Drop(pose);
                return true;
            }
            preview.Show(carried.transform, pose);
            return true;
        }

        // 든 택배 상자로 놓인 택배 상자의 윗면을 보고 있으면 그 아래 상자.
        // 면 위 자리. 돌릴 수 있는 것은 R로 돌린 방향 그대로 놓는다.
        private bool PoseOn(PlaceSurface surface, Ray ray, float reach, Vector3? blockedAt, Vector3 blockedNormal, out Pose pose) =>
            carried.CanRotate
                ? surface.TryGetPose(ray, reach, carried.LocalBox, Quaternion.Euler(0f, yaw, 0f), out pose, blockedAt, blockedNormal)
                : surface.TryGetPose(ray, reach, carried.LocalBox, out pose, 0f, blockedAt, blockedNormal);

        private Movable StackBelow(RaycastHit hit)
        {
            if (!carried.TryGetComponent<CardboardBox>(out _)) return null;
            var below = hit.collider.GetComponentInParent<Movable>();
            if (below == null || below == carried || !below.TryGetComponent<CardboardBox>(out _)) return null;
            return Vector3.Dot(hit.normal, below.transform.up) > 0.7f ? below : null;
        }

        // 든 상자의 바닥 넓이가 아래 상자보다 크지 않은지. 날개를 연 만큼 커지지 않게 충돌 상자가 아니라 상자 몸통 크기로 잰다.
        private bool FitsOn(Movable below)
        {
            // PoC 씬의 옛 상자에는 BoxModel이 없다.
            if (!carried.TryGetComponent<BoxModel>(out var top) || !below.TryGetComponent<BoxModel>(out var bottom)) return true;
            return top.Size.x * top.Size.z <= bottom.Size.x * bottom.Size.z + 0.0001f;
        }

        // pose에 놓았을 때 위에 쌓인 것이 천장, 선반 등 다른 것과 겹치는지.
        private bool RidersBlocked(Pose pose)
        {
            foreach (var (offset, turn, box) in riderBoxes)
            {
                var rotation = pose.rotation * turn;
                var center = pose.position + pose.rotation * offset + rotation * box.center;
                if (Physics.CheckBox(center, box.extents - Vector3.one * stackMargin, rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }

        // 긴 쪽(테이프가 붙은 방향)끼리 나란하게 아래 상자에서 돌려 놓을 각도. 두 방향 중 들고 있는 방향에 가까운 쪽이다.
        private float StackTurn(Movable below)
        {
            if (!carried.TryGetComponent<BoxModel>(out var top) || !below.TryGetComponent<BoxModel>(out var bottom)) return 0f;
            var turn = top.Size.x > top.Size.z != bottom.Size.x > bottom.Size.z ? 90f : 0f;
            return Mathf.Abs(Mathf.DeltaAngle(below.transform.eulerAngles.y + turn, yaw)) > 90f ? turn + 180f : turn;
        }

        // 택배 상자는 위아래가 모두 닫혀 있어야 쌓는다.
        private bool BothClosed(Movable below) => !carried.GetComponent<CardboardBox>().IsOpen && !below.GetComponent<CardboardBox>().IsOpen;

        // 놓을 면이 없을 때 빨간 미리보기를 보일 자리. 시선이 발밑 높이 평면에 닿으면(reach 안) 그곳, 아니면 시선 끝 아래 발밑 높이에 둔다.
        // 벽 장식은 시선 끝에 띄워 플레이어 쪽을 보게 한다.
        private Pose AimPose(Ray ray, float reach)
        {
            var box = carried.LocalBox;
            var flat = Vector3.ProjectOnPlane(ray.direction, Vector3.up);
            if (flat.sqrMagnitude < 0.0001f) flat = transform.forward;
            if (carried.Kind == MoveKind.Wall)
            {
                var facing = Quaternion.LookRotation(-flat.normalized, Vector3.up);
                return new Pose(ray.GetPoint(reach) - facing * box.center, facing);
            }
            var rotation = Quaternion.Euler(0f, yaw, 0f);
            return new Pose(AimPoint(ray, reach) - rotation * new Vector3(box.center.x, box.min.y, box.center.z), rotation);
        }

        // 시선이 reach 안에서 발밑 높이 평면에 닿으면 그 점, 아니면 시선 끝 바로 아래 발밑 높이의 점.
        private Vector3 AimPoint(Ray ray, float reach)
        {
            var feet = transform.position.y;
            var point = ray.GetPoint(reach);
            if (ray.direction.y < 0f)
            {
                var distance = (ray.origin.y - feet) / -ray.direction.y;
                if (distance < reach) point = ray.GetPoint(distance);
            }
            point.y = feet;
            return point;
        }

        // 가구를 놓을 바닥이나 벽 장식을 붙일 벽을 찾는다. 시선은 다른 기구와 물건을 통과하고, 그 밖의 것에서 멈춘다.
        // 옆 기구나 벽 장식을 가리켜도 그 뒤의 바닥이나 벽에 대고 밀어 붙일 수 있게 하기 위해서다.
        // blockDistance는 기구와 물건이 아닌 것에 처음 막힌 거리다. 없으면 float.MaxValue.
        private bool TryFindSurface(Ray ray, float reach, SurfaceKind kind, out PlaceSurface found, out RaycastHit foundHit, out float blockDistance)
        {
            found = null;
            foundHit = default;
            var count = Physics.RaycastNonAlloc(ray, hits, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            var floorDistance = float.MaxValue;
            blockDistance = float.MaxValue;
            for (var i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (hit.collider.TryGetComponent<PlaceSurface>(out var surface) && surface.Kind == kind)
                {
                    if (hit.distance >= floorDistance) continue;
                    floorDistance = hit.distance;
                    found = surface;
                    foundHit = hit;
                }
                else if (CarryRoot(hit.collider.transform) == null) blockDistance = Mathf.Min(blockDistance, hit.distance);
            }
            return found != null && floorDistance < blockDistance;
        }

        private float BlockDistance(Ray ray, float reach)
        {
            TryFindSurface(ray, reach, SurfaceKind.Floor, out _, out _, out var blocked);
            return blocked;
        }

        private void ShowGrid(SurfaceFace face, Vector3 point)
        {
            if (gridOn && GridAllowed) grid.Show(face, point, cellSize);
            else grid.Hide();
        }

        // 마우스로 돌리기 시작한다(R 길게). 지금 미리보기 자리의 루트 원점(모델 바닥 중앙)을 축으로 삼는다. 놓을 자리가 없었으면 각도만 바뀐다.
        public void BeginFreeRotate()
        {
            if (!CanRotate) return;
            freeRotating = true;
            hasAnchor = lastValid;
            anchor = lastPose.position;
        }

        // R을 떼면 다음 Tick부터 다시 시선을 따라 칸에 맞춘 자리를 찾는다.
        public void EndFreeRotate() => freeRotating = false;

        // 각도 제한 없이 돌린다(R 길게 누른 채 마우스).
        public void Rotate(float degrees)
        {
            if (CanRotate) yaw = Mathf.Repeat(yaw + degrees, 360f);
        }

        // 다음 step도 배수까지 돌린다(R 짧게). 12.78도에서는 45도, 45도에서는 90도가 된다.
        public void StepRotate(float step)
        {
            if (CanRotate) yaw = Mathf.Repeat((Mathf.Floor(yaw / step + 0.001f) + 1f) * step, 360f);
        }

        // 원래 자리로 되돌린다.
        public void Cancel()
        {
            PlaySound(setSound, carriedPose.position);
            Drop(carriedPose);
        }

        private void PlaySound(SoundData furniture, Vector3 position)
        {
            var sound = carried.IsPack ? packSound : furniture;
            if (sound != null) sound.Play(position);
        }

        // 든 것과 위에 얹혀 함께 든 것이 모두 빈 택배 상자일 때만 쓰레기통에 버린다. 쌓은 채로 한꺼번에 버려진다.
        public bool HoldsEmptyBoxes => carried != null && IsEmptyBox(carried.transform) && riders.TrueForAll(IsEmptyBox);
        // 한꺼번에 든 상자 수.
        public int CarriedCount => riders.Count + 1;

        private static bool IsEmptyBox(Transform t) => t.TryGetComponent<CardboardBox>(out var box) && box.IsEmpty;

        // 든 것을 내려놓지 않고 없앤다 (빈 택배 상자를 쓰레기통에).
        public void Discard()
        {
            var gone = new List<GameObject> { carried.gameObject };
            if (HoldsEmptyBoxes)
                foreach (var rider in riders) gone.Add(rider.gameObject);
            Drop(carriedPose);
            foreach (var go in gone) Destroy(go);
        }

        private void Drop(Pose pose)
        {
            var t = carried.transform;
            t.SetParent(carriedParent, true);
            t.SetPositionAndRotation(pose.position, pose.rotation);

            foreach (var r in hidden) r.forceRenderingOff = false;
            foreach (var screen in hiddenScreens) screen.enabled = true;
            hiddenScreens.Clear();
            for (var i = 0; i < layered.Count; i++) layered[i].gameObject.layer = layers[i];
            for (var i = 0; i < colliders.Count; i++) colliders[i].enabled = colliderStates[i];
            for (var i = 0; i < riders.Count; i++) riders[i].SetParent(riderParents[i], true);

            hidden.Clear();
            layered.Clear();
            layers.Clear();
            colliders.Clear();
            colliderStates.Clear();
            riders.Clear();
            riderParents.Clear();
            riderBoxes.Clear();
            carried = null;
            freeRotating = false;
            lastValid = false;
            preview.Hide();
            grid.Hide();
        }

        // 기구 윗면이나 기구에 딸린 선반(작업대 아래 칸)에 닿아 있고 중심이 그 넓이 안에 있는 물건과 작은 기구를 찾는다.
        // 그 위에 쌓인 것도 이미 찾은 것의 윗면에 닿아 있으면 함께 찾는다. 떨어져 있는 것은 잡히지 않는다.
        private void GatherRiders(Movable movable)
        {
            var t = movable.transform;
            var box = movable.LocalBox;
            // LocalBox는 루트 위치와 방향 기준(크기 배율 적용)이므로 회전과 이동만으로 바꾼다.
            var toLocal = Quaternion.Inverse(t.rotation);
            var topY = (t.position + t.rotation * new Vector3(0f, box.max.y, 0f)).y;
            supports.Add(topY);
            var lowest = topY;
            foreach (var surface in t.GetComponentsInChildren<PlaceSurface>())
            {
                if (surface.Kind != SurfaceKind.Top || surface.GetComponentInParent<Item>() != null) continue;
                supports.Add(surface.TopCorner.y);
                lowest = Mathf.Min(lowest, surface.TopCorner.y);
            }
            var height = topY - lowest + riderHeight;
            var localCenter = new Vector3(box.center.x, box.max.y + riderHeight - height * 0.5f, box.center.z);
            var half = new Vector3(box.extents.x, height * 0.5f, box.extents.z);
            var count = Physics.OverlapBoxNonAlloc(t.position + t.rotation * localCenter, half, found, t.rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var c = found[i];
                var root = CarryRoot(c.transform);
                if (root == null || root == t || root.IsChildOf(t) || riders.Contains(root)) continue;
                // 깔개는 위에 놓인 가구와 기구를 함께 옮기지 않는다.
                if (movable.Kind == MoveKind.Rug && root.GetComponent<Movable>() != null) continue;
                var bounds = c.bounds;
                if (bounds.min.y < lowest - riderTolerance) continue;
                // 냉장고 안에 놓인 것을 들면 위 선반이 기둥에 걸린다. 그 기구 자체가 받침보다 아래에서 시작하면 얹힌 것이 아니다.
                if (root.TryGetComponent<Movable>(out var other) && root.position.y + other.LocalBox.min.y < lowest - riderTolerance) continue;
                var local = toLocal * (bounds.center - t.position);
                if (Mathf.Abs(local.x - box.center.x) > box.extents.x || Mathf.Abs(local.z - box.center.z) > box.extents.z) continue;
                candidates.Add(c);
                candidateRoots.Add(root);
            }
            for (var added = true; added;)
            {
                added = false;
                for (var i = 0; i < candidates.Count; i++)
                {
                    var root = candidateRoots[i];
                    if (riders.Contains(root) || !Touches(candidates[i].bounds.min.y)) continue;
                    riders.Add(root);
                    // 찾은 것의 모든 충돌체 윗면이 다음 받침이 된다.
                    for (var j = 0; j < candidates.Count; j++)
                        if (candidateRoots[j] == root) supports.Add(candidates[j].bounds.max.y);
                    added = true;
                }
            }
            candidates.Clear();
            candidateRoots.Clear();
            supports.Clear();
        }

        private bool Touches(float bottom)
        {
            foreach (var s in supports)
                if (Mathf.Abs(bottom - s) <= riderTolerance) return true;
            return false;
        }

        // 충돌체에서 위로 올라가며 가장 바깥의 물건이나 기구 루트를 찾는다. 둘 다 없으면 함께 옮길 대상이 아니다.
        private static Transform CarryRoot(Transform t)
        {
            Transform result = null;
            for (; t != null; t = t.parent)
                if (t.GetComponent<Item>() != null || t.GetComponent<Movable>() != null) result = t;
            return result;
        }
    }
}
