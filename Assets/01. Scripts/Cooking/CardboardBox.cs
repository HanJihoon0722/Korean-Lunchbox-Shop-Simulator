// 날개를 열고 닫는 종이 박스. 열려 있으면 안의 봉지를 통째로 꺼내거나 다시 넣을 수 있다. 설명 패널에 내용물 봉지와 개수를 보인다
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine.Localization;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class CardboardBox : MonoBehaviour, IInteractable, IItemReceiver, IInfoSource
    {
        [SerializeField] private Transform leftFlap;
        [SerializeField] private Transform rightFlap;
        [Tooltip("긴 날개 밑의 짧은 안쪽 날개. 열 때는 긴 날개 다음에, 닫을 때는 긴 날개보다 먼저 움직인다. 없으면 긴 날개만 쓴다.")]
        [SerializeField] private Transform frontFlap;
        [SerializeField] private Transform backFlap;
        [SerializeField] private float openAngle = 120f;
        [Tooltip("날개 한 쌍이 다 열리거나 닫히는 데 걸리는 시간(초). 천천히 출발해 빨라진다(Ease In).")]
        [SerializeField] private float openSeconds = 0.38f;
        [SerializeField] private SoundData openSound;
        [SerializeField] private SoundData closeSound;
        [Header("내용물")]
        [SerializeField] private Item bagPrefab;
        [SerializeField] private ItemData bagKind;
        [SerializeField] private ItemData fillKind;
        [SerializeField] private Item piecePrefab;
        [Tooltip("씬에서 미리 넣어 둔 봉지. 있으면 startCount만큼 새로 만들지 않는다.")]
        [SerializeField] private Item[] startBags = new Item[0];
        [Tooltip("택배로 온 상자만. 시작할 때 이 개수만큼 봉지를 새로 만든다.")]
        [SerializeField] private int startCount = 4;
        [Tooltip("설명 패널에 보이는 내용물 이름과 아이콘. 택배로 오면 상품 값으로 채운다.")]
        [SerializeField] private LocalizedString contentsText;
        [SerializeField] private Texture2D contentsIcon;
        [Header("배치. 한 층에 perLayer개씩 layers층")]
        [SerializeField] private int perLayer = 2;
        [SerializeField] private int layers = 2;
        [SerializeField] private float floorHeight = 0.02f;
        [SerializeField] private float layerHeight = 0.08f;
        [SerializeField] private float rowSpacing = 0.23f;
        [Header("겹쳐 쌓는 물건(TrayNest)")]
        [Tooltip("0보다 크면 칸마다 이만큼씩 겹친 더미로 나눠 담는다. 0이면 전부 한 더미로 상자 가운데에 담는다(공용 트레이).")]
        [SerializeField] private int nestPerSlot;
        [Tooltip("칸에 담는 더미의 회전(도)과 칸 자리에서 더 옮기는 거리(m). 보울은 옆으로 눕힌다.")]
        [SerializeField] private Vector3 nestEuler;
        [SerializeField] private Vector3 nestOffset;

        // 이 상자로 온 상품. 이어할 때 같은 상자를 다시 만든다.
        public ShopItemData Source { get; set; }
        // 칸마다 든 것. 빈 칸은 null이다.
        public System.Collections.Generic.IReadOnlyList<Item> Slots => slots;

        private Item[] slots;
        // 날개 쌍마다 0(닫힘)에서 1(열림)로 일정하게 움직이는 값. 각도는 이 값을 이즈인으로 바꿔 정한다.
        private float longTimer;
        private float shortTimer;

        public bool IsOpen { get; private set; }
        // 안에 든 것이 없는지. 빈 상자는 쓰레기통에 버린다.
        // 냉장 재료 봉지가 아직 들어 있는 상자. 냉장고 밖에서 다음 날이 되면 상자째 사라진다.
        public bool HoldsChilled => Chilled && !IsEmpty;
        // 냉장 재료 상자인지. 상하지 않는 용기(햄 캔)에 담겨 오면 아니다.
        private bool Chilled => fillKind != null && fillKind.NeedsFridge && !(bagPrefab != null && bagPrefab.TryGetComponent<PieceContainer>(out var pack) && pack.KeepsFresh);
        public bool IsEmpty => slots == null || System.Array.TrueForAll(slots, bag => bag == null);
        // 위에 다른 상자가 쌓인 상자는 열지 못한다. 열린 채로 쌓인 상자가 생기지 않게 한다.
        public string UseLabel => IsOpen ? Loc.Get("box.close") : HasBoxAbove ? "" : Loc.Get("box.open");

        private static readonly Collider[] above = new Collider[16];

        // 닫힌 상자 윗면 바로 위에 다른 택배 상자가 얹혀 있는지. 상자는 속이 비어 있어 위 상자의 얇은 바닥판 높이에서 찾는다.
        private bool HasBoxAbove
        {
            get
            {
                if (!TryGetComponent<BoxModel>(out var model)) return false;
                var size = model.Size;
                var count = Physics.OverlapBoxNonAlloc(transform.position + transform.up * (size.y + 0.004f), new Vector3(size.x * 0.4f, 0.003f, size.z * 0.4f), above, transform.rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                for (var i = 0; i < count; i++)
                    if (above[i].GetComponentInParent<CardboardBox>() is CardboardBox other && other != this) return true;
                return false;
            }
        }

        public void Describe(InfoSheet sheet)
        {
            var count = 0;
            if (slots != null)
                foreach (var bag in slots)
                    if (bag != null) count += bag.TryGetComponent<TrayNest>(out var stack) ? stack.Count : 1;
            if (count == 0)
            {
                sheet.Title = Loc.Get("box.emptyTitle");
                return;
            }
            // 채울 것이 없는 물건(트레이 등)은 "봉지"를 붙이지 않는다.
            var name = Loc.Get(contentsText);
            // 이름이 이미 "상자"로 끝나면 상자를 한 번 더 붙이지 않고, 봉지도 아니므로 "봉지"도 붙이지 않는다.
            var isBox = name.EndsWith(Loc.Get("box.title", "").Trim());
            sheet.Title = isBox ? name : Loc.Get("box.title", name);
            // 상품 이름이 담긴 용기 이름과 같으면(햄 캔) 이미 용기 이름이므로 "팩"을 붙이지 않는다.
            var isPack = fillKind != null && !isBox && name != bagKind.DisplayName;
            sheet.AddRow(contentsIcon, isPack ? Loc.Get("box.bags", name) : name, $"x{count}");
            sheet.Cold = Chilled;
        }

        // 골판지 모양을 코드로 만드는 상자는 그 날개를 쓴다. PoC 씬 상자는 인스펙터에 연결한 날개를 쓴다.
        private void Awake()
        {
            if (!TryGetComponent<BoxModel>(out var model)) return;
            leftFlap = model.LeftFlap;
            rightFlap = model.RightFlap;
            frontFlap = model.FrontFlap;
            backFlap = model.BackFlap;
        }

        // 택배로 온 상자의 내용물을 정한다. Start보다 먼저 부른다.
        public void Init(Item bag, ItemData bagData, ItemData fill, Item piece, int count, LocalizedString displayName, Texture2D icon)
        {
            contentsText = displayName;
            contentsIcon = icon;
            bagPrefab = bag;
            bagKind = bagData;
            fillKind = fill;
            piecePrefab = piece;
            startCount = count;
        }

        // Item.Awake가 끝난 뒤에 채워야 해서 Start에서 처리한다.
        private void Start()
        {
            slots = new Item[perLayer * layers];
            if (startBags.Length > 0)
            {
                for (var i = 0; i < Mathf.Min(startBags.Length, slots.Length); i++)
                    if (startBags[i] != null) Place(i, startBags[i]);
                return;
            }
            // 공용 트레이는 한 더미로 겹쳐 상자 가운데에 담는다.
            if (bagPrefab.GetComponent<TrayNest>() != null && startCount > 0 && nestPerSlot <= 0)
            {
                Place(0, MakeStack(startCount));
                slots[0].transform.localPosition = new Vector3(0f, floorHeight, 0f);
                return;
            }
            // 보울은 칸마다 nestPerSlot개씩 겹친 더미로 담는다.
            if (bagPrefab.GetComponent<TrayNest>() != null)
            {
                var left = startCount;
                for (var i = 0; i < slots.Length && left > 0; i++)
                {
                    var count = Mathf.Min(nestPerSlot, left);
                    left -= count;
                    Place(i, MakeStack(count));
                }
                return;
            }
            for (var i = 0; i < Mathf.Min(startCount, slots.Length); i++)
                Place(i, ItemFactory.Create(bagPrefab, bagKind, fillKind, piecePrefab));
        }

        private void Update()
        {
            for (var i = 0; i < slots.Length; i++)
                if (slots[i] != null && slots[i].transform.parent != transform) slots[i] = null;
            var step = openSeconds > 0f ? Time.deltaTime / openSeconds : 1f;
            var hasShort = frontFlap != null && backFlap != null;
            // 열 때는 긴 날개를 다 연 뒤 짧은 날개를, 닫을 때는 짧은 날개를 다 닫은 뒤 긴 날개를 움직인다.
            if (IsOpen)
            {
                if (longTimer < 1f) longTimer = Mathf.Min(1f, longTimer + step);
                else if (hasShort && shortTimer < 1f) shortTimer = Mathf.Min(1f, shortTimer + step);
                else return;
            }
            else
            {
                if (hasShort && shortTimer > 0f) shortTimer = Mathf.Max(0f, shortTimer - step);
                else if (longTimer > 0f) longTimer = Mathf.Max(0f, longTimer - step);
                else return;
            }
            SetFlaps();
        }

        // 열 때와 닫을 때 모두 천천히 출발해 빨라진다.
        private float Ease(float timer) => IsOpen ? timer * timer : 1f - (1f - timer) * (1f - timer);

        // 움직이는 도중 방향을 바꾸면, 같은 각도에서 새 방향의 이즈인으로 이어지게 값을 바꾼다.
        private float Reverse(float timer)
        {
            var fraction = IsOpen ? 1f - (1f - timer) * (1f - timer) : timer * timer;
            return IsOpen ? Mathf.Sqrt(fraction) : 1f - Mathf.Sqrt(1f - fraction);
        }

        public void Use()
        {
            if (UseLabel.Length == 0) return;
            IsOpen = !IsOpen;
            var sound = IsOpen ? openSound : closeSound;
            if (sound != null) sound.Play(transform.position);
            longTimer = Reverse(longTimer);
            shortTimer = Reverse(shortTimer);
            // 닫혀 있으면 안의 봉지가 시선에 맞지 않게 한다.
            foreach (var bag in slots)
                if (bag != null) bag.SetHittable(IsOpen);
        }

        private void SetFlaps()
        {
            var angle = openAngle * Ease(longTimer);
            leftFlap.localRotation = Quaternion.Euler(0f, 0f, angle);
            rightFlap.localRotation = Quaternion.Euler(0f, 0f, -angle);
            if (frontFlap == null || backFlap == null) return;
            var inner = openAngle * Ease(shortTimer);
            frontFlap.localRotation = Quaternion.Euler(-inner, 0f, 0f);
            backFlap.localRotation = Quaternion.Euler(inner, 0f, 0f);
        }

        // 칸마다 나눠 담는 더미는 칸 개수보다 많이 겹친 것을 받지 않는다.
        public bool CanReceive(Item item) =>
            IsOpen && item.Data == bagKind && FreeSlot() >= 0
            && (nestPerSlot <= 0 || !item.TryGetComponent<TrayNest>(out var stack) || stack.Count <= nestPerSlot);

        // 아래층부터 채운다.
        public void Receive(Item item) => Place(FreeSlot(), item);

        // count개를 겹친 더미를 만들고 맨 아래 것을 돌려준다.
        private Item MakeStack(int count)
        {
            var bottom = ItemFactory.Create(bagPrefab, bagKind, fillKind, piecePrefab);
            for (var i = 1; i < count; i++)
                bottom.GetComponent<TrayNest>().Nest(ItemFactory.Create(bagPrefab, bagKind, fillKind, piecePrefab).GetComponent<TrayNest>());
            return bottom;
        }

        // 맨손 왼쪽 클릭으로 꺼낼 것. 나중에 담은(위층) 것부터다. 비었으면 null이다.
        public Item NextPack => slots == null ? null : System.Array.FindLast(slots, bag => bag != null);

        private int FreeSlot() => System.Array.IndexOf(slots, null);

        // 저장한 물건을 그 칸의 저장한 자리에 되돌린다. Start가 끝난 뒤에 부른다.
        public void Restore(int index, Item bag, Vector3 localPosition, Quaternion localRotation)
        {
            Place(index, bag);
            bag.transform.localPosition = localPosition;
            bag.transform.localRotation = localRotation;
        }

        private void Place(int index, Item bag)
        {
            slots[index] = bag;
            var layer = index / perLayer;
            var row = index % perLayer;
            var z = (row - (perLayer - 1) / 2f) * rowSpacing;
            bag.PutInto(transform, new Vector3(0f, floorHeight + layer * layerHeight, z), IsOpen);
            if (nestPerSlot <= 0 || !bag.TryGetComponent<TrayNest>(out _)) return;
            bag.transform.localPosition += nestOffset;
            bag.transform.localRotation = Quaternion.Euler(nestEuler);
        }
    }
}
