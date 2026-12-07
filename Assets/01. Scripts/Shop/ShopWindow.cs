// PC 바탕화면에서 여는 구매 앱 창. 분류 탭과 상품 카드에서 장바구니에 담고, 한 번에 사면 모든 상자가 같은 때에 택배 존에 온다
using System.Collections.Generic;
using Dosirak.Data;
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
        [SerializeField] private List<ShopItemData> items = new List<ShopItemData>();
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private Button closeButton;
        // 탭 버튼, 상품 카드, 장바구니 줄의 본. 꺼 둔 채로 두고 복제해 쓴다.
        // 상품 카드는 자식 "아이콘"(RawImage), "이름", "가격"(TMP), "수량/빼기", "수량/더하기"(Button), "수량/수"(TMP), "담기"(Button)를 가진다.
        // 장바구니 줄은 자식 "아이콘"(RawImage), "이름", "개수와 가격"(TMP), "빼기"(Button)를 가진다.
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

        private class CartLine
        {
            public ShopItemData Item;
            public int Count;
        }

        private ShopCategory current;
        private readonly Dictionary<ShopCategory, Button> tabs = new Dictionary<ShopCategory, Button>();
        private readonly List<GameObject> cards = new List<GameObject>();
        private readonly List<GameObject> cartLines = new List<GameObject>();
        // 카드마다 고른 수량. 담으면 1로 돌아간다.
        private readonly Dictionary<ShopItemData, int> picked = new Dictionary<ShopItemData, int>();
        // 앱마다 따로 두는 장바구니. 앱이 넘긴 분류 목록이 열쇠다. 창을 닫아도 남고, 사면 비운다.
        private readonly Dictionary<object, List<CartLine>> carts = new Dictionary<object, List<CartLine>>();
        private List<CartLine> cart = new List<CartLine>();

        public bool IsOpen => panel.activeSelf;

        private void Awake()
        {
            panel.SetActive(false);
            tabTemplate.gameObject.SetActive(false);
            cardTemplate.SetActive(false);
            cartLineTemplate.SetActive(false);
            closeButton.onClick.AddListener(Close);
            purchaseButton.onClick.AddListener(Purchase);
            cartTitleText.text = Loc.Get("shop.cart");
            cartEmptyText.text = Loc.Get("shop.cartEmpty");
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
            panel.SetActive(true);
            statusText.text = "";
            Show(current);
            ShowCart();
        }

        // 닫으면 PC 바탕화면으로 돌아간다.
        public void Close() => panel.SetActive(false);

        private void Show(ShopCategory category)
        {
            current = category;
            foreach (var pair in tabs) pair.Value.image.color = pair.Key == category ? selectedTabColor : tabColor;

            foreach (var card in cards) Remove(card);
            cards.Clear();
            foreach (var item in items)
            {
                if (item.Category != category) continue;
                var card = Instantiate(cardTemplate, cardTemplate.transform.parent);
                card.SetActive(true);
                var t = card.transform;
                t.Find("아이콘").GetComponent<RawImage>().texture = item.Icon;
                t.Find("이름").GetComponent<TMP_Text>().text = ItemName(item);
                t.Find("가격").GetComponent<TMP_Text>().text = Wallet.Format(item.Price);
                var count = t.Find("수량/수").GetComponent<TMP_Text>();
                count.text = Picked(item).ToString();
                t.Find("수량/빼기").GetComponent<Button>().onClick.AddListener(() => Pick(item, -1, count));
                t.Find("수량/더하기").GetComponent<Button>().onClick.AddListener(() => Pick(item, 1, count));
                var add = t.Find("담기").GetComponent<Button>();
                add.GetComponentInChildren<TMP_Text>().text = Loc.Get("shop.addToCart");
                add.onClick.AddListener(() =>
                {
                    AddToCart(item, Picked(item));
                    picked[item] = 1;
                    count.text = "1";
                });
                cards.Add(card);
            }
            cardTemplate.GetComponentInParent<ScrollRect>().verticalNormalizedPosition = 1f;
        }

        // Destroy는 프레임 끝에 지우므로, 먼저 꺼서 배치(Layout Group)에서 바로 빠지게 한다.
        private static void Remove(GameObject go)
        {
            go.SetActive(false);
            Destroy(go);
        }

        private int Picked(ShopItemData item) => picked.TryGetValue(item, out var n) ? n : 1;

        private void Pick(ShopItemData item, int delta, TMP_Text count)
        {
            var n = Mathf.Clamp(Picked(item) + delta, 1, maxQuantity);
            picked[item] = n;
            count.text = n.ToString();
        }

        private void AddToCart(ShopItemData item, int count)
        {
            var line = cart.Find(l => l.Item == item);
            if (line == null) cart.Add(new CartLine { Item = item, Count = count });
            else line.Count = Mathf.Min(line.Count + count, maxQuantity);
            statusText.text = "";
            ShowCart();
        }

        private void ShowCart()
        {
            foreach (var line in cartLines) Remove(line);
            cartLines.Clear();
            foreach (var line in cart)
            {
                var row = Instantiate(cartLineTemplate, cartLineTemplate.transform.parent);
                row.SetActive(true);
                var t = row.transform;
                t.Find("아이콘").GetComponent<RawImage>().texture = line.Item.Icon;
                t.Find("이름").GetComponent<TMP_Text>().text = ItemName(line.Item);
                t.Find("개수와 가격").GetComponent<TMP_Text>().text = Loc.Get("shop.cartLine", line.Count, Wallet.Format(line.Item.Price * line.Count));
                var removed = line;
                t.Find("빼기").GetComponent<Button>().onClick.AddListener(() =>
                {
                    cart.Remove(removed);
                    ShowCart();
                });
                cartLines.Add(row);
            }
            cartEmptyText.gameObject.SetActive(cart.Count == 0);
            Refresh();
        }

        private int Total()
        {
            var total = 0;
            foreach (var line in cart) total += line.Item.Price * line.Count;
            return total;
        }

        // 장바구니를 한 번에 산다. 상자는 모두 같은 때에 주문되어 함께 도착한다.
        private void Purchase()
        {
            if (cart.Count == 0 || !wallet.TrySpend(Total())) return;
            foreach (var line in cart)
                for (var i = 0; i < line.Count; i++) delivery.Order(line.Item);
            cart.Clear();
            ShowCart();
            statusText.text = Loc.Get("shop.ordered");
        }

        // 돈과 합계, 구매 버튼을 갱신한다. 장바구니가 비었거나 돈이 모자라면 살 수 없다.
        private void Refresh()
        {
            moneyText.text = Loc.Get("shop.money", Wallet.Format(wallet.Money));
            var total = Total();
            totalText.text = Loc.Get("shop.total", Wallet.Format(total));
            purchaseButton.interactable = cart.Count > 0 && total <= wallet.Money;
        }

        // 봉지 상자는 봉지 수를, 채울 것이 없는 물건(트레이 등)은 낱개 수를 붙인다.
        private static string ItemName(ShopItemData item) => item.IsFixture ? item.DisplayName
            : Loc.Get(item.FillKind != null ? "shop.bagCount" : "shop.itemCount", item.DisplayName, item.BagsPerBox);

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
