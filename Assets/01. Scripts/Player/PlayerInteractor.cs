// 시선 레이캐스트로 대상을 찾고 기본 손 동작(왼쪽 클릭), 밥솥 뚜껑과 쌀 붓기(왼쪽 클릭), 기름 붓기(왼쪽 클릭 길게), 용기 통째로 동작(오른쪽 클릭), 기구 사용(E), 기구 들기(F 길게), 인테리어 모드(B)와 작업대 홈 파기(모드에서 E)를 처리하는 컴포넌트
using System;
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Dishes;
using Dosirak.Interaction;
using Dosirak.Orders;
using Dosirak.Placement;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dosirak.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private Camera cam;
        [SerializeField] private Transform holdPoint;
        [SerializeField] private PlayerController controller;
        [SerializeField] private float reach = 2.5f;
        [SerializeField] private PlacementPreview preview;
        [SerializeField] private FixtureCarrier carrier;
        [SerializeField] private FinishPainter painter;
        [SerializeField] private int maxPieces = 3;
        [Tooltip("쌀 포대 위에 포대를 올릴 때, 아래 포대 윗면에 딱 붙은 것을 겹침으로 보지 않는 여유(m).")]
        [SerializeField] private float stackMargin = 0.002f;
        [Tooltip("뚜껑이나 재료가 든 용기(트레이, 봉지, 바구니)를 들고 그것을 얹을 보울이나 도시락에서 이만큼(m) 안을 가리키면 내려놓기 실루엣을 띄우지 않는다. 덮거나 얹으려다 옆에 내려놓지 않게 한다.")]
        [SerializeField] private float lidClearance = 0.08f;
        [Tooltip("겹쳐 든 납작한 낱개 사이 틈(m).")]
        [SerializeField] private float pieceGap = 0.004f;
        [Tooltip("든 자세에서 가장 얇은 쪽이 나머지 두 쪽보다 이 비율 이하로 얇으면(납작한 소스) 모아 쥐지 않고 그 쪽으로 겹쳐 든다.")]
        [SerializeField] private float flatRatio = 0.5f;
        [Tooltip("겹쳐 든 낱개마다 옆(x, 음수가 왼쪽)과 위(y)로 비껴 놓는 거리(m). 뒤의 것이 조금씩 보인다.")]
        [SerializeField] private Vector2 pieceFanShift = new Vector2(-0.012f, 0.012f);
        [Tooltip("두툼한 낱개 2개를 나란히 쥐고 그 위에 3번째를 얹을 때, 낱개마다 흩트리는 방향(도).")]
        [SerializeField] private Vector3[] pieceHeapTurns = { new Vector3(4f, 12f, -6f), new Vector3(-6f, -20f, 5f), new Vector3(8f, 35f, 10f) };
        [Tooltip("모아 쥔 낱개끼리 파고드는 비율. 0이면 상자끼리 딱 맞닿는다.")]
        [Range(0f, 0.5f)] [SerializeField] private float pieceHeapSink = 0.15f;
        // R을 짧게 눌렀을 때 돌리는 단위 각도.
        [SerializeField] private float rotateStep = 45f;
        // R을 이만큼(초) 넘게 누르고 있으면 마우스로 돌린다. 그 전에 떼면 rotateStep만큼 돌린다. 연타가 끊기지 않을 만큼 짧게 둔다.
        [SerializeField] private float freeRotateHoldTime = 0.2f;
        // 마우스로 돌릴 때 마우스 이동 1픽셀당 돌리는 각도.
        [SerializeField] private float freeRotateSensitivity = 0.3f;
        [Tooltip("봉투를 들고 가리키면 봉투 놓을 자리 가운데로 맞춰 놓는 카운터 줄.")]
        [SerializeField] private CounterLane[] dropLanes;
        [Tooltip("가게 레벨. 아직 안 열린 트레이의 홈은 파지 못한다. 비우면 모두 판다.")]
        [SerializeField] private ShopReputation reputation;
        [Tooltip("생쌀을 붓거나 뜨는 소리와, 지은 밥을 푸고 담는 소리.")]
        [SerializeField] private SoundData ricePourSound;
        [SerializeField] private SoundData riceScoopSound;

        private InputAction hand;
        private InputAction whole;
        private InputAction use;
        private InputAction carry;
        // E 길게. 사장 차량 퇴근.
        private InputAction holdUse;
        private InputAction holdHand;
        // 봉고를 보고 빈손으로 왼쪽 클릭을 누르기 시작했는지. 도시락을 싣던 클릭을 그대로 누르고 있어 출발하는 일을 막는다.
        private bool vanPressed;
        private InputAction rotate;
        private InputAction lookInput;
        private bool rotating;
        private InputAction gridToggle;
        private InputAction interiorToggle;
        private InputAction closeMenu;
        private bool freeRotating;
        private float rotateHeldTime;
        // 통째로 든 물건을 R로 더 돌린 각도(도). 집기 전 방향(Item.PickedYaw)에 더한다. 다른 물건을 들면 0으로 돌아간다.
        private float itemYaw;
        private Item yawItem;
        // 이번 프레임에 든 물건을 놓을 면을 보고 있는지(회전 안내용), 놓을 수 없는 자리라 빨간 미리보기를 띄울지.
        private bool aimingSurface;
        private bool blockedPlace;
        private readonly RaycastHit[] behindHits = new RaycastHit[16];
        private readonly Collider[] nearLid = new Collider[16];
        private readonly List<Item> heldPieces = new List<Item>();
        private IPieceSource pieceOrigin;
        // 마지막으로 소리를 낸 프레임.
        private int soundFrame = -1;
        private readonly List<ActionHint> hints = new List<ActionHint>();
        // 손에 든 소화기를 지금 왼쪽 클릭으로 뿜을 수 있는지. 문이나 전원처럼 클릭해 쓰는 것을 보는 동안은 꺼진다.
        private bool canSpray;
        // 이번 프레임에 내려놓기 동작이 잡힌 물건. 미리보기를 보여 줄 대상이다.
        private Item placing;
        // 켜져 있으면 미리보기를 놓을 면 대신 칸 자리(slotPose)에 띄운다 (밧드를 워머 칸에 넣을 때).
        private bool slotPreview;
        private Pose slotPose;
        // 식용유 통을 붓고 있는 튀김기와 누르고 있던 시간.
        private FryerOil pouringInto;
        private float pourTimer;
        // 인테리어 모드에서 작업대를 보고 E를 누르면 켜진다. 상판에 트레이 홈을 파거나 메운다. 홈 방향은 itemYaw를 쓴다.
        private bool wellMode;
        // 홈 파기에서 팔 홈 종류(0 공용 트레이, 1 반찬 트레이). E를 누를 때마다 다음 종류로 바뀌고 마지막 다음에 나온다.
        private int wellKind;
        // 마지막으로 본 작업대에서 팔 수 있는 홈 종류 수.
        private int wellKinds;

        // 손에 든 물건 하나 (봉지, 바구니, 트레이, 보울, 봉투, 주걱).
        public Item HeldWhole { get; private set; }
        // 손에 든 낱개. 최대 maxPieces개.
        public IReadOnlyList<Item> HeldPieces => heldPieces;

        // 다음 날 폐기로 없어질 물건을 손에서 놓는다 (든 것이 사라져도 빈손이 된다).
        public void Forget(ICollection<GameObject> gone)
        {
            if (HeldWhole != null && IsGone(HeldWhole.transform, gone)) HeldWhole = null;
            heldPieces.RemoveAll(p => p == null || IsGone(p.transform, gone));
        }

        private static bool IsGone(Transform t, ICollection<GameObject> gone)
        {
            for (; t != null; t = t.parent)
                if (gone.Contains(t.gameObject)) return true;
            return false;
        }
        public GameObject Target { get; private set; }
        // 인테리어 모드. 손이 빈 채로 B를 누르면 들어간다. 요리 조작 대신 왼쪽 클릭으로 기구를 들고 놓는다.
        public bool InteriorMode { get; private set; }
        // 켜져 있으면 인테리어 모드에 들어가지 못한다. 알바하러 가 있는 동안 쓴다.
        public bool InteriorLocked { get; set; }
        // 손에 아무것도 들지 않았는지. 이때만 건설 모드에 들어간다.
        public bool HandsEmpty => HeldWhole == null && heldPieces.Count == 0 && !carrier.IsCarrying;
        // 건설 모드에서 홈 파기 중인지.
        public bool CuttingWell => InteriorMode && wellMode;
        // 인테리어 모드에서 조준한, 옮길 수 있는 기구. 외곽선을 그린다.
        public Movable Highlighted { get; private set; }
        public bool GridOn => carrier.GridOn;
        // 지금 할 수 있는 조작 안내. 설명 패널 맨 위에 보인다.
        public IReadOnlyList<ActionHint> Hints => hints;
        // 손에 든 것의 내려놓기 실루엣이 떠 있는지. 설명 패널이 이때도 손에 든 것을 보인다.
        public bool ShowingPlacement { get; private set; }
        // PoC 씬 IMGUI용 글줄. Hints와 같은 내용이다.
        public string Prompt
        {
            get
            {
                var parts = new List<string>();
                foreach (var h in hints)
                {
                    var key = Key(h.Action) + (h.Alt != null ? "/" + Key(h.Alt) : "") + (h.Hold ? " 길게" : "");
                    parts.Add($"[{key}] {h.Label}");
                }
                return string.Join("    ", parts);
            }
        }

        private static string Key(InputAction action) => action.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
        // 길게 누르기 진행률(0~1). F로 옮길 기구를 보며 누르거나 왼쪽 클릭으로 기름을 붓는 동안만 0보다 크다.
        public float CarryProgress { get; private set; }

        private struct Look
        {
            public IItemReceiver Receiver;
            public IPieceSource Source;
            public IInteractable Interactable;
            public PieceContainer Container;
            // 빈 트레이를 겹쳐 넣을 트레이 더미.
            public TrayNest Nest;
            public Item Item;
            // 물건이 아닌 옮길 수 있는 기구.
            public Movable Movable;
            // 든 사각 도시락으로 놓인 사각 도시락의 윗면을 보고 있는지.
            public bool OnTop;
            public bool CanPlace;
            public Pose PlacePose;
        }

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            hand = map.FindAction("Hand", true);
            whole = map.FindAction("Whole", true);
            use = map.FindAction("Use", true);
            carry = map.FindAction("Carry", true);
            holdUse = map.FindAction("HoldUse", true);
            holdHand = map.FindAction("HoldHand", true);
            rotate = map.FindAction("Rotate", true);
            lookInput = map.FindAction("Look", true);
            gridToggle = map.FindAction("GridToggle", true);
            interiorToggle = map.FindAction("InteriorMode", true);
            closeMenu = map.FindAction("CloseMenu", true);
        }

        // 손에 든 물건(통째로 든 것, 낱개)과 그 자식을 HeldItem 층으로 옮긴 오브젝트와 원래 층.
        private readonly Dictionary<GameObject, int> heldLayers = new Dictionary<GameObject, int>();
        private readonly HashSet<GameObject> heldNow = new HashSet<GameObject>();
        private readonly List<Transform> heldScan = new List<Transform>();
        private readonly List<GameObject> heldGone = new List<GameObject>();

        // 손에 든 물건은 택배 상자처럼 HeldItem 층으로 옮겨 손 카메라가 그린다. 벽에 다가가도 벽에 잘리지 않는다.
        // 손을 떠나면(내려놓기, 넣기, 붓는 자리로 옮기기) 원래 층으로 돌린다. 기구와 택배 상자는 FixtureCarrier가 따로 맡는다.
        private void LateUpdate()
        {
            var heldLayer = LayerMask.NameToLayer(FixtureCarrier.HeldLayer);
            heldNow.Clear();
            foreach (Transform child in holdPoint)
            {
                if (carrier.IsCarrying && child == carrier.Carried.transform) continue;
                child.GetComponentsInChildren(true, heldScan);
                foreach (var t in heldScan) heldNow.Add(t.gameObject);
            }
            heldGone.Clear();
            foreach (var pair in heldLayers)
                if (pair.Key == null || !heldNow.Contains(pair.Key)) heldGone.Add(pair.Key);
            foreach (var go in heldGone)
            {
                if (go != null) go.layer = heldLayers[go];
                heldLayers.Remove(go);
            }
            // 옛 방식(LegacyHeldClipMode가 있는 씬)에서는 층을 옮기지 않아 든 것이 벽에 잘린다.
            if (FixtureCarrier.HeldClipsWalls) return;
            foreach (var go in heldNow)
            {
                if (heldLayers.ContainsKey(go)) continue;
                heldLayers[go] = go.layer;
                go.layer = heldLayer;
            }
        }

        private void Update()
        {
            // 든 봉지를 다 비워 쓰레기로 바뀌었으면 그 쓰레기를 든다.
            if (!ReferenceEquals(HeldWhole, null) && HeldWhole.ReplacedBy != null) HoldWhole(HeldWhole.ReplacedBy);
            CarryProgress = 0f;
            Highlighted = null;
            ShowingPlacement = false;
            if (carrier.IsCarrying)
            {
                RefreshCarrying();
                return;
            }
            if (controller.IsActive) ToggleInterior();
            if (InteriorMode)
            {
                RefreshInterior();
                return;
            }
            // 통째로 든 물건은 R로 돌린다. 새로 들면 집기 전 방향에서 시작한다.
            if (HeldWhole != yawItem)
            {
                yawItem = HeldWhole;
                itemYaw = 0f;
            }
            if (HeldWhole != null && controller.IsActive) UpdateRotate();
            else
            {
                rotating = false;
                controller.LookLocked = false;
            }
            placing = null;
            // 붓는 중에 손을 떼거나 커서를 풀면 붓기를 그만둔다.
            if (pouringInto != null && (!hand.IsPressed() || !controller.IsActive)) CancelPour();
            var acted = Refresh(out var placePose);
            if (canSpray && hand.IsPressed()) HeldWhole.GetComponent<Extinguisher>().Spray(new Ray(cam.transform.position, cam.transform.forward));
            if (HeldWhole != null && aimingSurface) AddRotateHints(true);
            ShowingPlacement = !acted && (placing != null || blockedPlace);
            if (placing != null && !acted) preview.Show(placing.transform, placePose);
            else if (blockedPlace && !acted) preview.Show(HeldWhole.transform, placePose, true);
            else preview.Hide();
        }

        // 대상을 찾고 안내 문구를 만든 뒤 입력이 있으면 실행한다. 실행했으면 true.
        private bool Refresh(out Pose placePose)
        {
            placePose = default;
            slotPreview = false;
            aimingSurface = false;
            blockedPlace = false;
            Target = null;
            hints.Clear();
            canSpray = controller.IsActive && HeldWhole != null && HeldWhole.TryGetComponent<Extinguisher>(out _);
            if (!controller.IsActive) return false;
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            if (!Physics.Raycast(ray, out var hit, reach))
            {
                if (pouringInto != null) CancelPour();
                return false;
            }
            Target = hit.collider.gameObject;
            var look = new Look
            {
                Receiver = hit.collider.GetComponentInParent<IItemReceiver>(),
                Source = hit.collider.GetComponentInParent<IPieceSource>(),
                Interactable = hit.collider.GetComponentInParent<IInteractable>(),
                Container = hit.collider.GetComponentInParent<PieceContainer>(),
                Nest = hit.collider.GetComponentInParent<TrayNest>(),
                // 물을 받는 중인 내솥과 치킨을 써는 중인 슬라이서의 트레이는 조준해 설명은 보지만 집지는 못한다.
                Item = hit.collider.GetComponent<Item>() is Item aimed && !(aimed.TryGetComponent<RicePot>(out var filling) && filling.Filling) && !ChickenSlicer.Locks(aimed) ? aimed : null,
                Movable = hit.collider.GetComponentInParent<Item>() == null ? hit.collider.GetComponentInParent<Movable>() : null,
            };
            // 겹친 트레이 더미는 어디를 봐도 맨 위 트레이에 담고, 거기서 꺼낸다.
            if (look.Nest != null && look.Nest.InStack && look.Nest.TopNest.TryGetComponent<PieceContainer>(out var topTray))
            {
                look.Container = topTray;
                look.Receiver = topTray;
                look.Source = topTray;
            }
            // 소화기를 든 동안은 뿌리기와 내려놓기만 된다. 불을 끄다가 문이나 튀김기를 건드려 분사가 끊기지 않게 한다.
            if (canSpray)
            {
                look.Receiver = null;
                look.Source = null;
                look.Interactable = null;
                look.Container = null;
                look.Nest = null;
                look.Item = null;
                look.Movable = null;
            }
            // 놓을 물건은 든 물건 하나, 아니면 마지막에 든 낱개다.
            var toPlace = HeldWhole != null ? HeldWhole : heldPieces.Count > 0 ? heldPieces[heldPieces.Count - 1] : null;
            if (toPlace != null && !SkipLid(toPlace, hit))
            {
                // 집기 전 놓여 있던 월드 방향 그대로 놓는다(통째로 든 물건은 R로 돌린 각도를 더한다). 면마다 면 방향을 빼서 면 기준 각도로 바꾼다.
                var worldYaw = toPlace.PickedYaw + (toPlace == HeldWhole ? itemYaw : 0f);
                float YawOn(PlaceSurface s) => worldYaw - Quaternion.LookRotation(s.transform.forward, s.transform.up).eulerAngles.y;
                // 통째로 든 물건으로 다른 물건이나 기구, 가게 벽을 가리키면 그 뒤(벽이면 그 앞 바닥)의 면에서 옆으로 밀어 붙인다. 너무 멀리 밀어야 하면 빨간 미리보기로 겹쳐 보인다.
                var push = hit.collider.TryGetComponent<PlaceSurface>(out var surface) && surface.Kind != SurfaceKind.Wall;
                var placeBox = toPlace.LocalBox;
                if (toPlace.TryGetComponent<StackTop>(out var stackHeld) && (stackHeld.Free || stackHeld.IsPack)) placeBox = stackHeld.WithRiders(placeBox);
                // 사각 도시락을 들고 놓인 사각 도시락의 윗면을 보면 작업대 윗면처럼 겨눈 자리에 놓는다.
                if (toPlace == HeldWhole && FreeTopBelow(hit, toPlace) is StackTop freeTop)
                {
                    surface = freeTop.Surface;
                    push = look.OnTop = true;
                }
                var blockedAt = push ? (Vector3?)null : hit.point;
                // 쌀 포대나 재료 팩을 들고 놓인 같은 묶음의 윗면을 보면 아래 것 가운데에 방향까지 맞춰 올린다.
                if (!FixtureCarrier.StackSnapOff && toPlace == HeldWhole && StackBelow(hit, toPlace) is Item below)
                {
                    look.CanPlace = PlaceSurface.TryGetStackPose(below.transform, below.LocalBox, placeBox, stackMargin, out look.PlacePose);
                    surface = null;
                }
                else
                {
                    if (!push && toPlace == HeldWhole) surface = PlaceSurface.FindBehind(ray, reach, behindHits);
                    if (surface != null) look.CanPlace = surface.TryGetPose(ray, reach, placeBox, out look.PlacePose, YawOn(surface), blockedAt, hit.normal);
                    // 뒤의 면에 자리를 못 구하면(냉장고 맨 위 칸의 뒷벽이나 천장, 냉장고 바깥 옆면이나 문) 그 점 바로 아래 면에 벽에 붙여 놓는다.
                    if (!push && toPlace == HeldWhole && !PlaceSurface.HasPose(look.PlacePose)
                        && PlaceSurface.FindBelow(hit, reach, behindHits, placeBox, out var start) is PlaceSurface under)
                    {
                        surface = under;
                        look.CanPlace = under.TryGetPose(new Ray(start, Vector3.down), reach, placeBox, out look.PlacePose, YawOn(under), null, hit.normal);
                    }
                }
                aimingSurface = surface != null;
                // 봉투를 들고 카운터 줄의 봉투 놓을 자리 근처를 가리키면 실루엣과 놓는 자리를 그 가운데로 맞춘다.
                // 루트가 아니라 충돌 상자 가운데를 맞춘다.
                if (toPlace == HeldWhole && look.CanPlace && toPlace.TryGetComponent<TakeoutBag>(out _))
                {
                    var middle = look.PlacePose.rotation * toPlace.LocalBox.center;
                    middle.y = 0f;
                    foreach (var lane in dropLanes)
                        if (lane != null && lane.TrySnap(look.PlacePose.position + middle, toPlace, out var snapped))
                        {
                            look.PlacePose.position = snapped - middle;
                            break;
                        }
                }
            }
            placePose = look.PlacePose;
            var pourTarget = PlanPour(hit.collider.GetComponentInParent<FryerOil>());
            if (pouringInto != null && pourTarget != pouringInto) CancelPour();

            var clickAction = PlanPaint(ray, out var handLabel) ?? PlanPan(look, out handLabel) ?? PlanClickUse(look.Interactable, pourTarget != null, out handLabel);
            if (clickAction != null) canSpray = false;
            var handAction = clickAction ?? PlanSpray(out handLabel) ?? PlanLid(hit.collider, out handLabel) ?? PlanRice(hit.collider, out handLabel) ?? PlanSink(look, out handLabel) ?? PlanTrash(look, out handLabel) ?? PlanHand(look, out handLabel);
            var handPlaces = placing != null;
            // 팩이나 팬, 트레이를 들고 하는 팬 조작은 오른쪽 클릭도 왼쪽 클릭과 같다. 빈손의 오른쪽 클릭은 뒤집기가 아니라 들기다.
            var wholeAction = PlanTrash(look, out var wholeLabel) ?? (HeldWhole != null ? PlanPan(look, out wholeLabel) : null) ?? PlanWhole(look, out wholeLabel);
            // 왼쪽 클릭이 내려놓기가 아닌 조작(밥 푸기, 담기, 뚜껑 열기 등)이면 오른쪽 클릭 내려놓기 실루엣은 띄우지 않는다. 헷갈리기 때문이다.
            if (handAction != null && !handPlaces && !slotPreview && !canSpray) placing = null;
            var useAction = PlanUse(look, out var useLabel);
            var movable = PlanCarry(look);
            if (slotPreview) placePose = slotPose;
            // 든 물건을 놓을 자리는 구했지만 겹치거나 다른 물건을 가리켜 놓지 못하고, 할 수 있는 다른 손 동작도 없으면 빨갛게 보인다.
            blockedPlace = toPlace != null && toPlace == HeldWhole && !look.CanPlace && PlaceSurface.HasPose(look.PlacePose)
                && handAction == null && wholeAction == null && !slotPreview;

            if (pourTarget != null) hints.Add(new ActionHint(hand, Loc.Get("hint.pourOil"), true));
            // 왼쪽과 오른쪽 클릭이 같은 일을 하면 칩 하나에 둘 다 보인다.
            if (handAction != null && wholeAction != null && handLabel == wholeLabel) hints.Add(new ActionHint(hand, handLabel, alt: whole));
            else
            {
                if (handAction != null) hints.Add(new ActionHint(hand, handLabel, canSpray, useAction != null && handLabel == useLabel ? use : null));
                if (wholeAction != null) hints.Add(new ActionHint(whole, wholeLabel));
            }
            // 왼쪽 클릭과 E가 같은 일(물 받기)을 하면 칩 하나에 둘 다 보인다.
            if (useAction != null && !(handAction != null && handLabel == useLabel)) hints.Add(new ActionHint(use, useLabel));
            if (movable != null) hints.Add(new ActionHint(carry, Loc.Get("hint.move"), true));
            if (movable != null && carry.IsInProgress()) CarryProgress = carry.GetTimeoutCompletionPercentage();
            // 사장 차량은 실수로 퇴근하지 않게(알바 그만두는 문도) E나 빈손 왼쪽 클릭을 길게 눌러야 퇴근한다. 조준점 둘레 게이지가 찬다.
            var van = look.Interactable is IHoldInteractable aimedVan && aimedVan.UseLabel.Length > 0 ? aimedVan : null;
            if (hand.WasPressedThisFrame()) vanPressed = van != null && HandsEmpty;
            else if (van == null) vanPressed = false;
            if (van != null) hints.Add(new ActionHint(holdUse, van.UseLabel, true, HandsEmpty ? hand : null));
            if (van != null && holdUse.IsInProgress()) CarryProgress = holdUse.GetTimeoutCompletionPercentage();
            else if (vanPressed && holdHand.IsInProgress()) CarryProgress = holdHand.GetTimeoutCompletionPercentage();

            if (pourTarget != null && hand.IsPressed()) Pour(pourTarget);
            else if (hand.WasPressedThisFrame() && handAction != null) handAction();
            else if (whole.WasPressedThisFrame() && wholeAction != null) wholeAction();
            else if (use.WasPressedThisFrame() && useAction != null) useAction();
            else if (carry.WasPerformedThisFrame() && movable != null) PickUp(movable);
            else if (van != null && (holdUse.WasPerformedThisFrame() || (vanPressed && holdHand.WasPerformedThisFrame()))) van.Use();
            else return false;
            return true;
        }

        // 왼쪽 클릭 길게. 기름이 든 식용유 통(새 통, 튀김기에서 뺀 기름을 받은 통)을 들고 비어 있는 튀김기를 보면 붓는다. 붓고 있는 튀김기는 계속 대상이다.
        private FryerOil PlanPour(FryerOil fryer)
        {
            if (fryer == null || HeldWhole == null || !HeldWhole.TryGetComponent<OilCan>(out var can) || can.IsEmpty) return null;
            return fryer == pouringInto || fryer.CanPour ? fryer : null;
        }

        // 누르고 있는 동안 통이 떠서 기울며 기름이 찬다. 끝까지 누르면 빈 통이 손으로 돌아온다.
        private void Pour(FryerOil fryer)
        {
            var can = HeldWhole.GetComponent<OilCan>();
            if (pouringInto == null)
            {
                pouringInto = fryer;
                pourTimer = 0f;
                fryer.BeginPour(can);
            }
            pourTimer += Time.deltaTime;
            var progress = Mathf.Clamp01(pourTimer / fryer.PourSeconds);
            CarryProgress = progress;
            if (progress < 1f)
            {
                fryer.SetPour(progress);
                return;
            }
            fryer.FinishPour();
            pouringInto = null;
            HeldWhole.Hold(holdPoint, true);
        }

        private void CancelPour()
        {
            pouringInto.CancelPour();
            pouringInto = null;
            HeldWhole.Hold(holdPoint, true);
        }

        // E. 기구 조작. 택배 상자는 풀면서 나온 기구를 곧바로 들어 배치 상태가 되므로 손이 비어 있어야 한다.
        private Action PlanUse(Look look, out string label)
        {
            label = look.Interactable != null ? look.Interactable.UseLabel : "";
            if (label.Length == 0) return null;
            // 사장 차량처럼 길게 누르는 것은 E 길게(holdUse)가 맡는다.
            if (look.Interactable is IHoldInteractable) return null;
            if (look.Interactable is DeliveryBox box)
                return HeldWhole == null && heldPieces.Count == 0 ? () => PickUp(box.Unpack()) : null;
            return look.Interactable.Use;
        }

        // F 길게 누르기. 손이 비어 있고 가구나 조리 기구를 보고 있으면 그 기구를 든다. 통째로 드는 것(Pack)은 오른쪽 클릭이 맡는다.
        // 가구와 큰 기구(InteriorOnly)는 인테리어 모드에서만 옮긴다.
        private Movable PlanCarry(Look look)
        {
            if (HeldWhole != null || heldPieces.Count > 0) return null;
            return look.Movable != null && !look.Movable.IsPack && !look.Movable.InteriorOnly ? look.Movable : null;
        }

        // B로 인테리어 모드에 들어가고 나온다. 손이 비어 있어야 들어간다. 모드에서는 Esc로도 나온다.
        private void ToggleInterior()
        {
            if (InteriorMode)
            {
                if (interiorToggle.WasPressedThisFrame() || closeMenu.WasPressedThisFrame())
                {
                    InteriorMode = false;
                    wellMode = false;
                }
                return;
            }
            if (InteriorLocked || !interiorToggle.WasPressedThisFrame() || HeldWhole != null || heldPieces.Count > 0) return;
            if (pouringInto != null) CancelPour();
            InteriorMode = true;
        }

        // 인테리어 모드. 옮길 수 있는 것을 보면 외곽선을 그리고, 왼쪽 클릭으로 든다. 다른 조작은 하지 않는다.
        private void RefreshInterior()
        {
            Target = null;
            hints.Clear();
            // 홈 파기에서는 R 누르기가 여러 프레임에 걸치므로 UpdateRotate가 상태를 이어 간다.
            if (!wellMode)
            {
                rotating = false;
                controller.LookLocked = false;
            }
            preview.Hide();
            if (!controller.IsActive) return;
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            if (wellMode)
            {
                RefreshWell(ray);
                return;
            }
            if (gridToggle.WasPressedThisFrame()) carrier.ToggleGrid();
            if (!Physics.Raycast(ray, out var hit, reach)) return;
            var movable = hit.collider.GetComponentInParent<Item>() == null ? hit.collider.GetComponentInParent<Movable>() : null;
            if (movable == null) return;
            Target = hit.collider.gameObject;
            Highlighted = movable;
            hints.Add(new ActionHint(hand, Loc.Get("hint.move")));
            var wells = movable.GetComponent<TrayWellTop>();
            if (wells != null) hints.Add(new ActionHint(use, Loc.Get("hint.wellMode")));
            if (hand.WasPressedThisFrame()) PickUp(movable);
            else if (wells != null && use.WasPressedThisFrame())
            {
                wellMode = true;
                wellKind = 0;
                wellKinds = OpenKinds(wells);
                itemYaw = 0f;
            }
        }

        // 홈 파기. 작업대 상판을 보면 팔 자리(이미 판 홈이면 메울 자리) 미리보기를 띄우고 왼쪽 클릭으로 파거나 메운다.
        // R로 홈을 돌린다. E는 팔 홈 종류를 바꾸고(공용 트레이, 반찬 트레이) 마지막 종류에서 누르면 그만둔다. 오른쪽 클릭은 바로 그만둔다.
        private void RefreshWell(Ray ray)
        {
            var aimed = Physics.Raycast(ray, out var hit, reach) ? hit.collider.GetComponentInParent<TrayWellTop>() : null;
            if (aimed != null) wellKinds = OpenKinds(aimed);
            var kinds = wellKinds;
            if (use.WasPressedThisFrame()) wellKind++;
            if (whole.WasPressedThisFrame() || wellKind >= kinds)
            {
                wellMode = false;
                rotating = false;
                controller.LookLocked = false;
                return;
            }
            UpdateRotate();
            AddRotateHints(true);
            var last = wellKind + 1 >= kinds;
            if (last) hints.Add(new ActionHint(use, Loc.Get("hint.cancel"), alt: whole));
            else
            {
                hints.Add(new ActionHint(use, Loc.Get(aimed != null ? aimed.SwitchHint(wellKind + 1) : "hint.toSideWell")));
                hints.Add(new ActionHint(whole, Loc.Get("hint.cancel")));
            }
            var wells = aimed;
            if (wells == null || !wells.TryAim(ray, reach, itemYaw, wellKind, out var aim)) return;
            Target = hit.collider.gameObject;
            var filling = aim.Hole >= 0;
            preview.Show(filling ? wells.PatchGhostFor(aim.Kind) : wells.HoleGhostFor(aim.Kind), aim.Pose, !aim.Valid, !filling);
            if (!aim.Valid) return;
            hints.Insert(0, new ActionHint(hand, Loc.Get(filling ? "hint.fillWell" : wells.CutHint(wellKind))));
            if (hand.WasPressedThisFrame()) wells.Apply(aim);
        }

        private int OpenKinds(TrayWellTop wells) => wells.OpenKinds(reputation != null ? reputation.Level : int.MaxValue);

        // 그리드는 인테리어 모드에서 들었거나 모드 전용 기구(택배 상자에서 꺼낸 튀김기 등)일 때만 쓴다.
        private void PickUp(Movable movable)
        {
            carrier.GridAllowed = InteriorMode || movable.InteriorOnly;
            carrier.PickUp(movable);
        }

        // 기구를 들고 있는 동안. 다른 손 동작은 하지 않는다.
        private void RefreshCarrying()
        {
            Target = null;
            hints.Clear();
            preview.Hide();
            if (!controller.IsActive) return;
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            if (InteriorMode)
            {
                RefreshCarryingInterior(ray);
                return;
            }
            // 통째로 든 것(디스펜서, 박스)은 봉지처럼 오른쪽 클릭으로 내려놓는다. 택배 상자는 왼쪽 클릭으로도 내려놓는다. 취소는 없다.
            if (carrier.Carried.IsPack)
            {
                var packRotate = carrier.CanRotate;
                if (packRotate) UpdateRotate();
                // 든 채로 냉장고 문을 보면 왼쪽 클릭이나 E로 연다. 그동안 왼쪽 클릭으로 내려놓지 않는다.
                var aimed = Physics.Raycast(ray, out var packHit, reach) ? packHit.collider : null;
                var door = aimed != null ? aimed.GetComponentInParent<FridgeDoor>() : null;
                if (door != null)
                {
                    hints.Add(new ActionHint(hand, door.UseLabel, alt: use));
                    if (hand.WasPressedThisFrame() || use.WasPressedThisFrame()) door.Use();
                }
                // 빈 택배 상자를 든 채 쓰레기통을 보면 왼쪽 클릭이나 오른쪽 클릭으로 버린다.
                var bin = aimed != null ? aimed.GetComponentInParent<TrashBin>() : null;
                if (bin != null && carrier.HoldsEmptyBoxes)
                {
                    hints.Add(new ActionHint(hand, Loc.Get(carrier.CarriedCount > 1 ? "hint.dumpAll" : "hint.throwAway"), alt: whole));
                    if (hand.WasPressedThisFrame() || whole.WasPressedThisFrame())
                    {
                        carrier.Discard();
                        bin.Swing();
                    }
                    return;
                }
                var either = carrier.Carried.PlaceWithHand && door == null;
                if (carrier.Tick(ray, reach, whole.WasPressedThisFrame() || (either && hand.WasPressedThisFrame())))
                    hints.Add(either ? new ActionHint(hand, Loc.Get("hint.place"), alt: whole) : new ActionHint(whole, Loc.Get("hint.placeWhole")));
                AddRotateHints(packRotate);
                return;
            }
            // F를 다시 누르거나 오른쪽 클릭으로 취소한다.
            if (carry.WasPressedThisFrame() || whole.WasPressedThisFrame())
            {
                carrier.Cancel();
                rotating = false;
                controller.LookLocked = false;
                return;
            }
            var canRotate = carrier.CanRotate;
            if (canRotate) UpdateRotate();
            var useGrid = carrier.UsesGrid && carrier.GridAllowed;
            if (useGrid && gridToggle.WasPressedThisFrame()) carrier.ToggleGrid();
            var canPlace = carrier.Tick(ray, reach, hand.WasPressedThisFrame());
            if (canPlace) hints.Add(new ActionHint(hand, Loc.Get("hint.place")));
            AddRotateHints(canRotate);
            if (useGrid) hints.Add(new ActionHint(gridToggle, carrier.GridOn ? Loc.Get("grid.off") : Loc.Get("grid.on")));
            hints.Add(new ActionHint(carry, Loc.Get("hint.cancel"), alt: whole));
        }

        // 인테리어 모드에서 든 동안. 왼쪽 클릭으로 놓고, 오른쪽 클릭이나 Esc로 원래 자리에 되돌린다. 통째로 드는 것도 같다.
        private void RefreshCarryingInterior(Ray ray)
        {
            if (whole.WasPressedThisFrame() || closeMenu.WasPressedThisFrame())
            {
                carrier.Cancel();
                rotating = false;
                controller.LookLocked = false;
                return;
            }
            var canRotate = carrier.CanRotate;
            if (canRotate) UpdateRotate();
            if (gridToggle.WasPressedThisFrame()) carrier.ToggleGrid();
            if (carrier.Tick(ray, reach, hand.WasPressedThisFrame())) hints.Add(new ActionHint(hand, Loc.Get("hint.place")));
            AddRotateHints(canRotate);
            hints.Add(new ActionHint(whole, Loc.Get("hint.cancel"), alt: closeMenu));
        }

        private void AddRotateHints(bool canRotate)
        {
            if (!canRotate) return;
            hints.Add(new ActionHint(rotate, Loc.Get("hint.rotateStep", rotateStep)));
            hints.Add(new ActionHint(rotate, Loc.Get("hint.rotateMouse"), true));
        }

        // R을 freeRotateHoldTime보다 짧게 누르면 다음 rotateStep도 배수로 돌린다.
        // 그보다 길게 누르고 있으면 그 자리에서 마우스 좌우로 각도 제한 없이 돌리고, 떼면 그리드 칸에 다시 맞춘다.
        private void UpdateRotate()
        {
            if (rotate.WasPressedThisFrame())
            {
                rotating = true;
                freeRotating = false;
                rotateHeldTime = 0f;
            }
            if (rotating && rotate.IsPressed())
            {
                rotateHeldTime += Time.deltaTime;
                if (!freeRotating && rotateHeldTime >= freeRotateHoldTime)
                {
                    freeRotating = true;
                    if (carrier.IsCarrying) carrier.BeginFreeRotate();
                }
                if (freeRotating)
                {
                    var degrees = lookInput.ReadValue<Vector2>().x * freeRotateSensitivity;
                    if (carrier.IsCarrying) carrier.Rotate(degrees);
                    else itemYaw = Mathf.Repeat(itemYaw + degrees, 360f);
                }
            }
            if (rotating && !rotate.IsPressed())
            {
                if (freeRotating) { if (carrier.IsCarrying) carrier.EndFreeRotate(); }
                else if (carrier.IsCarrying) carrier.StepRotate(rotateStep);
                // 기구의 StepRotate와 같이 다음 rotateStep도 배수까지 돌린다.
                else itemYaw = Mathf.Repeat((Mathf.Floor(itemYaw / rotateStep + 0.001f) + 1f) * rotateStep, 360f);
                rotating = false;
                freeRotating = false;
            }
            // 누르고 있는 동안은 시선을 멈춘다. 짧게 누를 때도 그 사이 시선이 흔들리지 않는다.
            controller.LookLocked = rotating;
        }

        // 왼쪽 클릭. 바닥재나 벽지 낱개(또는 그것이 든 봉지)를 들고 바를 수 있는 면을 보면 하나를 써서 바로 바른다.
        // 다른 왼쪽 클릭 동작보다 먼저다. 이미 같은 재질인 면이면 바르지 않고 원래 동작(내려놓기 등)을 한다.
        private Action PlanPaint(Ray ray, out string label)
        {
            label = "";
            if (painter == null) return null;
            var container = heldPieces.Count == 0 && HeldWhole != null ? HeldWhole.GetComponent<PieceContainer>() : null;
            var next = heldPieces.Count > 0 ? heldPieces[heldPieces.Count - 1] : container != null ? container.Last : null;
            var finish = next != null ? next.Data.Finish : null;
            if (finish == null || !painter.Preview(ray, reach, finish)) return null;

            var verb = finish.Target == FinishTarget.Floor ? Loc.Get("hint.layFloor") : Loc.Get("hint.wallpaper");
            label = Loc.Get("hint.paintLeft", verb, container != null ? container.Count : heldPieces.Count);
            return () =>
            {
                painter.Apply(finish);
                if (container != null) container.TakeOne(HeldWhole);
                else RemoveLastPiece();
                Destroy(next.gameObject);
            };
        }

        // 왼쪽 클릭. 밥솥 뚜껑을 보면 무엇을 들고 있든 열고 닫는다. 뚜껑이 아닌 몸체(앞 패널 포함)를 보면 밥을 짓는데, 이것은 맨손이거나 주걱을 든 채로만 한다.
        // 왼쪽 클릭. 냉장고 문과 PC, 주문 내역 모니터, 포스기 화면 버튼, 튀김기 전원, 화구 레버는 무엇을 들고 있든 E처럼 쓴다.
        // 기름이 든 식용유 통을 들고 튀김기를 보면 왼쪽 클릭은 붓기이므로 전원은 E로만 켜고 끈다.
        private static Action PlanClickUse(IInteractable target, bool pouring, out string label)
        {
            label = "";
            var fryer = target is FryerOil && !pouring;
            if (!(target is FridgeDoor) && !(target is ShopTerminal) && !(target is OrderMonitor) && !(target is PosButton) && !(target is GroupPhone) && !(target is ShopBlind) && !(target is BurnerLever) && !(target is DishSpot { Clickable: true }) && !fryer) return null;
            if (string.IsNullOrEmpty(target.UseLabel)) return null;
            label = target.UseLabel;
            return target.Use;
        }

        // 왼쪽 클릭(무언가 들고 있으면 오른쪽 클릭도). 고기 팩을 팬에 통째로 올리고, 다 익은 팬을 빈 트레이에 전부 쏟고, 맨손으로 화구 위의 고기를 뒤집는다.
        // 팬과 팩, 팬과 트레이는 어느 쪽을 들고 어느 쪽을 보든 같다.
        private Action PlanPan(Look look, out string label)
        {
            label = "";
            var pan = look.Item != null ? look.Item.GetComponent<FryPan>() : null;
            var other = HeldWhole != null ? HeldWhole.GetComponent<PieceContainer>() : null;
            if (HeldWhole != null && HeldWhole.TryGetComponent<FryPan>(out var heldPan))
            {
                pan = heldPan;
                other = look.Container;
            }
            else if (HeldWhole != null && HoldsPile(HeldWhole)) return null;
            if (pan == null) return null;
            if (HandsEmpty && pan.UseLabel.Length > 0)
            {
                label = pan.UseLabel;
                return pan.Use;
            }
            if (pan.CanAdd(other))
            {
                label = Loc.Get("hint.putKind", other.Kind.DisplayName);
                return () =>
                {
                    PlaySet(other.Last);
                    pan.Add(other);
                };
            }
            if (!pan.CanPourInto(other)) return null;
            label = Loc.Get("hint.moveAll");
            return () =>
            {
                pan.PourInto(other);
                PlaySet(other.Last);
            };
        }

        // 왼쪽 클릭 길게. 소화기를 들고 있으면 무엇을 보든 뿜는다. 뿜는 일은 누르는 동안 Update가 한다. 내려놓기는 오른쪽 클릭이다.
        private Action PlanSpray(out string label)
        {
            label = canSpray ? Loc.Get("hint.spray") : "";
            return canSpray ? () => { } : null;
        }

        private Action PlanLid(Collider target, out string label)
        {
            label = "";
            var cooker = target.GetComponentInParent<RiceCooker>();
            if (cooker == null) return null;
            if (cooker.IsLid(target) && cooker.CanToggleLid)
            {
                label = cooker.LidLabel;
                return cooker.ToggleLid;
            }
            if (heldPieces.Count > 0 || !cooker.CanUseWith(HeldWhole)) return null;
            // 내솥이나 꽂힌 주걱을 직접 보면 그것을 집는다.
            if (target.GetComponentInParent<Item>() != null) return null;
            // 거치대를 보면 밥 짓기보다 주걱을 꽂고 드는 일이 먼저다.
            var holder = target.GetComponentInParent<PaddleHolder>();
            if (holder != null && HeldWhole != null && holder.CanReceive(HeldWhole)) return null;
            if (cooker.CanCook && (HeldWhole != null || holder == null || holder.Paddle == null))
            {
                label = Loc.Get("hint.cookRice");
                return cooker.StartCook;
            }
            // 맨손으로 바깥 몸체를 누르면 거치대에 꽂힌 주걱을 든다.
            if (HeldWhole == null && (holder != null && holder.Paddle != null ? holder.Paddle : cooker.DockedPaddle) is Item docked)
            {
                label = Loc.Get("hint.takePaddle");
                return () => HoldWhole(docked);
            }
            return null;
        }

        // 내려놓을 자리를 찾지 않을지. 든 것이 뚜껑이면 놓는 면을 정확히 가리키고 근처에 음식이 담긴 보울이나 도시락이 없을 때만 내려놓을 자리를 찾는다.
        private bool SkipLid(Item held, RaycastHit hit)
        {
            // 재료가 든 용기를 들고 그 재료를 얹는 보울이나 도시락 근처를 보면 하나씩 얹으려는 것이다. 이미 얹어 더 얹을 수 없어도 실루엣을 띄우지 않는다.
            if (held.TryGetComponent<PieceContainer>(out var pieces) && pieces.Last != null && NearFoodFor(pieces.Last.Data, hit.point)) return true;
            // 봉투를 들고 완성 음식 근처를 보거나, 완성 음식을 들고 봉투 근처를 보면 담으려는 것이다.
            if (NearBagging(held, hit.point)) return true;
            // 주걱은 밥이 없을 때 빈 면을 정확히 볼 때만 내려놓는다. 밥을 푸고 담는 동안 실루엣이 뜨지 않게 한다.
            if (held.TryGetComponent<RicePaddle>(out var paddle))
                return paddle.HasRice || !hit.collider.TryGetComponent<PlaceSurface>(out var top) || top.Kind == SurfaceKind.Wall || NearRice(hit.point);
            if (!held.TryGetComponent<TrayNest>(out var nest)) return false;
            // 음식이 담긴 용기를 들고 뚜껑 더미를 보면 덮으려는 것이므로 그 옆에 놓을 자리를 찾지 않는다.
            if (!nest.IsLid) return !nest.IsEmpty && hit.collider.GetComponentInParent<TrayNest>() is TrayNest lids && lids.IsLid;
            if (!hit.collider.TryGetComponent<PlaceSurface>(out var surface) || surface.Kind == SurfaceKind.Wall) return true;
            var count = Physics.OverlapSphereNonAlloc(hit.point, lidClearance, nearLid, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                if (nearLid[i].GetComponentInParent<RiceBowl>() is RiceBowl bowl && !bowl.IsEmpty) return true;
                if (nearLid[i].GetComponentInParent<SquareLunchbox>() is SquareLunchbox lunchbox && !lunchbox.IsEmpty) return true;
            }
            return false;
        }

        // 든 봉투에 담을 완성 음식이나, 든 완성 음식을 담을 봉투가 point 근처에 있는지.
        private bool NearBagging(Item held, Vector3 point)
        {
            IItemReceiver bag = held.TryGetComponent<TakeoutBag>(out var heldBag) ? heldBag : held.TryGetComponent<GroupBox>(out var heldBox) ? heldBox : null;
            if (bag == null && !TakeoutBag.TryGetMenu(held, out _, out _, out _)) return false;
            var count = Physics.OverlapSphereNonAlloc(point, lidClearance, nearLid, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var other = nearLid[i].GetComponentInParent<Item>();
                if (other == null || other == held) continue;
                if (bag != null ? bag.CanReceive(other) : other.TryGetComponent<TakeoutBag>(out var placed) ? placed.CanReceive(held) : other.TryGetComponent<GroupBox>(out var group) ? group.CanReceive(held) : other.GetComponent<BagStack>() != null) return true;
            }
            return false;
        }

        // point 근처에 밥솥, 내솥이나 밥을 담는 보울, 사각 도시락 용기가 있는지.
        private bool NearRice(Vector3 point)
        {
            var count = Physics.OverlapSphereNonAlloc(point, lidClearance, nearLid, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
                if (nearLid[i].GetComponentInParent<RiceCooker>() != null || nearLid[i].GetComponentInParent<RicePot>() != null
                    || nearLid[i].GetComponentInParent<RiceBowl>() != null || nearLid[i].GetComponentInParent<SquareLunchbox>() != null) return true;
            return false;
        }

        // point 근처에 kind를 얹는 보울(밥이 담긴 것)이나 사각 도시락이 있는지.
        private bool NearFoodFor(ItemData kind, Vector3 point)
        {
            var count = Physics.OverlapSphereNonAlloc(point, lidClearance, nearLid, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                if (nearLid[i].GetComponentInParent<RiceBowl>() is RiceBowl bowl && bowl.HasRice && bowl.Uses(kind)) return true;
                if (nearLid[i].GetComponentInParent<SquareLunchbox>() is SquareLunchbox lunchbox && lunchbox.Uses(kind)) return true;
            }
            return false;
        }

        // 팩을 여러 개 쌓은 채 들었는지. 이때는 꺼내거나 넣거나 버리지 않고 내려놓기만 한다.
        private static bool HoldsPile(Item held) => held.TryGetComponent<StackTop>(out var stack) && stack.IsPack && stack.HasRiders;

        // 든 쌀 포대나 재료 팩(StackTop)으로 놓인 같은 묶음의 윗면을 보고 있으면 그 아래 것.
        private static Item StackBelow(RaycastHit hit, Item held)
        {
            if (!held.TryGetComponent<StackTop>(out var stack) || stack.Free) return null;
            var below = hit.collider.GetComponentInParent<Item>();
            if (below == null || below == held || !below.TryGetComponent<StackTop>(out var under) || !under.CanStack(stack, hit.point)) return null;
            return Vector3.Dot(hit.normal, below.transform.up) > 0.7f ? below : null;
        }

        // 든 사각 도시락으로 놓인 사각 도시락의 윗면을 보고 있으면 그 윗면. 빈 용기가 겹친 더미 위에는 올리지 않는다.
        private static StackTop FreeTopBelow(RaycastHit hit, Item held)
        {
            if (!held.TryGetComponent<StackTop>(out var mine) || !mine.Free) return null;
            var below = hit.collider.GetComponentInParent<Item>();
            if (below == null || below == held || below.Data != held.Data || !below.TryGetComponent<StackTop>(out var top)) return null;
            if (below.TryGetComponent<TrayNest>(out var nest) && nest.InStack) return null;
            return Vector3.Dot(hit.normal, below.transform.up) > 0.7f ? top : null;
        }

        // 왼쪽 클릭. 개수대의 물 받기는 E와 왼쪽 클릭 둘 다 된다.
        private Action PlanSink(Look look, out string label)
        {
            label = "";
            if (!(look.Interactable is SinkBasin sink) || sink.UseLabel.Length == 0) return null;
            label = sink.UseLabel;
            return sink.Use;
        }

        // 왼쪽 클릭. 쌀이 든 포대나 되박을 들고 내솥을 보면 붓고, 빈 되박을 들고 포대를 보면 뜬다. 든 것은 손에 그대로 남는다.
        // 내솥은 직접 보거나, 내솥이 든 밥솥(뚜껑이 열린)이나 개수대를 봐도 된다.
        private Action PlanRice(Collider target, out string label)
        {
            label = "";
            if (HeldWhole != null && HeldWhole.TryGetComponent<RicePaddle>(out var paddle)) return PlanPaddle(paddle, target, out label);
            if (HeldWhole != null && HeldWhole.TryGetComponent<TrayNest>(out var bowls) && bowls.TopItem.TryGetComponent<RiceBowl>(out var heldBowl)) return PlanBowlScoop(heldBowl, target, out label);
            if (HeldWhole == null || !HeldWhole.TryGetComponent<RiceStock>(out var stock)) return null;
            // 위에 다른 것을 쌓은 채 든 포대는 옮기기만 한다.
            if (HeldWhole.TryGetComponent<StackTop>(out var stack) && stack.HasRiders) return null;
            var pot = target.GetComponentInParent<RicePot>();
            if (pot == null && target.GetComponentInParent<RiceCooker>() is RiceCooker cooker) pot = cooker.Pot;
            if (pot == null && target.GetComponentInParent<SinkBasin>() is SinkBasin sink) pot = sink.Pot;
            if (pot != null && stock.CanPourInto(pot))
            {
                label = Loc.Get("hint.pourRice", stock.PourAmount(pot));
                return WithSound(ricePourSound, pot.transform, () => stock.PourInto(pot));
            }
            var source = target.GetComponentInParent<RiceStock>();
            if (source == null || !stock.CanScoopFrom(source)) return null;
            label = Loc.Get("hint.scoopRice", stock.ScoopAmount(source));
            return WithSound(ricePourSound, source.transform, () => stock.ScoopFrom(source));
        }

        // 왼쪽 클릭. 꺼내기, 넣기, 들기, 내려놓기, 담기, 되돌리기.
        // 왼쪽 클릭. 빈 주걱으로 밥이 든 내솥(직접 보거나 뚜껑이 열린 밥솥)을 보면 한 번 푸고, 밥이 든 주걱으로 빈 보울이나 사각 도시락 용기를 보면 담는다.
        private Action PlanPaddle(RicePaddle paddle, Collider target, out string label)
        {
            label = "";
            // 거치대를 보면 밥을 푸지 않고 꽂는다.
            if (target.GetComponentInParent<PaddleHolder>() is PaddleHolder holder && holder.CanReceive(HeldWhole)) return null;
            var pot = target.GetComponentInParent<RicePot>();
            if (pot == null && target.GetComponentInParent<RiceCooker>() is RiceCooker cooker) pot = cooker.Pot;
            if (pot != null && paddle.CanScoop(pot))
            {
                label = Loc.Get("hint.scoopCooked");
                return WithSound(riceScoopSound, pot.transform, () => paddle.Scoop(pot));
            }
            var lunchbox = target.GetComponentInParent<SquareLunchbox>();
            if (lunchbox != null && paddle.CanServe(lunchbox))
            {
                label = Loc.Get("hint.serveRice");
                return WithSound(riceScoopSound, lunchbox.transform, () => paddle.Serve(lunchbox));
            }
            var bowl = target.GetComponentInParent<RiceBowl>();
            if (bowl == null || !paddle.CanServe(bowl)) return null;
            label = Loc.Get("hint.serveRice");
            return WithSound(riceScoopSound, bowl.transform, () => paddle.Serve(bowl));
        }

        // 왼쪽 클릭. 빈 보울을 들고 밥이 든 내솥(직접 보거나 뚜껑이 열린 밥솥)을 보면 주걱 없이 바로 한 번 담는다. 겹친 더미를 들었으면 맨 위 보울에 담는다.
        private Action PlanBowlScoop(RiceBowl bowl, Collider target, out string label)
        {
            label = "";
            var pot = target.GetComponentInParent<RicePot>();
            if (pot == null && target.GetComponentInParent<RiceCooker>() is RiceCooker cooker) pot = cooker.Pot;
            if (pot == null || !bowl.CanScoopFrom(pot)) return null;
            label = Loc.Get("hint.serveRice");
            return WithSound(riceScoopSound, pot.transform, () => bowl.ScoopFrom(pot));
        }

        // 왼쪽 클릭과 오른쪽 클릭. 무엇을 들고 있든 쓰레기통을 보면 버린다. 손에 든 낱개는 한 번에 다 버리고, 용기는 담긴 것을 먼저 다 버린다.
        private Action PlanTrash(Look look, out string label)
        {
            label = "";
            if (!(look.Receiver is TrashBin bin)) return null;
            if (heldPieces.Count > 0)
            {
                if (!heldPieces.TrueForAll(bin.CanReceive)) return null;
                label = Loc.Get(heldPieces.Count > 1 ? "hint.dumpAll" : "hint.throwAway");
                return () =>
                {
                    while (heldPieces.Count > 0)
                    {
                        var last = heldPieces[heldPieces.Count - 1];
                        RemoveLastPiece();
                        bin.Receive(last);
                    }
                };
            }
            var held = HeldWhole;
            if (held == null || HoldsPile(held)) return null;
            if (held.TryGetComponent<PieceContainer>(out var container) && container.Last != null && bin.CanReceive(container.Last))
            {
                label = Loc.Get("hint.dumpAll");
                return () =>
                {
                    while (container.Last != null && bin.CanReceive(container.Last)) bin.Receive(container.TakeOne(held));
                };
            }
            // 고기가 든 팬은 고기만 먼저 버린다.
            if (held.TryGetComponent<FryPan>(out var pan) && pan.HasMeat)
            {
                label = Loc.Get("hint.dumpAll");
                return () =>
                {
                    pan.Clear();
                    bin.Swing();
                };
            }
            if (!bin.CanReceive(held)) return null;
            label = Loc.Get("hint.throwAway");
            return () =>
            {
                HeldWhole = null;
                bin.Receive(held);
            };
        }

        private Action PlanHand(Look look, out string label)
        {
            label = "";
            if (HeldWhole != null) return PlanHandHoldingItem(look, out label);
            if (heldPieces.Count > 0) return PlanHandHoldingPieces(look, out label);

            // 봉투에 붙은 영수증을 보고 있으면 떼어 손에 든다.
            if (look.Item != null && look.Item.TryGetComponent<TakeoutBag>(out var receiptBag) && receiptBag.ReceiptHit(new Ray(cam.transform.position, cam.transform.forward), reach))
            {
                label = Loc.Get("hint.detachReceipt");
                return () => AddPiece(receiptBag.DetachReceipt(), null);
            }
            if (look.Source != null && look.Source.CanTake(null))
            {
                label = Loc.Get("hint.takeOut");
                var source = look.Source;
                return () =>
                {
                    var item = source.TakeOne(null);
                    if (item.IsPiece) AddPiece(item, source);
                    else HoldWhole(item);
                };
            }
            // 열린 택배 상자는 상자 자체를 봐도 안의 팩이나 더미 하나를 통째로 꺼낸다. 냉장고 맨 위 칸에서는 상자 속이 보이지 않기 때문이다.
            if (look.Item == null && look.Interactable is CardboardBox carton && carton.IsOpen && carton.NextPack != null)
            {
                label = Loc.Get("hint.takeOut");
                var pack = carton.NextPack;
                return () => HoldWhole(pack);
            }
            // 꺼낼 것이 없는 장식(트로피)은 왼쪽 클릭으로도 든다.
            if (look.Movable != null && IsHandDeco(look.Movable))
            {
                label = Loc.Get("hint.pickUp");
                var deco = look.Movable;
                return () => PickUp(deco);
            }
            // 빈 택배 상자는 꺼낼 것이 없으므로 왼쪽 클릭으로도 든다.
            if (look.Movable != null && look.Movable.IsPack && look.Movable.TryGetComponent<CardboardBox>(out var emptyCarton) && emptyCarton.IsEmpty)
            {
                label = Loc.Get("hint.pickUpWhole");
                var movable = look.Movable;
                return () => PickUp(movable);
            }
            // 빈 공용 트레이는 왼쪽 클릭으로도 든다. 겹친 더미는 맨 위 하나만 든다.
            if (look.Item != null && look.Item.TryGetComponent<TrayNest>(out var tray) && tray.IsEmpty)
            {
                label = Loc.Get("hint.pickUp");
                var top = tray.TopItem;
                return () => HoldWhole(top);
            }
            // 봉지, 바구니, 트레이는 오른쪽 클릭으로만 통째로 든다.
            if (look.Item != null && !IsPack(look.Item))
            {
                label = Loc.Get("hint.pickUp");
                var item = look.Item;
                return () =>
                {
                    if (item.IsPiece) AddPiece(item, null);
                    else HoldWhole(item);
                };
            }
            return null;
        }

        private Action PlanHandHoldingPieces(Look look, out string label)
        {
            label = "";
            var last = heldPieces[heldPieces.Count - 1];
            // 꺼낸 곳을 다시 보고 있으면 더 꺼낸다. 놓여 있던 것을 들어 꺼낸 곳이 없으면 같은 재료가 든 아무 곳에서나 더 꺼낸다.
            if (look.Source != null && (ReferenceEquals(look.Source, pieceOrigin) || (pieceOrigin == null && look.Source.NextKind == last.Data)) && heldPieces.Count < maxPieces && look.Source.CanTake(null))
            {
                label = Loc.Get("hint.takeOneMore");
                var source = look.Source;
                return () => AddPiece(source.TakeOne(null), source);
            }
            // 용기 밖에 놓인 같은 재료 낱개를 보면 꺼낼 때처럼 손에 더 든다. 꺼낸 곳은 그대로 기억한다.
            if (look.Item != null && look.Item.IsPiece && look.Item.Data == last.Data && heldPieces.Count < maxPieces)
            {
                label = Loc.Get("hint.pickUp");
                var loose = look.Item;
                return () => AddPiece(loose, pieceOrigin);
            }
            // 밥이 담긴 보울에는 썬 치킨과 계란지단을, 뚜껑을 덮은 보울에는 소스를 왼쪽 클릭으로 얹는다.
            if (look.Receiver is RiceBowl bowl && bowl.CanReceive(last))
            {
                label = bowl.Menu != null ? Loc.Get("hint.putOn", last.Data.DisplayName) : Loc.Get("hint.putKind", last.Data.DisplayName);
                return () =>
                {
                    RemoveLastPiece();
                    Put(bowl, last);
                };
            }
            // 사각 도시락 용기의 샐러드 칸에는 샐러드를 왼쪽 클릭으로 넣는다.
            if (look.Receiver is SquareLunchbox lunchbox && lunchbox.CanReceive(last))
            {
                label = lunchbox.Menu != null ? Loc.Get("hint.putOn", last.Data.DisplayName) : Loc.Get("hint.putKind", last.Data.DisplayName);
                return () =>
                {
                    RemoveLastPiece();
                    Put(lunchbox, last);
                };
            }
            // 음식이 든 봉투에는 배달 영수증을 왼쪽 클릭으로 붙인다.
            if (look.Receiver is TakeoutBag bag && bag.CanReceive(last))
            {
                label = Loc.Get("hint.attachReceipt");
                return () =>
                {
                    RemoveLastPiece();
                    Put(bag, last);
                };
            }
            // 기계 투입구(슬라이서)는 꺼낼 곳이 아니라 헷갈리지 않으므로 왼쪽 클릭으로 넣는다.
            if (look.Receiver is IMachineInput machine && machine.CanReceive(last))
            {
                label = Loc.Get("hint.put");
                return () =>
                {
                    RemoveLastPiece();
                    Put(machine, last);
                };
            }
            // 그 밖의 넣기는 오른쪽 클릭이다. 왼쪽 클릭은 꺼내기와 내려놓기만 한다.
            if (!look.CanPlace) return null;
            label = Loc.Get("hint.place");
            placing = last;
            var pose = look.PlacePose;
            return () =>
            {
                RemoveLastPiece();
                Place(last, pose);
            };
        }

        private Action PlanHandHoldingItem(Look look, out string label)
        {
            label = "";
            var held = HeldWhole;
            var heldContainer = held.GetComponent<PieceContainer>();
            var heldReceiver = held.GetComponent<IItemReceiver>();
            if (HoldsPile(held)) return PlanLoadPile(look, held, out label) ?? PlanPlaceStack(look, held, out label);

            // 뚜껑, 보울, 사각 도시락 용기를 들고 같은 종류 더미를 보면 맨 위 하나를 더 꺼내 손의 더미에 겹친다(손에 3개까지). 돌려놓기는 오른쪽 클릭이다.
            if (held.TryGetComponent<TrayNest>(out var handNest) && handNest.StacksInHand && look.Nest != null && look.Nest.GetComponent<Item>().Data == held.Data)
            {
                if (handNest.CanTakeOne(look.Nest))
                {
                    label = Loc.Get("hint.takeOut");
                    var pile = look.Nest;
                    return () => handNest.Nest(pile.TopNest);
                }
                // 더 꺼낼 수 없으면 맨 위 하나만 겹치고, 사각 도시락은 그 위에 올린다.
                if (!look.OnTop) return PlanStackOne(look, held, out label);
            }
            if (IsTrayStack(held)) return PlanStackOne(look, held, out label);
            if (PlanNest(look, held, out label) is Action nest) return nest;
            // 담긴 것이 메뉴와 맞는 보울이나 사각 도시락을 들고 뚜껑(더미)을 보면 맨 위 뚜껑 하나로 바로 덮는다.
            if (heldReceiver != null && look.Nest != null && look.Nest.IsLid && heldReceiver.CanReceive(look.Nest.TopItem))
            {
                label = Loc.Get("hint.closeLid");
                var lid = look.Nest.TopItem;
                return () => Put(heldReceiver, lid);
            }
            // 뚜껑 하나를 들고 담긴 것이 메뉴와 맞는 보울을 보면 덮는다. 메뉴가 아니면 덮지 않는다.
            if (look.Receiver is RiceBowl lidBowl && lidBowl.CanReceive(held))
            {
                label = Loc.Get("hint.closeLid");
                return () =>
                {
                    HeldWhole = null;
                    Put(lidBowl, held);
                };
            }
            if (look.Receiver is SquareLunchbox lidLunchbox && lidLunchbox.CanReceive(held))
            {
                label = Loc.Get("hint.closeLid");
                return () =>
                {
                    HeldWhole = null;
                    Put(lidLunchbox, held);
                };
            }
            // 기계 투입구(워머 칸, 슬라이서 받침판)는 왼쪽 클릭으로도 통째로 넣는다.
            if (look.Receiver is IMachineInput machine && machine.CanReceive(held))
            {
                label = ReceiveLabel(machine);
                if (machine.TryGetPreviewPose(held, out var slot)) PreviewAtSlot(held, slot);
                return () =>
                {
                    HeldWhole = null;
                    Put(machine, held);
                };
            }
            // 빈 용기(튀김 바구니)는 왼쪽 클릭으로도 통째로 넣는다 (튀김기 칸에 걸기).
            if (heldContainer != null && heldContainer.Last == null && IsPack(held) && look.Receiver != null
                && !ReferenceEquals(look.Receiver, heldReceiver) && look.Receiver.CanReceive(held))
            {
                label = Loc.Get("hint.putWhole");
                var into = look.Receiver;
                return () =>
                {
                    HeldWhole = null;
                    Put(into, held);
                };
            }
            // 든 용기 안의 것을 대상에 1개 넣는다 (봉지에서 바구니로, 주걱에서 보울로).
            if (heldContainer != null && heldContainer.Last != null && look.Receiver != null
                && !ReferenceEquals(look.Receiver, heldContainer) && look.Receiver.CanReceive(heldContainer.Last))
            {
                label = Loc.Get("hint.putKind", heldContainer.Last.Data.DisplayName);
                var receiver = look.Receiver;
                return () => Put(receiver, heldContainer.TakeOne(held));
            }
            // 대상에서 1개 꺼내 든 것에 담는다 (밥솥에서 주걱으로).
            if (heldReceiver != null && look.Source != null && !ReferenceEquals(look.Source, heldReceiver)
                && look.Source.CanTake(held) && HolderAccepts(heldReceiver, look.Source))
            {
                label = Loc.Get("hint.fillKind", look.Source.NextKind.DisplayName);
                var source = look.Source;
                return () => Put(heldReceiver, source.TakeOne(held));
            }
            // 완성 음식을 들고 비닐봉투 더미를 보면 한 장 꺼내 담고 그 봉투를 든다.
            if (look.Source is BagStack bags && TakeoutBag.TryGetMenu(held, out var bagged, out _, out _) && bags.CanBag(held))
            {
                label = Loc.Get("hint.fillKind", bagged.DisplayName);
                return () =>
                {
                    HeldWhole = null;
                    var filled = bags.TakeOne(null);
                    Put(filled.GetComponent<TakeoutBag>(), held);
                    HoldWhole(filled);
                };
            }
            // 놓여 있는 것을 든 것에 담는다 (완성 보울을 봉투에). 음식이 든 봉투로 배달 영수증을 누르면 봉투에 붙는다.
            if (heldReceiver != null && look.Item != null && look.Item != held && heldReceiver.CanReceive(look.Item))
            {
                var item = look.Item;
                label = item.TryGetComponent<BowlContainer>(out var bowl) ? Loc.Get("hint.fillKind", bowl.Menu.DisplayName)
                    : item.TryGetComponent<RiceBowl>(out var riceBowl) && riceBowl.Menu != null ? Loc.Get("hint.fillKind", riceBowl.Menu.DisplayName)
                    : item.TryGetComponent<DeliveryReceipt>(out _) ? Loc.Get("hint.attachReceipt")
                    : Loc.Get("hint.fillKind", item.Data.DisplayName);
                return () => Put(heldReceiver, item);
            }
            // 봉지, 바구니, 트레이는 넣을 곳이 없고 놓을 수 있는 면을 보면 오른쪽 클릭처럼 통째로 내려놓는다.
            var pack = IsPack(held);
            if (!pack && look.Source != null && look.Source.CanReturn(held))
            {
                label = Loc.Get("hint.return");
                var source = look.Source;
                return () =>
                {
                    HeldWhole = null;
                    PlaySet(held);
                    source.Return(held);
                };
            }
            if (!pack && look.Receiver != null && !ReferenceEquals(look.Receiver, heldReceiver) && look.Receiver.CanReceive(held))
            {
                label = ReceiveLabel(look.Receiver);
                var receiver = look.Receiver;
                return () =>
                {
                    HeldWhole = null;
                    Put(receiver, held);
                };
            }
            if (!look.CanPlace) return null;
            label = pack ? Loc.Get("hint.placeWhole") : Loc.Get("hint.place");
            placing = held;
            var pose = look.PlacePose;
            return () =>
            {
                HeldWhole = null;
                Place(held, pose);
            };
        }

        // 오른쪽 클릭. 봉지, 바구니, 밧드, 디스펜서를 통째로 들고 내려놓기, 전부 옮기기. 든 낱개를 대상에 넣거나 꺼낸 곳에 다시 넣기. 기계 투입구에서 다시 꺼내기.
        private Action PlanWhole(Look look, out string label)
        {
            label = "";
            if (HeldWhole == null && heldPieces.Count == 0)
            {
                // 디스펜서, 종이 박스, 주걱 홈은 기구 옮기기로 통째로 든다.
                if (look.Movable != null && look.Movable.IsPack)
                {
                    label = Loc.Get(IsHandDeco(look.Movable) ? "hint.pickUp" : "hint.pickUpWhole");
                    var movable = look.Movable;
                    return () => PickUp(movable);
                }
                // 하나만 드는 물건(식용유 통, 쓰레기, 제육볶음 팩)은 오른쪽 클릭으로도 든다.
                if (look.Item != null && look.Item.Single)
                {
                    label = Loc.Get("hint.pickUp");
                    var can = look.Item;
                    return () => HoldWhole(can);
                }
                // 기계 투입구에 넣은 것(슬라이서의 치킨)을 다시 꺼낸다.
                if (look.Receiver is IMachineInput machine && machine.CanUnload)
                {
                    label = Loc.Get("hint.takeOut");
                    return () =>
                    {
                        var unloaded = machine.Unload();
                        if (unloaded.IsPiece) AddPiece(unloaded, null);
                        else HoldWhole(unloaded);
                    };
                }
                // 겹친 보울 더미는 용기가 아니어도 통째로 든다.
                if (look.Item == null || !(IsPack(look.Item) || (look.Item.TryGetComponent<TrayNest>(out var nested) && nested.InStack))) return null;
                label = Loc.Get("hint.pickUpWhole");
                var item = look.Item;
                // 겹친 트레이 더미는 통째로 든다(맨 아래 트레이를 들면 위 트레이가 자식으로 함께 온다).
                // 맨 위 트레이에 음식이 담겼으면 그 트레이만 든다.
                if (item.TryGetComponent<TrayNest>(out var stack) && stack.InStack) item = stack.TopNest.IsEmpty ? stack.BottomItem : stack.TopItem;
                return () => HoldWhole(item);
            }

            if (heldPieces.Count > 0)
            {
                var last = heldPieces[heldPieces.Count - 1];
                var isOrigin = look.Source != null && ReferenceEquals(look.Source, pieceOrigin);
                if (look.Source != null && look.Source.CanReturn(last) && (isOrigin || look.Receiver == null || !look.Receiver.CanReceive(last)))
                {
                    label = isOrigin ? Loc.Get("hint.putBack") : Loc.Get("hint.put");
                    var source = look.Source;
                    return () =>
                    {
                        RemoveLastPiece();
                        PlaySet(last);
                        source.Return(last);
                    };
                }
                // 기계 투입구(슬라이서)는 왼쪽 클릭으로 하나, 오른쪽 클릭으로 손에 든 것을 들어가는 만큼 한꺼번에 넣는다.
                if (look.Receiver is IMachineInput machineIn && heldPieces.Count > 1 && machineIn.CanReceive(last))
                {
                    label = Loc.Get("hint.putMany");
                    return () =>
                    {
                        while (heldPieces.Count > 0 && machineIn.CanReceive(heldPieces[heldPieces.Count - 1]))
                        {
                            var next = heldPieces[heldPieces.Count - 1];
                            RemoveLastPiece();
                            Put(machineIn, next);
                        }
                    };
                }
                if (look.Receiver == null || look.Receiver is IMachineInput || !look.Receiver.CanReceive(last)) return null;
                label = ReceiveLabel(look.Receiver);
                var receiver = look.Receiver;
                return () =>
                {
                    RemoveLastPiece();
                    Put(receiver, last);
                };
            }

            var held = HeldWhole;
            if (HoldsPile(held)) return PlanLoadPile(look, held, out label) ?? PlanPlaceStack(look, held, out label);
            // 튀긴 치킨이 든 트레이나 바구니로 슬라이서를 보면 빈자리만큼 한꺼번에 넣는다.
            if (look.Receiver is IMachineInput feeder && held.TryGetComponent<PieceContainer>(out var feed) && feed.Last != null && feeder.CanReceive(feed.Last))
            {
                label = Loc.Get("hint.putMany");
                return () =>
                {
                    while (feed.Last != null && feeder.CanReceive(feed.Last)) Put(feeder, feed.TakeOne(held));
                };
            }
            // 밥이 든 주걱으로 내솥이나 뚜껑이 열린 밥솥을 보면 밥을 되돌린다.
            if (held.TryGetComponent<RicePaddle>(out var paddle) && paddle.HasRice)
            {
                var pot = look.Item != null ? look.Item.GetComponent<RicePot>() : null;
                if (pot == null && look.Receiver is RiceCooker cooker) pot = cooker.Pot;
                if (pot != null && paddle.CanReturn(pot))
                {
                    label = Loc.Get("hint.returnRice");
                    return WithSound(riceScoopSound, pot.transform, () => paddle.ReturnTo(pot));
                }
            }
            // 겹친 더미(보울, 뚜껑, 트레이)는 오른쪽 클릭으로 더미째 겹치거나 내려놓는다.
            if (IsTrayStack(held)) return PlanNest(look, held, out label) ?? PlanPlaceStack(look, held, out label);
            if (PlanNest(look, held, out label) is Action nestOne) return nestOne;
            if (!IsPack(held))
            {
                // 하나만 드는 물건(식용유 통, 쓰레기, 제육볶음 팩)은 오른쪽 클릭으로도 넣고 내려놓는다.
                if (!held.Single) return null;
                if (look.Receiver != null && look.Receiver.CanReceive(held))
                {
                    label = ReceiveLabel(look.Receiver);
                    var into = look.Receiver;
                    if (into is IMachineInput slotInput && slotInput.TryGetPreviewPose(held, out var slotPose)) PreviewAtSlot(held, slotPose);
                    return () =>
                    {
                        HeldWhole = null;
                        Put(into, held);
                    };
                }
                if (!look.CanPlace) return null;
                label = Loc.Get("hint.place");
                placing = held;
                var canPose = look.PlacePose;
                return () =>
                {
                    HeldWhole = null;
                    Place(held, canPose);
                };
            }
            var heldContainer = held.GetComponent<PieceContainer>();
            if (look.Receiver != null && !ReferenceEquals(look.Receiver, heldContainer) && look.Receiver.CanReceive(held))
            {
                label = look.Receiver is FryerSlot ? ReceiveLabel(look.Receiver) : Loc.Get("hint.putWhole");
                var receiver = look.Receiver;
                if (receiver is IMachineInput machine && machine.TryGetPreviewPose(held, out var slot)) PreviewAtSlot(held, slot);
                return () =>
                {
                    HeldWhole = null;
                    Put(receiver, held);
                };
            }
            if (look.Container != null && look.Container.CanPourFrom(heldContainer))
            {
                label = Loc.Get("hint.moveAll");
                var target = look.Container;
                return () =>
                {
                    PlaySet(heldContainer.Last);
                    target.PourFrom(heldContainer);
                    // 튀김 바구니는 옮긴 뒤 원래 튀김기 칸으로 돌아간다.
                    if (held.Home == null || !held.Home.CanReceive(held)) return;
                    HeldWhole = null;
                    Put(held.Home, held);
                };
            }
            if (!look.CanPlace) return null;
            label = Loc.Get("hint.placeWhole");
            placing = held;
            var pose = look.PlacePose;
            return () =>
            {
                HeldWhole = null;
                Place(held, pose);
            };
        }

        // 겹친 더미(보울, 뚜껑, 트레이)를 들고 왼쪽 클릭하면 맨 위 하나만 낱개처럼 내려놓거나, 다른 더미에 겹치거나, 보울에 덮거나, 홈과 슬라이서에 끼운다. 더미째는 오른쪽 클릭이다.
        private Action PlanStackOne(Look look, Item held, out string label)
        {
            label = "";
            var one = held.GetComponent<TrayNest>().TopItem;
            var oneNest = one.GetComponent<TrayNest>();
            if (look.Nest != null && look.Nest.CanNestOne(oneNest))
            {
                label = Loc.Get("hint.nest");
                var nest = look.Nest;
                PreviewAtSlot(one, nest.NestPose());
                return () =>
                {
                    PlaySet(one);
                    nest.Nest(oneNest);
                };
            }
            if (look.Receiver is RiceBowl lidBowl && lidBowl.CanReceive(one))
            {
                label = Loc.Get("hint.closeLid");
                return () => Put(lidBowl, one);
            }
            if (look.Receiver is SquareLunchbox lidLunchbox && lidLunchbox.CanReceive(one))
            {
                label = Loc.Get("hint.closeLid");
                return () => Put(lidLunchbox, one);
            }
            // 작업대 홈, 슬라이서 받침판, 워머 칸에는 맨 위 하나만 빼서 끼운다.
            if (look.Receiver is IMachineInput machine && machine.CanReceive(one))
            {
                label = Loc.Get("hint.put");
                if (machine.TryGetPreviewPose(one, out var slot)) PreviewAtSlot(one, slot);
                return () => Put(machine, one);
            }
            if (!look.CanPlace) return null;
            label = Loc.Get("hint.place");
            placing = one;
            var pose = look.PlacePose;
            return () => Place(one, pose);
        }

        // 빈 트레이를 들고 빈 트레이(더미)를 보면 안에 겹쳐 넣는다. 하나면 왼쪽 클릭과 오른쪽 클릭이 같고, 더미는 오른쪽 클릭으로 더미째 겹친다.
        private Action PlanNest(Look look, Item held, out string label)
        {
            label = "";
            if (look.Nest == null || !held.TryGetComponent<TrayNest>(out var mine)) return null;
            var nest = look.Nest;
            var room = nest.RoomFor(mine);
            if (room <= 0) return null;
            var all = room == mine.Count;
            label = !all ? Loc.Get("hint.nestSome", room) : Loc.Get(mine.HasUpper ? "hint.nestWhole" : "hint.nest");
            // 왼쪽 클릭이 하나를 겹치는 미리보기를 이미 띄웠으면 그것을 둔다.
            if (!slotPreview) PreviewAtSlot(held, nest.NestPose());
            return () =>
            {
                // 다 들어가지 않으면 남은 자리만큼만 옮기고 나머지는 계속 든다.
                if (all) HeldWhole = null;
                PlaySet(held);
                nest.NestFrom(mine, room);
            };
        }

        // 든 것이 겹친 트레이 더미인지. 더미째로는 다른 더미에 겹치거나 면에 내려놓기만 하고, 워머 칸, 슬라이서, 홈에는 하나씩 빼서 넣는다.
        private static bool IsTrayStack(Item held) => held.TryGetComponent<TrayNest>(out var nest) && nest.HasUpper;

        // 쌓아 든 단체 도시락 박스는 봉고에 한꺼번에 싣는다.
        private Action PlanLoadPile(Look look, Item held, out string label)
        {
            label = "";
            if (!(look.Receiver is ShopVan || look.Receiver is VanCargo) || !look.Receiver.CanReceive(held)) return null;
            label = ReceiveLabel(look.Receiver);
            var into = look.Receiver;
            if (into is IMachineInput slotInput && slotInput.TryGetPreviewPose(held, out var slotPose)) PreviewAtSlot(held, slotPose);
            return () =>
            {
                HeldWhole = null;
                Put(into, held);
            };
        }

        private Action PlanPlaceStack(Look look, Item held, out string label)
        {
            label = "";
            if (!look.CanPlace) return null;
            label = Loc.Get("hint.placeWhole");
            // 왼쪽 클릭이 맨 위 하나를 놓는 실루엣을 띄웠으면 그것을 둔다.
            if (placing == null) placing = held;
            var pose = look.PlacePose;
            return () =>
            {
                HeldWhole = null;
                Place(held, pose);
            };
        }

        // 넣기 전에 칸 자리에 반투명 미리보기를 띄운다.
        private void PreviewAtSlot(Item held, Pose pose)
        {
            placing = held;
            slotPreview = true;
            slotPose = pose;
        }

        // 대상에 넣는 동작의 안내 문구. 손님에게는 건네고 차에는 싣는다.
        private static string ReceiveLabel(IItemReceiver receiver) =>
            receiver is Customer || receiver is OrderCustomer ? Loc.Get("hint.give") : receiver is FryerSlot ? Loc.Get("hint.hangBasket") : Loc.Get(receiver is ShopVan || receiver is VanCargo ? "hint.load" : "hint.put");

        // 하나씩 꺼낼 수 있는 용기(봉지, 바구니, 트레이)인지.
        // 왼쪽과 오른쪽 클릭 어느 쪽으로든 들고 놓는 장식(트로피). 택배 상자는 왼쪽 클릭으로 여닫거나 꺼내므로 뺀다.
        private static bool IsHandDeco(Movable movable) => movable.IsPack && movable.PlaceWithHand && !movable.TryGetComponent<CardboardBox>(out _);

        private static bool IsPack(Item item) => item.TryGetComponent<PieceContainer>(out var container) && container.TakeByHand;

        // 든 것이 대상에서 나올 다음 것을 받을 수 있는지.
        private static bool HolderAccepts(IItemReceiver holder, IPieceSource source)
        {
            if (source is PieceContainer pc) return pc.Last != null && holder.CanReceive(pc.Last);
            var kind = source.NextKind;
            return holder switch
            {
                PieceContainer c => c.AcceptsKind(kind),
                BagContainer bag => bag.AcceptsKind(kind),
                BowlContainer bowl => bowl.AcceptsKind(kind),
                _ => false,
            };
        }

        // 빈손에 물건을 통째로 들린다(배달할 건물에 들고 들어가는 봉투).
        public void Take(Item item)
        {
            if (item != null) HoldWhole(item);
        }

        // 튜토리얼을 건너뛸 때 하던 일을 그만두고 빈손으로 만든다. 들고 있던 물건을 돌려주므로 부른 쪽이 제자리에 놓는다. 가구는 들기 전 자리로 돌아간다.
        public List<Item> EmptyHands()
        {
            if (pouringInto != null) CancelPour();
            InteriorMode = false;
            wellMode = false;
            controller.LookLocked = false;
            if (carrier.IsCarrying) carrier.Cancel();
            var held = new List<Item>(heldPieces);
            if (HeldWhole != null) held.Add(HeldWhole);
            heldPieces.Clear();
            pieceOrigin = null;
            HeldWhole = null;
            return held;
        }

        // 통째로 든 물건을 그 자리에 내려놓는다. 든 것이 없으면 아무 일도 없다.
        public void PutDown(Pose pose)
        {
            if (HeldWhole == null) return;
            var item = HeldWhole;
            HeldWhole = null;
            Place(item, pose);
        }

        // 내려놓고, 넣고, 겹칠 때 그 물건의 소리를 낸다. 한 번에 여러 개를 넣어도 한 프레임에 한 번만 난다.
        private void Place(Item item, Pose pose)
        {
            item.PlaceAt(pose);
            PlaySet(item);
        }

        private void Put(IItemReceiver receiver, Item item)
        {
            // 완성 음식을 비닐봉투에 담을 때는 음식 용기 대신 봉투 소리를 낸다.
            PlaySet(receiver is TakeoutBag bag && TakeoutBag.TryGetMenu(item, out _, out _, out _) ? bag.GetComponent<Item>() : item);
            receiver.Receive(item);
        }

        private void PlaySet(Item item)
        {
            if (item != null) PlayOnce(item.Data.PlaceSound, item.transform.position);
        }

        private void PlayOnce(SoundData sound, Vector3 position)
        {
            if (sound == null || soundFrame == Time.frameCount) return;
            soundFrame = Time.frameCount;
            sound.Play(position);
        }

        private Action WithSound(SoundData sound, Transform at, Action action) => () =>
        {
            PlayOnce(sound, at.position);
            action();
        };

        private void HoldWhole(Item item)
        {
            HeldWhole = item;
            PlayOnce(item.Data.PickSound, item.transform.position);
            item.Hold(holdPoint);
        }

        // 저장할 때 들고 있던 것을 다시 들린다. 낱개면 여러 번 부른다.
        public void RestoreHeld(Item item)
        {
            if (item.IsPiece) AddPiece(item, null);
            else HoldWhole(item);
        }

        private void AddPiece(Item item, IPieceSource origin)
        {
            if (item == null) return;
            pieceOrigin = origin;
            heldPieces.Add(item);
            PlayOnce(item.Data.PickSound, item.transform.position);
            item.Hold(holdPoint);
            LayoutPieces();
        }

        private void RemoveLastPiece()
        {
            heldPieces.RemoveAt(heldPieces.Count - 1);
            if (heldPieces.Count == 0) pieceOrigin = null;
            LayoutPieces();
        }

        // 손에 든 낱개를 화면 오른쪽 아래에 보여 준다. 두툼한 것은 2개를 나란히, 3번째를 그 위에 얹어 한 손에 모아 쥔다.
        // 납작한 것(치킨마요 소스)은 옆이 아니라 얇은 쪽(뒤나 위)으로 카드처럼 겹치고, 조금씩 비껴 뒤의 것도 보이게 한다.
        private void LayoutPieces()
        {
            if (heldPieces.Count == 0) return;
            foreach (var piece in heldPieces) piece.transform.localRotation = piece.HoldRotation;
            var size = HeldSize(heldPieces[0]);
            var step = Vector3.zero;
            if (size.z <= Mathf.Min(size.x, size.y) * flatRatio)
                step = new Vector3(pieceFanShift.x, pieceFanShift.y, size.z + pieceGap);
            else if (size.y <= Mathf.Min(size.x, size.z) * flatRatio)
                step = new Vector3(pieceFanShift.x, size.y + pieceGap, -pieceFanShift.y);
            if (step == Vector3.zero && heldPieces.Count > 1)
            {
                var close = size * (1f - pieceHeapSink);
                for (var i = 0; i < heldPieces.Count; i++)
                {
                    var layer = i / 3;
                    var spot = i % 3 == 0 ? Vector3.zero : i % 3 == 1 ? new Vector3(-close.x, 0f, size.z * 0.1f) : new Vector3(-close.x * 0.5f, close.y, 0f);
                    heldPieces[i].transform.localPosition = spot + Vector3.up * (close.y * 2f * layer);
                    heldPieces[i].transform.localRotation = Quaternion.Euler(pieceHeapTurns[i % pieceHeapTurns.Length]) * heldPieces[i].HoldRotation;
                }
                return;
            }
            for (var i = 0; i < heldPieces.Count; i++)
                heldPieces[i].transform.localPosition = step * i;
        }

        // 든 자세(손 기준 회전과 배율)에서 낱개 충돌 상자가 차지하는 크기.
        private static Vector3 HeldSize(Item piece)
        {
            var box = piece.LocalBox;
            var t = piece.transform;
            var min = Vector3.positiveInfinity;
            var max = Vector3.negativeInfinity;
            for (var c = 0; c < 8; c++)
            {
                var corner = box.center + Vector3.Scale(box.extents, new Vector3((c & 1) == 0 ? -1 : 1, (c & 2) == 0 ? -1 : 1, (c & 4) == 0 ? -1 : 1));
                var p = t.localRotation * Vector3.Scale(t.localScale, corner);
                min = Vector3.Min(min, p);
                max = Vector3.Max(max, p);
            }
            return max - min;
        }
    }
}
