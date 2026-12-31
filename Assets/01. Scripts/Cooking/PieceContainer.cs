// 봉지, 튀김 바구니, 워머 트레이, 주걱처럼 한 종류의 낱개를 정해진 양까지 담는 컴포넌트
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Placement;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class PieceContainer : MonoBehaviour, IItemReceiver, IPieceSource
    {
        [SerializeField] private ItemData fixedKind;
        [SerializeField] private int capacity;
        [Tooltip("종류마다 최대량과 쌓는 방식을 따로 정한다. 목록에 없거나 0인 값은 아래 용기 값을 따른다 (공용 트레이에 지단 20인분).")]
        [SerializeField] private List<KindLayout> kindLayouts = new List<KindLayout>();
        [SerializeField] private bool acceptsPieces = true;
        [SerializeField] private bool goodOnly;
        [Tooltip("튀김 바구니와 워머 트레이처럼 조리하는 재료만 받는다.")]
        [SerializeField] private bool cookableOnly;
        [Tooltip("얼어붙은 음식을 받지 않는다 (튀김 바구니). 워머 칸에 든 동안에는 이 값과 상관없이 받지 않는다.")]
        [SerializeField] private bool rejectFrozen;
        [Tooltip("비어 있지 않으면 이 종류만 받는다 (반찬 트레이에 기본 반찬 4종).")]
        [SerializeField] private List<ItemData> onlyKinds = new List<ItemData>();
        [Tooltip("이 종류는 받지 않는다 (공용 트레이에 기본 반찬. 반찬은 반찬 트레이에만 담는다).")]
        [SerializeField] private List<ItemData> refuseKinds = new List<ItemData>();
        [Tooltip("켜져 있으면 안에 든 재료는 냉장고 밖에서도 상하지 않는다 (햄 캔). 꺼내면 냉장 보관해야 한다.")]
        [SerializeField] private bool keepsFresh;
        [SerializeField] private bool hidePieces;
        [Tooltip("켜져 있으면 내용물 줄에 개수를 \"7/10\"처럼 그 종류의 최대량과 함께 보인다 (트레이, 튀김 바구니). 꺼져 있으면 \"x10\"이다 (봉지).")]
        [SerializeField] private bool showCapacity;
        [Tooltip("켜져 있으면 왼쪽 클릭으로 1개씩 꺼내고 오른쪽 클릭으로 통째로 든다 (봉지, 바구니, 트레이). 꺼져 있으면 왼쪽 클릭으로 든다 (주걱).")]
        [SerializeField] private bool takeByHand = true;
        [SerializeField] private int columns = 4;
        [SerializeField] private float spacing = 0.07f;
        [SerializeField] private float baseHeight = 0.04f;
        [Tooltip("0이면 앞뒤(z) 간격도 spacing과 같다.")]
        [SerializeField] private float rowSpacing;
        [Tooltip("0이면 한 층에 모두 깐다. 0보다 크면 한 층에 이 개수씩 깔고 위로 쌓는다 (가라아게 봉지 2층).")]
        [SerializeField] private int perLayer;
        [SerializeField] private float layerHeight = 0.04f;
        [Header("고루 펴 담기. 0이 아니면 격자 대신 이 넓이 전체에 고루 편다")]
        [Tooltip("낱개를 펼 바닥 넓이(m, x는 좌우, y는 앞뒤). 용기 벽 안쪽 크기를 넣는다. 칸 번호마다 앞 칸들의 빈틈을 메우는 자리를 받되, 낱개를 돌린 모양 전체가 이 넓이 안에 들어오게 놓는다. 한 층(perLayer) 개수마다 layerHeight만큼 조금씩 높아진다 (공용 트레이).")]
        [SerializeField] private Vector2 spreadArea;
        [Tooltip("0이면 넓이 안에서 고르게 자리를 고른다. 1에 가까울수록 가장자리 쪽 자리를 더 많이 골라 가운데에 몰리지 않는다(치킨마요 소스 봉투).")]
        [Range(0f, 0.9f)]
        [SerializeField] private float edgeBias;
        [Header("쏟아 담기. 종류별 pour가 켜진 낱개(공용 트레이의 튀김)")]
        [Tooltip("낱개마다 고르는 후보 자리 수. 그중 가장 낮게 놓이는 자리(같으면 다른 낱개와 가장 먼 자리)에 놓아 바닥부터 고르게 채운다.")]
        [SerializeField] private int pourCandidates = 16;
        [Tooltip("아래 낱개에 걸쳐 얹힐 때 경사를 따라 기우는 최대 각도(도). 여기에 tilt만큼 무작위로 더 흔든다.")]
        [SerializeField] private float pourTilt = 22f;
        [Tooltip("아래 낱개 위에 얹힐 때 그 두께의 이 비율만큼 틈에 파묻힌다. 0이면 윗면에 그대로 올라앉아 높이 쌓인다.")]
        [Range(0f, 0.9f)]
        [SerializeField] private float pourNest = 0.4f;
        [Header("흩어 담기. 모두 0이면 격자에 반듯하게 놓는다")]
        [Tooltip("격자 자리에서 좌우, 앞뒤로 흩트리는 최대 거리(m).")]
        [SerializeField] private float scatter;
        [Tooltip("위아래로 흩트리는 최대 거리(m).")]
        [SerializeField] private float scatterHeight;
        [Tooltip("켜져 있으면 낱개마다 방향을 무작위로 돌린다.")]
        [SerializeField] private bool randomYaw;
        [Tooltip("randomYaw가 꺼져 있을 때 낱개마다 방향을 이 각도(도) 안에서만 조금씩 돌린다. 긴 낱개가 봉지 밖으로 나가지 않게 한다.")]
        [SerializeField] private float yawJitter;
        [Tooltip("꺼낸 낱개를 용기에 흩어진 방향이 아니라 용기와 같은 방향으로 바로 세워 준다(소스 봉지). 내려놓는 방향도 이 방향이 된다.")]
        [SerializeField] private bool alignOnTake;
        [Tooltip("낱개를 기울이는 최대 각도(도).")]
        [SerializeField] private float tilt;
        [Tooltip("이 용기 안에서만 낱개를 이 배율로 보인다. 꺼내면 원래 크기로 돌아온다 (봉지 안에서 조금 작게).")]
        [SerializeField] private float pieceScale = 1f;
        [Tooltip("씬에서 미리 넣어 둔 낱개. 시작할 때 이것들을 담는다. 있으면 fillPiece로 채우지 않는다.")]
        [SerializeField] private List<Item> startPieces = new List<Item>();
        [Tooltip("0보다 크면 startPieces를 이 시간(초)만큼 튀긴 채로 담는다. 시험하면서 매번 튀기지 않도록 워머에 둔 잘 튀긴 가라아게에 쓴다.")]
        [SerializeField] private float startCookSeconds;
        [Tooltip("택배로 오는 봉지만. 시작할 때 이 프리팹으로 fixedKind를 1봉지 개수만큼 채운다.")]
        [SerializeField] private Item fillPiece;
        [Tooltip("다 비면 이 물건으로 바뀐다 (가라아게 봉지가 쪼그라든 빈 봉지 쓰레기로). 비워 두면 그대로 남는다.")]
        [SerializeField] private Item emptyResult;

        private readonly List<Item> pieces = new List<Item>();
        private bool keepWarm;
        // 흩트리는 값은 칸 번호로 정해진다. 꺼내고 넣어도 남은 낱개는 제자리에 있다.
        private int scatterSeed;

        // 있으면 그 종류(썬 치킨)를 낱개 조각 더미로 보인다 (공용 밧드).
        private PiecePile pile;
        // 있으면 낱개 대신 남은 양만큼 오르내리는 덩어리 하나로 보인다 (반찬 트레이).
        private PieceFill fill;

        private void Awake()
        {
            scatterSeed = Random.Range(0, int.MaxValue / 2);
            pile = GetComponent<PiecePile>();
            fill = GetComponent<PieceFill>();
        }

        public IReadOnlyList<Item> Pieces => pieces;
        public bool TakeByHand => takeByHand;
        public bool KeepsFresh => keepsFresh;
        public int Count => pieces.Count;
        public Item Last => pieces.Count > 0 ? pieces[pieces.Count - 1] : null;
        // 고정 종류가 없으면 처음 들어온 낱개의 종류를 따른다.
        public ItemData Kind => fixedKind != null ? fixedKind : Last != null ? Last.Data : null;
        // capacity가 0이면 담긴 종류의 1봉지 개수가 최대량이다.
        public int Capacity => Kind != null ? CapacityFor(Kind) : capacity;

        // 종류별 값이 있으면 그 값, 없으면 용기 값.
        private float LayerHeightFor(ItemData kind)
        {
            foreach (var entry in kindLayouts)
                if (entry.kind == kind && entry.layerHeight > 0f) return entry.layerHeight;
            return layerHeight;
        }

        // 종류별로 격자에 반듯이 담는 값. 없으면 null이다 (공용 트레이에 치킨마요 소스).
        private KindLayout? GridFor(ItemData kind)
        {
            foreach (var entry in kindLayouts)
                if (entry.kind == kind && entry.grid) return entry;
            return null;
        }

        // 종류별로 쏟아 담는지(공용 트레이의 가라아게, 돈까스, 함박).
        private bool PoursFor(ItemData kind)
        {
            foreach (var entry in kindLayouts)
                if (entry.kind == kind) return entry.pour;
            return false;
        }

        private int PerLayerFor(ItemData kind)
        {
            foreach (var entry in kindLayouts)
                if (entry.kind == kind && entry.perLayer > 0) return entry.perLayer;
            return perLayer;
        }

        // 종류별 최대량이 있으면 그 값, 없으면 capacity, capacity가 0이면 그 종류의 1봉지 개수.
        private int CapacityFor(ItemData kind)
        {
            foreach (var entry in kindLayouts)
                if (entry.kind == kind && entry.capacity > 0) return entry.capacity;
            return capacity > 0 ? capacity : kind.PerBag;
        }

        public ItemData NextKind => Last != null ? Last.Data : null;

        private void Start()
        {
            foreach (var piece in startPieces)
            {
                if (piece == null) continue;
                if (startCookSeconds > 0f) piece.Cook(startCookSeconds);
                Receive(piece);
            }
            if (fillPiece == null || fixedKind == null || pieces.Count > 0) return;
            for (var i = 0; i < fixedKind.PerBag; i++)
            {
                var piece = Instantiate(fillPiece);
                piece.Init(fixedKind);
                Receive(piece);
            }
        }

        public bool AcceptsKind(ItemData kind)
        {
            if (!acceptsPieces || kind == null) return false;
            // 다른 트레이가 겹쳐 들어간 트레이에는 담지 않는다.
            if (TryGetComponent<TrayNest>(out var nest) && nest.HasUpper) return false;
            if (cookableOnly && kind.CookProfile == null) return false;
            if (!KindAllowed(kind)) return false;
            if (Kind != null && Kind != kind) return false;
            return pieces.Count < CapacityFor(kind);
        }

        private bool KindAllowed(ItemData kind) =>
            (onlyKinds.Count == 0 || onlyKinds.Contains(kind)) && !refuseKinds.Contains(kind);

        public bool CanReceive(Item item) =>
            item.IsPiece && AcceptsKind(item.Data) && (!goodOnly || item.Doneness == Doneness.Good)
            && !(item.Frozen && (rejectFrozen || keepWarm))
            && !(keepWarm && item.IsCookable && item.Doneness != Doneness.Good);

        // 얼어붙은 것이 하나라도 들었는지. 튀김기에 내리거나 워머에 넣을 수 없다.
        public bool HasFrozen => pieces.Exists(p => p.Frozen);
        // 조리하는 것은 모두 잘 익었는지. 워머에는 잘 익은 것만 넣는다.
        public bool AllGood => pieces.TrueForAll(p => !p.IsCookable || p.Doneness == Doneness.Good);

        public void Receive(Item item)
        {
            pieces.Add(item);
            item.KeepWarm = keepWarm;
            // 봉지 안에서는 숨기고, 다른 용기로 옮겨지면 다시 보이게 한다.
            if (hidePieces) item.HideAll();
            else item.ShowAll();
            ShareHeat();
            Layout();
        }

        // 조각 더미로 보이는 것(썬 치킨)은 한 트레이 안에서 온도가 모두 같다. 가장 따뜻한 것에 맞춘다. 이미 얼어붙은 것은 되살아나지 않는다.
        private void ShareHeat()
        {
            if (pile == null || !pile.Handles(Kind)) return;
            Item hottest = null;
            foreach (var p in pieces)
                if (!p.Frozen && (hottest == null || p.HotterThan(hottest))) hottest = p;
            if (hottest == null) return;
            foreach (var p in pieces)
                if (!p.Frozen) p.MatchHeat(hottest);
        }

        // 맨손이나 다른 물건을 들고 하나씩 꺼낼 수 있는 용기만 꺼내 준다. 주걱은 꺼내지 않고 담아 옮긴다. 위에 다른 팩이 쌓인 팩에서는 꺼내지 않는다(다 비어 없어지면 위 팩이 공중에 남는다).
        public bool CanTake(Item tool) => takeByHand && pieces.Count > 0 && !(TryGetComponent<StackTop>(out var stack) && stack.Loaded);

        // 꺼냈던 낱개를 같은 종류 용기에 다시 넣는다. 봉지처럼 평소에 받지 않는 용기도 되돌리기는 받는다.
        public bool CanReturn(Item item) =>
            takeByHand && !(TryGetComponent<TrayNest>(out var nest) && nest.HasUpper) && item.IsPiece && KindAllowed(item.Data) && (Kind == null || Kind == item.Data) && pieces.Count < CapacityFor(item.Data);

        public void Return(Item item) => Receive(item);

        public Item TakeOne(Item tool)
        {
            var item = Last;
            if (item == null) return null;
            pieces.RemoveAt(pieces.Count - 1);
            item.KeepWarm = false;
            item.transform.localScale = Vector3.one;
            item.ShowAll();
            if (alignOnTake) item.transform.rotation = transform.rotation;
            // 다 비어 없어지는 봉지에 붙어 있으면 꺼낸 낱개까지 함께 꺼져, 익는 색과 온도가 멈춘다.
            item.transform.SetParent(null, true);
            RefreshPile();
            ReplaceIfEmpty();
            return item;
        }

        // 다 비면 다른 물건(빈 봉지)으로 바뀌는 봉지다. 다음 날 폐기할 때 봉지째 없앤다.
        public bool IsBag => emptyResult != null;

        // 조건에 맞는 낱개를 없앤다 (다음 날 트레이에 남은 튀김). 용기는 그대로 남는다.
        public void RemoveWhere(System.Predicate<Item> match)
        {
            for (var i = pieces.Count - 1; i >= 0; i--)
            {
                if (!match(pieces[i])) continue;
                Destroy(pieces[i].gameObject);
                pieces.RemoveAt(i);
            }
            Layout();
        }

        // 다 비었고 바뀔 물건이 정해져 있으면 그 물건으로 바뀐다.
        private void ReplaceIfEmpty()
        {
            if (emptyResult == null || pieces.Count > 0) return;
            GetComponent<Item>().ReplaceWith(emptyResult);
        }

        // 다른 용기에서 받을 수 있는 낱개를 전부 옮겨 온다 (바구니에서 워머 트레이로).
        public bool CanPourFrom(PieceContainer other) =>
            other != this && other.pieces.Exists(CanReceive);

        public void PourFrom(PieceContainer other)
        {
            for (var i = 0; i < other.pieces.Count;)
            {
                var item = other.pieces[i];
                if (!CanReceive(item))
                {
                    i++;
                    continue;
                }
                other.pieces.RemoveAt(i);
                other.Layout();
                Receive(item);
            }
            other.ReplaceIfEmpty();
        }

        public void SetKeepWarm(bool value)
        {
            keepWarm = value;
            foreach (var item in pieces) item.KeepWarm = value;
        }

        public void Warm(float amount)
        {
            foreach (var item in pieces) item.Warm(amount);
        }

        public void Cook(float deltaTime)
        {
            foreach (var item in pieces) item.Cook(deltaTime);
        }

        // 담긴 것을 종류별로 묶어 설명 줄로 넣고, 냉장 보관할 것이 있으면 눈송이를 켠다.
        // withState면 가장 차가운 것의 온도를 체온계로, 익힘을 메모로 넣는다.
        public void DescribeContents(InfoSheet sheet, bool withState)
        {
            if (pieces.Count == 0)
            {
                sheet.Note = Loc.Get("common.empty");
                return;
            }
            var kinds = new List<ItemData>();
            var counts = new List<int>();
            foreach (var p in pieces)
            {
                // 익히기 시작한 것은 냉장 보관할 날재료가 아니다.
                if (p.KeepsInFridge) sheet.Cold = true;
                var i = kinds.IndexOf(p.Data);
                if (i < 0)
                {
                    kinds.Add(p.Data);
                    counts.Add(1);
                }
                else counts[i]++;
            }
            for (var i = 0; i < kinds.Count; i++)
            {
                sheet.AddRow(kinds[i].Icon, kinds[i].DisplayName, showCapacity ? $"{counts[i]}/{CapacityFor(kinds[i])}" : $"x{counts[i]}");
            }
            // 뜯기 전 통조림(햄 캔)은 익히거나 데우는 것이 아니라서 내용물 이름만 보인다.
            if (!withState || keepsFresh) return;

            Item coldest = null;
            var same = true;
            foreach (var p in pieces)
            {
                if (p.Data.UsesTemperature && (coldest == null || p.Temperature < coldest.Temperature)) coldest = p;
                if (p.Doneness != pieces[0].Doneness) same = false;
            }
            if (coldest != null) sheet.SetThermometer(coldest.Temperature, coldest.Frozen);
            if (Last.IsCookable) sheet.Note = same ? Item.DonenessLabel(pieces[0].Doneness) : Loc.Get("doneness.mixed");
        }

        // 익히기 시작한 것 중 가장 차가운 것의 온도를 체온계로 보인다(올려 둔 튀김기 바구니). 없으면 보이지 않는다.
        public void DescribeHeat(InfoSheet sheet)
        {
            Item coldest = null;
            foreach (var p in pieces)
                if (p.CookSeconds > 0f && p.Data.UsesTemperature && (coldest == null || p.Temperature < coldest.Temperature)) coldest = p;
            if (coldest != null) sheet.SetThermometer(coldest.Temperature, coldest.Frozen);
        }

        private void Layout()
        {
            if (spreadArea != Vector2.zero && PoursFor(Kind))
            {
                LayoutPour();
                RefreshPile();
                return;
            }
            // 층을 나누면 한 층의 칸 배치는 개수와 상관없이 고정이다. 꺼내도 남은 것이 제자리에 있다.
            var kindPerLayer = PerLayerFor(Kind);
            var layerSize = kindPerLayer > 0 ? kindPerLayer : Mathf.Max(1, pieces.Count);
            // 격자 종류는 흩트리거나 펴지 않고 종류별 줄 수와 간격으로 칸마다 반듯이 쌓는다.
            var grid = GridFor(Kind);
            var cols = grid.HasValue && grid.Value.columns > 0 ? grid.Value.columns : columns;
            var xStep = grid.HasValue ? grid.Value.spacing.x : spacing;
            var rows = Mathf.Max(1, Mathf.CeilToInt(layerSize / (float)cols));
            var zStep = grid.HasValue ? grid.Value.spacing.y : rowSpacing > 0f ? rowSpacing : spacing;
            for (var i = 0; i < pieces.Count; i++)
            {
                var layer = i / layerSize;
                var j = i % layerSize;
                var x = (j % cols - (cols - 1) / 2f) * xStep;
                var z = (j / cols - (rows - 1) / 2f) * zStep;
                var position = new Vector3(x, baseHeight + layer * LayerHeightFor(Kind), z);
                var rotation = Quaternion.identity;
                if (!grid.HasValue && (scatter > 0f || scatterHeight > 0f || randomYaw || yawJitter > 0f || tilt > 0f))
                {
                    var rng = new System.Random(scatterSeed + i * 7919);
                    position += new Vector3(Spread(rng, scatter), Mathf.Abs(Spread(rng, scatterHeight)), Spread(rng, scatter));
                    var yaw = randomYaw ? (float)rng.NextDouble() * 360f : Spread(rng, yawJitter);
                    rotation = Quaternion.Euler(Spread(rng, tilt), yaw, Spread(rng, tilt));
                }
                if (spreadArea != Vector2.zero && !grid.HasValue) position = SpreadPosition(i, layerSize, pieces[i], rotation, position - new Vector3(x, baseHeight + layer * LayerHeightFor(Kind), z));
                pieces[i].PutInto(transform, position);
                var t = pieces[i].transform;
                t.localRotation = rotation;
                t.localScale = Vector3.one * pieceScale;
            }
            RefreshPile();
        }

        // 쏟아 부은 것처럼 담는다. 낱개마다 방향을 무작위로 돌리고, 후보 자리 중 앞서 놓인 낱개 위로 가장 낮게 얹히는 곳에 놓는다.
        // 그래서 바닥 넓이를 먼저 고루 채운 뒤에야 위로 쌓인다. 걸쳐 얹힌 낱개는 아래 낱개가 만든 경사를 따라 기운다.
        // 칸 번호와 용기 시드로만 정해져 맨 위를 꺼내도 남은 것은 제자리다. 물리는 쓰지 않는다.
        private void LayoutPour()
        {
            poured.Clear();
            for (var i = 0; i < pieces.Count; i++)
            {
                var piece = pieces[i];
                var rng = new System.Random(scatterSeed + i * 7919);
                var flat = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f);
                Footprint(piece, flat, out var min, out var max);
                Heights(piece, flat, out var bottom, out var top);
                var radius = Mathf.Max(0.005f, (max.x - min.x + max.y - min.y) * 0.25f);
                // 모델 기준점이 가운데가 아닐 수 있어 높이는 메시 가운데에서 잰다.
                var middle = (min + max) * 0.5f;
                var spot = Vector2.zero;
                var bestHeight = float.MaxValue;
                var bestGap = -1f;
                for (var c = 0; c < Mathf.Max(1, pourCandidates); c++)
                {
                    var x = Within((float)rng.NextDouble(), 0f, -spreadArea.x * 0.5f - min.x, spreadArea.x * 0.5f - max.x);
                    var z = Within((float)rng.NextDouble(), 0f, -spreadArea.y * 0.5f - min.y, spreadArea.y * 0.5f - max.y);
                    var at = new Vector2(x, z);
                    // 1mm 단위로 같은 높이면 다른 낱개와 가장 먼 자리를 고른다.
                    var height = Mathf.Round(SupportAt(at + middle, radius) * 1000f) / 1000f;
                    var gap = NearestGap(at + middle);
                    if (height > bestHeight || (height == bestHeight && gap <= bestGap)) continue;
                    spot = at;
                    bestHeight = height;
                    bestGap = gap;
                }
                // 아래가 만든 경사. 좌우, 앞뒤 가장자리 밑 높이 차이로 기울인다.
                var edge = radius * 0.7f;
                var center = spot + middle;
                var slopeX = (SupportAt(center + new Vector2(edge, 0f), radius * 0.4f) - SupportAt(center - new Vector2(edge, 0f), radius * 0.4f)) / (2f * edge);
                var slopeZ = (SupportAt(center + new Vector2(0f, edge), radius * 0.4f) - SupportAt(center - new Vector2(0f, edge), radius * 0.4f)) / (2f * edge);
                var pitch = Mathf.Clamp(-Mathf.Atan(slopeZ) * Mathf.Rad2Deg, -pourTilt, pourTilt) + Spread(rng, tilt);
                var roll = Mathf.Clamp(Mathf.Atan(slopeX) * Mathf.Rad2Deg, -pourTilt, pourTilt) + Spread(rng, tilt);
                var rotation = Quaternion.Euler(pitch, 0f, roll) * flat;
                Heights(piece, rotation, out var tiltedBottom, out _);
                var support = SupportAt(center, radius);
                piece.PutInto(transform, new Vector3(spot.x, baseHeight + support - tiltedBottom, spot.y));
                var t = piece.transform;
                t.localRotation = rotation;
                t.localScale = Vector3.one * pieceScale;
                poured.Add(new PouredPiece { Center = center, Radius = radius, Bottom = support, Top = support + (top - bottom) });
            }
        }

        // 쏟아 담은 낱개 하나의 바닥 위 자리, 반지름, 밑과 윗면 높이(baseHeight 기준).
        private struct PouredPiece
        {
            public Vector2 Center;
            public float Radius;
            public float Bottom;
            public float Top;
        }

        private readonly List<PouredPiece> poured = new List<PouredPiece>();

        // at 자리에 반지름 radius인 낱개를 놓으면 얹히는 높이. 겹치는 낱개 가운데에 가까울수록 그 윗면(pourNest만큼 파묻힌)에, 가장자리일수록 그 밑면 쪽에 얹힌다.
        private float SupportAt(Vector2 at, float radius)
        {
            var height = 0f;
            foreach (var p in poured)
            {
                var reach = radius + p.Radius;
                var d = Vector2.Distance(at, p.Center);
                if (d >= reach) continue;
                height = Mathf.Max(height, Mathf.Lerp(p.Top - (p.Top - p.Bottom) * pourNest, p.Bottom, d / reach));
            }
            return height;
        }

        // 가장 가까운 낱개 가운데까지 거리. 아직 없으면 아주 큰 값.
        private float NearestGap(Vector2 at)
        {
            var gap = float.MaxValue;
            foreach (var p in poured) gap = Mathf.Min(gap, Vector2.Distance(at, p.Center));
            return gap;
        }

        // 낱개를 rotation으로 돌리고 pieceScale을 곱했을 때 메시 정점의 가장 낮은 높이와 가장 높은 높이. 낱개 루트가 원점이다.
        private void Heights(Item piece, Quaternion rotation, out float bottom, out float top)
        {
            bottom = 0f;
            top = 0f;
            var first = true;
            var toPiece = piece.transform.worldToLocalMatrix;
            foreach (var filter in piece.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = filter.sharedMesh;
                if (mesh == null) continue;
                if (!vertexCache.TryGetValue(mesh, out var vertices))
                {
                    vertices = mesh.isReadable ? mesh.vertices : BoundsCorners(mesh.bounds);
                    vertexCache[mesh] = vertices;
                }
                var m = toPiece * filter.transform.localToWorldMatrix;
                foreach (var vertex in vertices)
                {
                    var y = (rotation * m.MultiplyPoint3x4(vertex) * pieceScale).y;
                    bottom = first ? y : Mathf.Min(bottom, y);
                    top = first ? y : Mathf.Max(top, y);
                    first = false;
                }
            }
        }

        // 조각 더미로 보이는 종류면 물건은 숨기고 더미를 개수에 맞춘다.
        private void RefreshPile()
        {
            if (fill != null)
            {
                if (fill.Handles(Kind))
                    foreach (var item in pieces) item.HideAll();
                fill.Show(Kind, pieces.Count, Kind != null ? CapacityFor(Kind) : capacity);
            }
            if (pile == null) return;
            var asPile = pile.Handles(Kind);
            if (asPile)
                foreach (var item in pieces) item.HideAll();
            pile.Show(asPile ? pieces : System.Array.Empty<Item>());
        }

        // 2차원 저불일치 수열(R2)로 칸마다 넓이 안의 자리를 준다. 앞 칸들의 빈틈을 차례로 메워 개수와 상관없이 고루 퍼지고,
        // 칸 번호로만 정해져 꺼내도 남은 것이 제자리에 있다. 시작점은 용기마다 달라 트레이마다 모양이 다르다.
        // 낱개를 돌린 모양(rotation)의 윤곽이 넓이(벽 안쪽) 밖으로 나가지 않는 범위에서만 고르고, 흩트린 값(offset)을 더한 뒤에도 그 범위 안으로 되돌린다.
        private Vector3 SpreadPosition(int index, int layerSize, Item piece, Quaternion rotation, Vector3 offset)
        {
            const float a1 = 0.7548777f;
            const float a2 = 0.5698403f;
            var n = index + scatterSeed % 997;
            var u = TowardEdge(Mathf.Repeat(0.5f + n * a1, 1f));
            var v = TowardEdge(Mathf.Repeat(0.5f + n * a2, 1f));
            Footprint(piece, rotation, out var min, out var max);
            var x = Within(u, offset.x, -spreadArea.x * 0.5f - min.x, spreadArea.x * 0.5f - max.x);
            var z = Within(v, offset.z, -spreadArea.y * 0.5f - min.y, spreadArea.y * 0.5f - max.y);
            var height = baseHeight + index * LayerHeightFor(Kind) / layerSize + offset.y;
            return new Vector3(x, height, z);
        }

        // 0~1 자리 t를 edgeBias만큼 양 끝 쪽으로 민다. 가운데 0.5와 양 끝 0, 1은 그대로다.
        private float TowardEdge(float t)
        {
            if (edgeBias <= 0f) return t;
            var s = t * 2f - 1f;
            return (Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), 1f - edgeBias) + 1f) * 0.5f;
        }

        // lo에서 hi 사이 t 자리에 offset을 더하고 범위 안으로 되돌린다. 범위가 없으면(낱개가 넓이보다 크면) 가운데.
        private static float Within(float t, float offset, float lo, float hi) =>
            lo > hi ? (lo + hi) * 0.5f : Mathf.Clamp(Mathf.Lerp(lo, hi, t) + offset, lo, hi);

        // 메시마다 정점 목록. 펼 때마다 메시에서 다시 읽지 않게 한 번만 읽어 둔다.
        private static readonly Dictionary<Mesh, Vector3[]> vertexCache = new Dictionary<Mesh, Vector3[]>();

        // 낱개를 rotation으로 돌리고 pieceScale을 곱했을 때 메시 정점이 차지하는 좌우(x), 앞뒤(y) 범위. 낱개 루트가 원점이다.
        // 경계 상자 꼭짓점 대신 실제 정점으로 재야 둥근 지단 덩이가 돌아가도 크기를 부풀려 잡지 않는다.
        private void Footprint(Item piece, Quaternion rotation, out Vector2 min, out Vector2 max)
        {
            min = Vector2.zero;
            max = Vector2.zero;
            var first = true;
            var toPiece = piece.transform.worldToLocalMatrix;
            foreach (var filter in piece.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = filter.sharedMesh;
                if (mesh == null) continue;
                if (!vertexCache.TryGetValue(mesh, out var vertices))
                {
                    vertices = mesh.isReadable ? mesh.vertices : BoundsCorners(mesh.bounds);
                    vertexCache[mesh] = vertices;
                }
                var m = toPiece * filter.transform.localToWorldMatrix;
                foreach (var vertex in vertices)
                {
                    var p = rotation * m.MultiplyPoint3x4(vertex) * pieceScale;
                    var flat = new Vector2(p.x, p.z);
                    min = first ? flat : Vector2.Min(min, flat);
                    max = first ? flat : Vector2.Max(max, flat);
                    first = false;
                }
            }
        }

        // 정점을 읽을 수 없는 메시는 경계 상자 여덟 꼭짓점으로 잰다.
        private static Vector3[] BoundsCorners(Bounds b)
        {
            var corners = new Vector3[8];
            for (var c = 0; c < 8; c++)
                corners[c] = b.center + Vector3.Scale(b.extents, new Vector3((c & 1) == 0 ? -1 : 1, (c & 2) == 0 ? -1 : 1, (c & 4) == 0 ? -1 : 1));
            return corners;
        }

        // -range에서 range 사이의 값.
        private static float Spread(System.Random rng, float range) => ((float)rng.NextDouble() * 2f - 1f) * range;
    }

    [System.Serializable]
    public struct KindLayout
    {
        public ItemData kind;
        [Tooltip("0이면 용기의 capacity를 쓴다.")]
        public int capacity;
        [Tooltip("0이면 용기의 perLayer를 쓴다.")]
        public int perLayer;
        [Tooltip("0이면 용기의 layerHeight를 쓴다.")]
        public float layerHeight;
        [Tooltip("켜져 있으면 흩트리거나 펴지 않고 아래 줄 수와 간격의 격자에 반듯이 쌓는다. 한 층은 perLayer개다.")]
        public bool grid;
        [Tooltip("격자 한 줄의 칸 수. 0이면 용기의 columns를 쓴다.")]
        public int columns;
        [Tooltip("격자 칸 사이 거리(m, x는 좌우, y는 앞뒤).")]
        public Vector2 spacing;
        [Tooltip("켜져 있으면 쏟아 부은 것처럼 담는다. 방향은 무작위, 바닥부터 고르게 채우고 아래 낱개에 걸치면 기운다(공용 트레이의 튀김). spreadArea가 있어야 한다.")]
        public bool pour;
    }
}
