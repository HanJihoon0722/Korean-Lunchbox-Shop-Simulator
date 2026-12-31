// PC 구매 목록 한 줄. 이름, 아이콘, 하나의 가격, 분류와 택배 상자에서 나올 것(기구 하나 또는 봉지 여러 개)을 정의하는 데이터
using Dosirak.Cooking;
using Dosirak.Placement;
using Dosirak.Texts;
using UnityEngine.Localization;
using UnityEngine;

namespace Dosirak.Data
{
    // 값은 에셋에 저장된 숫자라 바꾸지 않는다. 탭 순서는 PcDesktop의 분류 목록 순서다.
    public enum ShopCategory
    {
        Cooking = 0,
        Interior = 1,
        Finish = 2,
        Ingredient = 3,
        Storage = 4,
    }

    [CreateAssetMenu(menuName = "Dosirak/Shop Item")]
    public class ShopItemData : ScriptableObject
    {
        [SerializeField] private LocalizedString nameText;
        [SerializeField] private Texture2D icon;
        [Tooltip("하나(기구 하나, 봉지 하나, 낱개 하나)의 값.")]
        [SerializeField] private int price;
        [Tooltip("가게가 이 레벨이 되면 살 수 있다. 0과 1은 처음부터 열려 있다.")]
        [SerializeField] private int unlockLevel;
        [Tooltip("켜면 스토리 단체 주문을 한 번 받은 뒤부터 살 수 있다(단체 도시락 박스).")]
        [SerializeField] private bool needsStory;
        [SerializeField] private ShopCategory category;

        [Header("기구와 장식. 채우면 상자를 풀 때 이 프리팹이 나온다")]
        [SerializeField] private Movable fixturePrefab;

        [Header("봉지로 파는 것. 한 봉지(낱개)씩 사고, bagBox 상자 하나에 bagsPerBox개까지 담겨 온다. bagBox를 비우면 상자 없이 bagsPerBox개까지 위로 쌓여 온다(쌀 포대)")]
        [Tooltip("봉지 모양에 맞는 상자 프리팹. 납작한 봉지는 2층, 롤이 선 봉투는 1층으로 담는다.")]
        [SerializeField] private CardboardBox bagBox;
        [SerializeField] private Item bagPrefab;
        [SerializeField] private ItemData bagKind;
        [SerializeField] private ItemData fillKind;
        [SerializeField] private Item piecePrefab;
        [SerializeField] private int bagsPerBox = 4;
        [Tooltip("하나를 사면 오는 물건 수. 일회용 보울은 10개 묶음이다.")]
        [SerializeField] private int piecesPerUnit = 1;

        public string DisplayName => Loc.Get(nameText);
        public LocalizedString NameText => nameText;
        public Texture2D Icon => icon;
        public int Price => price;
        public int UnlockLevel => unlockLevel;
        public bool NeedsStory => needsStory;
        public ShopCategory Category => category;
        public Movable FixturePrefab => fixturePrefab;
        public bool IsFixture => fixturePrefab != null;
        public CardboardBox BagBox => bagBox;
        // 택배 상자에 담기지 않고 물건 그대로 온다(쌀 포대).
        public bool ComesBare => !IsFixture && bagBox == null;
        public Item BagPrefab => bagPrefab;
        public ItemData BagKind => bagKind;
        public ItemData FillKind => fillKind;
        public Item PiecePrefab => piecePrefab;
        public int BagsPerBox => bagsPerBox;
        public int PiecesPerUnit => Mathf.Max(1, piecesPerUnit);
        // 냉장고에 넣어야 하는 상품인지. 상하지 않는 용기(햄 캔)에 담긴 것은 아니다.
        public bool NeedsFridge => fillKind != null && fillKind.NeedsFridge && !(bagPrefab.TryGetComponent<PieceContainer>(out var pack) && pack.KeepsFresh);

        // 상점 카드에 보이는 규격(무게, 들이, 개수, 기구 크기). 프리팹과 재료 데이터의 값을 그대로 읽는다.
        public string Spec
        {
            get
            {
                if (IsFixture)
                {
                    var size = fixturePrefab.LocalBox.size * 100f;
                    return fixturePrefab.Kind == MoveKind.Wall
                        ? Loc.Get("shop.spec.sizeWall", Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.y))
                        : Loc.Get("shop.spec.size", Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.z));
                }
                if (bagPrefab.TryGetComponent<RiceStock>(out var rice)) return Loc.Get("shop.spec.kg", rice.Grams / 1000);
                if (bagPrefab.TryGetComponent<OilCan>(out var oil)) return Loc.Get("shop.spec.liter", oil.Liters);
                if (bagPrefab.TryGetComponent<BagStack>(out var stack)) return Loc.Get("shop.spec.sheets", stack.MaxCount);
                if (fillKind != null) return Loc.Get(category == ShopCategory.Finish ? "shop.spec.rolls" : "shop.spec.pack", fillKind.PerBag);
                return Loc.Get("shop.spec.count", PiecesPerUnit);
            }
        }
    }
}
