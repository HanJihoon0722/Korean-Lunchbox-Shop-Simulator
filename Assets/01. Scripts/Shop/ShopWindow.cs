// PC 바탕화면에서 여는 구매 앱 창. 상품 카드의 -, +로 장바구니에 바로 담고, 한 번에 사면 모든 상자가 같은 때에 택배 존에 온다
using System.Collections.Generic;
using System.Linq;
using Dosirak.Data;
using Dosirak.Orders;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Shop
{
    public class ShopWindow : MonoBehaviour
    {
        [SerializeField] private Wallet wallet;
        [SerializeField] private DeliveryZone delivery;
        [Tooltip("가게 레벨. 해금 레벨이 더 높은 상품은 잠근다. 비우면 잠그지 않는다.")]
        [SerializeField] private ShopReputation reputation;
        [Tooltip("스토리 단체 주문. 받기 전에는 단체용 상품이 잠긴다. 비우면(메인 씬) 잠그지 않는다.")]
        [SerializeField] private StoryGroup story;
        [SerializeField] private List<ShopItemData> items = new List<ShopItemData>();
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private Button closeButton;
        // 탭 버튼, 상품 카드, 장바구니 줄의 본. 꺼 둔 채로 두고 복제해 쓴다.
        // 상품 카드는 자식 "아이콘"(RawImage), "이름", "가격"(TMP), "수량/빼기", "수량/더하기"(Button), "수량/수"(TMP), "규격"(TMP), 냉장 상품에만 켜는 "냉장", 재료에만 켜는 "재고"(TMP)를 가진다. 수량은 장바구니에 담은 개수다.
        // 잠긴 상품에만 켜는 자식 "잠금"(카드를 덮는 Image)과 그 아래 "글"(TMP)도 가진다.
        // 장바구니 줄은 자식 "아이콘"(RawImage), "이름", "가격", "수량/수"(TMP), "수량/빼기", "수량/더하기", "빼기"(통째로 빼는 X, Button)를 가진다.
        [SerializeField] private Button tabTemplate;
        [SerializeField] private GameObject cardTemplate;
        [SerializeField] private GameObject cartLineTemplate;
        [Header("장바구니")]
        [SerializeField] private TMP_Text cartTitleText;
        [SerializeField] private TMP_Text cartEmptyText;
        [SerializeField] private TMP_Text totalText;
        [SerializeField] private Button purchaseButton;
        [SerializeField] private int maxQuantity = 99;
        [SerializeField] private Color tabColor = new Color(0.85f, 0.82f, 0.76f);
        [SerializeField] private Color selectedTabColor = new Color(1f, 0.78f, 0.35f);
        [Tooltip("잠긴 상품 아이콘에 곱하는 색.")]
        [SerializeField] private Color lockedIconColor = new Color(0.45f, 0.45f, 0.45f);
        [Tooltip("강조 테두리 본. 꺼 둔 채로 두고 강조할 상품 카드와 탭 위에 복제해 씌운다. 자식 \"구매 수\"(살 개수 표, 자식 TMP)를 가진다.")]
        [SerializeField] private GameObject highlightTemplate;

        [Tooltip("할 일로 살 상품을 다 담았을 때 구매하기 버튼을 가리키는 화살표. 위아래로 흔들린다.")]
        [SerializeField] private RectTransform purchaseArrow;
        [Tooltip("화살표가 흔들리는 높이(캔버스 단위)와 1초에 흔들리는 횟수.")]
        [SerializeField] private float arrowBobHeight = 7.8f;
        [SerializeField] private float arrowBobSpeed = 1.5f;

        [Tooltip("새로 열린 메뉴의 재료와 기구에 씌우는 테두리와 표의 색, 표의 글자 색.")]
        [SerializeField] private Color newColor = new Color(0.93f, 0.26f, 0.2f);
        [SerializeField] private Color newTextColor = Color.white;

        [Tooltip("카드에 NEW나 구매 수 표가 떠 있는 동안 오른쪽 위의 재고를 내리는 거리(캔버스 단위). 표에 가리지 않게 한다.")]
        [SerializeField] private float stockDrop = 41f;

        private class CartLine
        {
            public ShopItemData Item;
            public int Count;
        }

        private ShopCategory current;
        private readonly Dictionary<ShopCategory, Button> tabs = new Dictionary<ShopCategory, Button>();
        private readonly List<GameObject> cards = new List<GameObject>();
        // 장바구니에 보이는 줄. 개수가 바뀔 때는 다시 만들지 않고 글만 고친다.
        private readonly Dictionary<ShopItemData, GameObject> cartRows = new Dictionary<ShopItemData, GameObject>();
        // 앱마다 따로 두는 장바구니. 앱이 넘긴 분류 목록이 열쇠다. 창을 닫아도 남고, 사면 비운다.
        private readonly Dictionary<object, List<CartLine>> carts = new Dictionary<object, List<CartLine>>();
        private List<CartLine> cart = new List<CartLine>();
        // 강조할 상품과 더 사야 할 개수. 장바구니에 담긴 만큼 빼고 남은 것만 강조한다.
        private readonly Dictionary<ShopItemData, int> needed = new Dictionary<ShopItemData, int>();
        // 이번에 상점을 연 동안 맨 위로 올린 상품.
        private readonly HashSet<ShopItemData> raised = new HashSet<ShopItemData>();
        // 지금 보이는 상품 카드와 그 위의 강조 테두리.
        private readonly Dictionary<GameObject, ShopItemData> cardItems = new Dictionary<GameObject, ShopItemData>();
        private readonly Dictionary<GameObject, GameObject> cardFrames = new Dictionary<GameObject, GameObject>();
        private readonly Dictionary<ShopCategory, GameObject> tabFrames = new Dictionary<ShopCategory, GameObject>();

        // 재료마다 가진 낱개 수. 상점을 열 때와 살 때 다시 센다.
        private Dictionary<ShopItemData, int> stock = new Dictionary<ShopItemData, int>();

        // 구매하기 버튼 위의 강조 테두리.
        private GameObject purchaseFrame;
        private Vector2 arrowHome;

        // 새로 열린 상품 카드와 그 분류 탭 위의 빨간 테두리.
        private readonly Dictionary<GameObject, GameObject> cardNews = new Dictionary<GameObject, GameObject>();
        private readonly Dictionary<ShopCategory, GameObject> tabNews = new Dictionary<ShopCategory, GameObject>();
        // 레벨이 올라 열린 상품 가운데 상점에서 이미 본 것. 사지 않아도 상점을 나가면 들어간다. 새 상품으로 보이지 않는다.
        private readonly HashSet<ShopItemData> seen = new HashSet<ShopItemData>();

        // 저장할 때 읽고, 이어할 때 되돌린다.
        public IEnumerable<ShopItemData> Seen => seen;
        public void RestoreSeen(IEnumerable<ShopItemData> saved)
        {
            seen.Clear();
            seen.UnionWith(saved);
        }

        // 구매가 끝나면 장바구니 줄마다 상품과 개수를 알린다.
        public event System.Action<ShopItemData, int> Purchased;

        public bool IsOpen => panel.activeSelf;

        private void Awake()
        {
            panel.SetActive(false);
            if (purchaseArrow != null)
            {
                arrowHome = purchaseArrow.anchoredPosition;
                purchaseArrow.gameObject.SetActive(false);
            }
            tabTemplate.gameObject.SetActive(false);
            if (highlightTemplate != null) highlightTemplate.SetActive(false);
            cardTemplate.SetActive(false);
            cartLineTemplate.SetActive(false);
            closeButton.onClick.AddListener(Close);
            purchaseButton.onClick.AddListener(Purchase);
            cartTitleText.text = Loc.Get("shop.cart");
            cartEmptyText.text = Loc.Get("shop.cartEmpty");
            cardTemplate.transform.Find("냉장/글").GetComponent<TMP_Text>().text = Loc.Get("shop.spec.chilled");
            purchaseButton.GetComponentInChildren<TMP_Text>().text = Loc.Get("shop.purchase");
            wallet.Changed += Refresh;

            foreach (ShopCategory category in System.Enum.GetValues(typeof(ShopCategory)))
            {
                if (!items.Exists(i => i.Category == category)) continue;
                var tab = Instantiate(tabTemplate, tabTemplate.transform.parent);
                tab.gameObject.SetActive(true);
                tab.GetComponentInChildren<TMP_Text>().text = CategoryName(category);
                tab.onClick.AddListener(() => Show(category));
                tabs[category] = tab;
            }
        }

        // 강조할 상품과 더 사야 할 개수를 바꾼다. 장바구니에 그만큼 담지 않은 상품 카드와, 그 상품이 있는 분류 탭에 테두리를 씌운다.
        public void SetHighlights(IReadOnlyDictionary<ShopItemData, int> targets)
        {
            needed.Clear();
            if (targets != null)
                foreach (var pair in targets) needed[pair.Key] = pair.Value;
            if (!IsOpen) return;
            ShowFrames();
            ShowPurchaseFrame();
        }

        // 더 담아야 할 개수. 강조하지 않는 상품은 0이다.
        private int StillNeeded(ShopItemData item)
        {
            if (!needed.TryGetValue(item, out var n)) return 0;
            return Mathf.Max(0, n - InCart(item));
        }

        // 더 담아야 할 상품 카드를 맨 위로 올린다. 다 담아도 카드가 밀리지 않게 그대로 두고, 상점을 다시 열 때 원래 자리로 돌린다. cards는 원래 순서 그대로다.
        private void SortCards()
        {
            var index = cardTemplate.transform.GetSiblingIndex() + 1;
            foreach (var item in needed.Keys)
                if (StillNeeded(item) > 0) raised.Add(item);
            foreach (var item in cardItems.Values)
                if (IsNew(item)) raised.Add(item);
            foreach (var card in cards.OrderBy(c => raised.Contains(cardItems[c]) ? 0 : 1)) card.transform.SetSiblingIndex(index++);
        }

        private void ShowFrames()
        {
            SortCards();
            if (highlightTemplate == null) return;
            foreach (var pair in cardItems)
            {
                var left = StillNeeded(pair.Value);
                if (!cardFrames.TryGetValue(pair.Key, out var frame))
                {
                    if (left <= 0) continue;
                    frame = AddFrame(highlightTemplate, pair.Key.transform);
                    cardFrames[pair.Key] = frame;
                }
                frame.SetActive(left > 0);
                SetFrameCount(frame, left);
            }
            foreach (var pair in cardItems) ShowNew(cardNews, pair.Key, pair.Key.transform, ShowsNew(pair.Value));
            var stockHome = ((RectTransform)cardTemplate.transform.Find("재고")).anchoredPosition;
            foreach (var pair in cardItems)
            {
                var badge = StillNeeded(pair.Value) > 0 || ShowsNew(pair.Value);
                ((RectTransform)pair.Key.transform.Find("재고")).anchoredPosition = stockHome + Vector2.down * (badge ? stockDrop : 0f);
            }
            foreach (var pair in tabs) ShowNew(tabNews, pair.Key, pair.Value.transform, items.Exists(i => i.Category == pair.Key && ShowsNew(i)), false);
        }

        private void Update()
        {
            if (purchaseArrow == null || !purchaseArrow.gameObject.activeInHierarchy) return;
            purchaseArrow.anchoredPosition = arrowHome + Vector2.up * ((1f + Mathf.Sin(Time.unscaledTime * arrowBobSpeed * Mathf.PI * 2f)) * arrowBobHeight);
        }

        // 할 일로 살 상품을 장바구니에 다 담았으면 구매하기 버튼을 테두리와 화살표로 강조한다.
        private void ShowPurchaseFrame()
        {
            if (highlightTemplate == null) return;
            var on = purchaseButton.interactable && cart.Exists(l => needed.ContainsKey(l.Item))
                && !items.Exists(i => tabs[i.Category].gameObject.activeSelf && StillNeeded(i) > 0);
            if (purchaseArrow != null) purchaseArrow.gameObject.SetActive(on);
            if (purchaseFrame == null)
            {
                if (!on) return;
                purchaseFrame = AddFrame(highlightTemplate, purchaseButton.transform);
                // 버튼이 노란색이라 노란 테두리는 묻힌다. 새 상품 표시와 같은 빨간색으로 씌운다.
                foreach (var image in purchaseFrame.GetComponentsInChildren<Image>(true)) image.color = newColor;
            }
            purchaseFrame.SetActive(on);
        }

        // 레벨이 올라 새로 열렸고 아직 보고 나가지 않은 상품인지.
        private bool IsNew(ShopItemData item) => item.UnlockLevel > 1 && !IsLocked(item) && !seen.Contains(item);

        // 새 상품 표시를 띄울지. 장바구니에 담았거나 할 일로 이미 강조한 것은 빼, 튜토리얼 강조와 같은 규칙을 따른다.
        private bool ShowsNew(ShopItemData item) => IsNew(item) && StillNeeded(item) == 0 && !cart.Exists(l => l.Item == item);

        // 바탕화면 앱 아이콘에 새 상품 표시를 띄울지.
        public bool HasNew(IReadOnlyList<ShopCategory> categories) => items.Exists(i => categories.Contains(i.Category) && IsNew(i));

        private void ShowNew<T>(Dictionary<T, GameObject> frames, T key, Transform target, bool on, bool badge = true)
        {
            if (!frames.TryGetValue(key, out var frame))
            {
                if (!on) return;
                frame = AddNewFrame(highlightTemplate, target);
                // 탭은 좁아 표가 글자를 가리므로 테두리만 씌운다.
                frame.transform.Find("구매 수").gameObject.SetActive(badge);
                frames[key] = frame;
            }
            frame.SetActive(on);
        }

        // 강조 테두리 본을 빨갛게 바꾸고 표에 NEW를 적어 씌운다.
        public GameObject AddNewFrame(GameObject template, Transform target)
        {
            var frame = AddFrame(template, target);
            foreach (var image in frame.GetComponentsInChildren<Image>(true)) image.color = newColor;
            var badge = frame.transform.Find("구매 수");
            badge.gameObject.SetActive(true);
            var text = badge.GetComponentInChildren<TMP_Text>(true);
            text.text = Loc.Get("shop.new");
            text.color = newTextColor;
            return frame;
        }

        // 대상 위에 강조 테두리 본을 복제해 씌운다. 배치(Layout Group)에서는 빠진다.
        public static GameObject AddFrame(GameObject template, Transform target)
        {
            var frame = Instantiate(template, target, false);
            frame.SetActive(true);
            var rt = (RectTransform)frame.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            frame.transform.SetAsLastSibling();
            SetFrameCount(frame, 0);
            return frame;
        }

        // 테두리 위 가운데의 "N개 구매" 표. 0이면 숨긴다.
        public static void SetFrameCount(GameObject frame, int count)
        {
            var badge = frame.transform.Find("구매 수");
            if (badge == null) return;
            badge.gameObject.SetActive(count > 0);
            if (count > 0) badge.GetComponentInChildren<TMP_Text>().text = Loc.Get("shop.needCount", count);
        }

        private void ShowTabFrames()
        {
            foreach (var pair in tabs)
            {
                var on = items.Exists(i => i.Category == pair.Key && StillNeeded(i) > 0);
                if (!tabFrames.TryGetValue(pair.Key, out var frame))
                {
                    if (!on) continue;
                    frame = AddFrame(highlightTemplate, pair.Value.transform);
                    tabFrames[pair.Key] = frame;
                }
                frame.SetActive(on);
            }
        }

        private void OnDestroy()
        {
            if (wallet != null) wallet.Changed -= Refresh;
        }

        // 앱 이름과 보일 분류를 받아 연다. 탭은 받은 순서로 놓고 첫 분류를 고른다. 장바구니는 그 앱의 것을 쓴다.
        public void Open(string appTitle, IReadOnlyList<ShopCategory> categories)
        {
            titleText.text = appTitle;
            foreach (var pair in tabs) pair.Value.gameObject.SetActive(false);
            var first = true;
            var index = tabTemplate.transform.GetSiblingIndex() + 1;
            foreach (var c in categories)
            {
                if (!tabs.TryGetValue(c, out var tab)) continue;
                tab.gameObject.SetActive(true);
                tab.transform.SetSiblingIndex(index++);
                if (!first) continue;
                current = c;
                first = false;
            }
            if (!carts.TryGetValue(categories, out cart))
            {
                cart = new List<CartLine>();
                carts[categories] = cart;
            }
            raised.Clear();
            panel.SetActive(true);
            statusText.text = "";
            CountStock();
            Show(current);
            ShowCart();
        }

        private void CountStock() => stock = ShopStock.Count(items.Where(i => i.Category == ShopCategory.Ingredient), delivery);

        // 재료 카드 오른쪽 위의 재고. 아직 못 사는 상품에는 보이지 않는다.
        private void ShowStock(Transform card, ShopItemData item)
        {
            var text = card.Find("재고").GetComponent<TMP_Text>();
            var on = stock.TryGetValue(item, out var amount) && !IsLocked(item);
            text.gameObject.SetActive(on);
            if (on) text.text = ShopStock.Label(item, amount);
        }

        // 닫으면 PC 바탕화면으로 돌아간다.
        public void Close()
        {
            // 나가면 이 앱의 새 상품은 모두 본 것으로 쳐, 다음에 들어올 때 원래 자리로 돌아간다.
            seen.UnionWith(items.Where(i => tabs[i.Category].gameObject.activeSelf && IsNew(i)));
            panel.SetActive(false);
        }

        private void Show(ShopCategory category)
        {
            current = category;
            foreach (var pair in tabs) pair.Value.image.color = pair.Key == category ? selectedTabColor : tabColor;
            ShowTabFrames();

            foreach (var card in cards) Remove(card);
            cards.Clear();
            cardItems.Clear();
            cardFrames.Clear();
            cardNews.Clear();
            // 해금 레벨이 낮은 것부터 놓는다. 레벨이 같으면 상품 목록 순서다.
            foreach (var item in items.Where(i => i.Category == category).OrderBy(i => i.UnlockLevel))
            {
                var card = Instantiate(cardTemplate, cardTemplate.transform.parent);
                card.SetActive(true);
                var t = card.transform;
                t.Find("아이콘").GetComponent<RawImage>().texture = item.Icon;
                t.Find("이름").GetComponent<TMP_Text>().text = item.DisplayName;
                t.Find("가격").GetComponent<TMP_Text>().text = Wallet.Format(item.Price);
                t.Find("규격").GetComponent<TMP_Text>().text = item.Spec;
                t.Find("냉장").gameObject.SetActive(item.NeedsFridge);
                ShowStock(t, item);
                t.Find("수량/빼기").GetComponent<Button>().onClick.AddListener(() => Change(item, -1));
                t.Find("수량/더하기").GetComponent<Button>().onClick.AddListener(() => Change(item, 1));
                ShowCount(t, item);
                cards.Add(card);
                cardItems[card] = item;
                var locked = IsLocked(item);
                var cover = t.Find("잠금");
                if (cover != null) cover.gameObject.SetActive(locked);
                if (!locked) continue;
                t.Find("아이콘").GetComponent<RawImage>().color = lockedIconColor;
                t.Find("수량").gameObject.SetActive(false);
                if (cover != null) cover.Find("글").GetComponent<TMP_Text>().text = WaitsStory(item) ? Loc.Get("shop.lockedStory") : Loc.Get("shop.locked", item.UnlockLevel);
            }
            cardTemplate.GetComponentInParent<ScrollRect>().verticalNormalizedPosition = 1f;
            ShowFrames();
        }

        // Destroy는 프레임 끝에 지우므로, 먼저 꺼서 배치(Layout Group)에서 바로 빠지게 한다.
        private static void Remove(GameObject go)
        {
            go.SetActive(false);
            Destroy(go);
        }

        // 파는 상품 전체(정산 화면의 해금 알림).
        public IReadOnlyList<ShopItemData> Items => items;

        private bool IsLocked(ShopItemData item) => (reputation != null && item.UnlockLevel > reputation.Level) || WaitsStory(item);

        private bool WaitsStory(ShopItemData item) => item.NeedsStory && story != null && !story.Taken;

        // 지금 앱의 장바구니에 담은 개수.
        private int InCart(ShopItemData item)
        {
            var line = cart.Find(l => l.Item == item);
            return line != null ? line.Count : 0;
        }

        // 카드나 장바구니 줄의 -, +를 누르면 장바구니 개수를 바로 바꾼다. 0이 되면 줄이 사라진다.
        private void Change(ShopItemData item, int delta) => SetInCart(item, InCart(item) + delta);

        private void SetInCart(ShopItemData item, int count)
        {
            count = Mathf.Clamp(count, 0, maxQuantity);
            var line = cart.Find(l => l.Item == item);
            if (count == 0) cart.Remove(line);
            else if (line == null) cart.Add(new CartLine { Item = item, Count = count });
            else line.Count = count;
            statusText.text = "";
            ShowCart();
        }

        // 카드와 장바구니 줄의 수량 글과 -, + 버튼. 더 빼거나 더할 수 없으면 버튼이 눌리지 않는다.
        private void ShowCount(Transform target, ShopItemData item)
        {
            var count = InCart(item);
            target.Find("수량/수").GetComponent<TMP_Text>().text = count.ToString();
            target.Find("수량/빼기").GetComponent<Button>().interactable = count > 0;
            target.Find("수량/더하기").GetComponent<Button>().interactable = count < maxQuantity;
        }

        private void ShowCart()
        {
            foreach (var item in cartRows.Keys.Where(i => InCart(i) == 0).ToList())
            {
                Remove(cartRows[item]);
                cartRows.Remove(item);
            }
            foreach (var line in cart)
            {
                var item = line.Item;
                if (!cartRows.TryGetValue(item, out var row))
                {
                    row = Instantiate(cartLineTemplate, cartLineTemplate.transform.parent);
                    row.SetActive(true);
                    row.transform.Find("아이콘").GetComponent<RawImage>().texture = item.Icon;
                    row.transform.Find("이름").GetComponent<TMP_Text>().text = item.DisplayName;
                    row.transform.Find("수량/빼기").GetComponent<Button>().onClick.AddListener(() => Change(item, -1));
                    row.transform.Find("수량/더하기").GetComponent<Button>().onClick.AddListener(() => Change(item, 1));
                    row.transform.Find("빼기").GetComponent<Button>().onClick.AddListener(() => SetInCart(item, 0));
                    cartRows[item] = row;
                }
                row.transform.SetAsLastSibling();
                row.transform.Find("가격").GetComponent<TMP_Text>().text = Wallet.Format(item.Price * line.Count);
                ShowCount(row.transform, item);
            }
            foreach (var pair in cardItems) ShowCount(pair.Key.transform, pair.Value);
            cartEmptyText.gameObject.SetActive(cart.Count == 0);
            ShowFrames();
            Refresh();
        }

        private int Total()
        {
            var total = 0;
            foreach (var line in cart) total += line.Item.Price * line.Count;
            return total;
        }

        // 장바구니를 한 번에 산다. 상자는 모두 같은 때에 주문되어 함께 도착한다.
        // 기구는 하나에 한 상자, 봉지와 낱개는 한 상자에 BagsPerBox개까지 담아 남는 만큼 상자를 더 보낸다.
        private void Purchase()
        {
            if (cart.Count == 0 || !wallet.TrySpend(Total())) return;
            foreach (var line in cart) Order(line.Item, line.Count);
            foreach (var line in cart) seen.Add(line.Item);
            var bought = new List<CartLine>(cart);
            cart.Clear();
            CountStock();
            foreach (var pair in cardItems) ShowStock(pair.Key.transform, pair.Value);
            ShowCart();
            statusText.text = Loc.Get("shop.ordered");
            foreach (var line in bought) Purchased?.Invoke(line.Item, line.Count);
        }

        private void Order(ShopItemData item, int count)
        {
            var perBox = item.IsFixture ? 1 : Mathf.Max(1, item.BagsPerBox);
            for (var left = count; left > 0; left -= perBox) delivery.Order(item, Mathf.Min(left, perBox));
        }

        // 장바구니를 거치지 않고 바로 산다(개발자 패널의 튜토리얼 단계 스킵). 돈이 모자라면 내지 않고 산다. paid면 값을 이미 낸 것이다.
        public void BuyNow(ShopItemData item, int count, bool paid = false)
        {
            if (!paid) Pay(item, count);
            Order(item, count);
            seen.Add(item);
            Purchased?.Invoke(item, count);
        }

        // 물건은 나중에 받고 값만 낸다(튜토리얼 건너뛰기).
        public void Pay(ShopItemData item, int count) => wallet.TrySpend(item.Price * count);

        // 돈과 합계, 구매 버튼을 갱신한다. 장바구니가 비었거나 돈이 모자라면 살 수 없다.
        private void Refresh()
        {
            moneyText.text = Wallet.Format(wallet.Money);
            var total = Total();
            totalText.text = Loc.Get("shop.total", Wallet.Format(total));
            purchaseButton.interactable = cart.Count > 0 && total <= wallet.Money;
            ShowPurchaseFrame();
        }

        private static string CategoryName(ShopCategory category) => category switch
        {
            ShopCategory.Cooking => Loc.Get("shop.cat.cooking"),
            ShopCategory.Storage => Loc.Get("shop.cat.storage"),
            ShopCategory.Interior => Loc.Get("shop.cat.interior"),
            ShopCategory.Finish => Loc.Get("shop.cat.finish"),
            _ => Loc.Get("shop.cat.ingredient"),
        };
    }
}
