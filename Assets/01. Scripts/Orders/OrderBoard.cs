// 주문 내역 모니터 화면. 기다리는 손님과 배달 주문을 한 줄에 세 명씩 칸으로 보여 주고(메뉴 하나에 한 줄, 배달 칸은 앱 색), 휠로 다음 줄을 넘긴다. 줄이 더 있으면 다음 줄 위쪽이 밑에 걸쳐 보이고 오른쪽에 스크롤 막대가 뜬다
using System.Collections.Generic;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    public class OrderBoard : MonoBehaviour
    {
        [SerializeField] private CustomerSpawner spawner;
        [Tooltip("손님 한 명의 칸 견본. 자식에 Number, Time(글자)과 Lines(메뉴 줄 견본 Line(Icon, Name)을 담은 세로 목록)가 있다.")]
        [SerializeField] private GameObject cardTemplate;
        [Tooltip("한 줄에 보이는 손님 수.")]
        [SerializeField] private int columns = 3;
        [Tooltip("칸을 늘어놓는 격자. 줄이 둘 이상이면 칸 높이를 peekHeight로 줄여 다음 줄 위쪽이 화면 밑에 걸쳐 보이게 한다.")]
        [SerializeField] private GridLayoutGroup grid;
        [SerializeField] private float fullHeight = 750f;
        [SerializeField] private float peekHeight = 580f;
        [Tooltip("오른쪽 스크롤 막대의 바탕과 손잡이. 줄이 둘 이상일 때만 보인다.")]
        [SerializeField] private GameObject scrollTrack;
        [SerializeField] private RectTransform scrollHandle;
        [Tooltip("기다리는 손님이 없을 때 보이는 글.")]
        [SerializeField] private TMP_Text emptyText;
        [Tooltip("줄이 둘 이상이면 지금 줄과 전체 줄 수를 보인다.")]
        [SerializeField] private TMP_Text pageText;
        [Tooltip("남은 시간 비율에 따른 글자색. 머리 위 전표 게이지와 같은 기준이다.")]
        [SerializeField] private TimeColors timeColors = new TimeColors();

        private class Card
        {
            public GameObject Root;
            public TMP_Text Number;
            public TMP_Text Time;
            public Image Paper;
            public Image LineBar;
            public GameObject LineTemplate;
            public readonly List<GameObject> Lines = new List<GameObject>();
        }

        private readonly List<OrderCustomer> customers = new List<OrderCustomer>();
        private readonly List<OrderCustomer> shown = new List<OrderCustomer>();
        private readonly List<OrderCustomer> waiting = new List<OrderCustomer>();
        private readonly List<Card> cards = new List<Card>();
        private int row;
        private bool dirty = true;
        // 방문 손님 칸의 색. 배달 칸은 앱 색으로 바꿨다가 이 색으로 되돌린다.
        private Color paperColor, numberColor, lineColor;
        private Sprite lineSprite;

        private int Rows => Mathf.Max(1, (waiting.Count + columns - 1) / columns);

        private void Awake()
        {
            cardTemplate.SetActive(false);
            paperColor = cardTemplate.GetComponent<Image>().color;
            numberColor = cardTemplate.transform.Find("Number").GetComponent<TMP_Text>().color;
            var lineBar = cardTemplate.transform.Find("Line Bar").GetComponent<Image>();
            lineColor = lineBar.color;
            lineSprite = lineBar.sprite;
            // 지금 줄과 밑에 걸쳐 보이는 다음 줄.
            for (var i = 0; i < columns * 2; i++)
            {
                var root = Instantiate(cardTemplate, cardTemplate.transform.parent);
                var lineTemplate = root.transform.Find("Lines/Line").gameObject;
                lineTemplate.SetActive(false);
                cards.Add(new Card
                {
                    Root = root,
                    Number = root.transform.Find("Number").GetComponent<TMP_Text>(),
                    Time = root.transform.Find("Time").GetComponent<TMP_Text>(),
                    Paper = root.GetComponent<Image>(),
                    LineBar = root.transform.Find("Line Bar").GetComponent<Image>(),
                    LineTemplate = lineTemplate,
                });
            }
        }

        private void OnEnable()
        {
            spawner.Spawned += Add;
            foreach (var customer in spawner.Customers)
                if (customer != null && !customers.Contains(customer)) Add(customer);
        }

        private void OnDisable() => spawner.Spawned -= Add;

        // 아래(+1)나 위(-1)로 한 줄 넘긴다.
        public void Scroll(int step)
        {
            var next = Mathf.Clamp(row + step, 0, Rows - 1);
            if (next == row) return;
            row = next;
            dirty = true;
        }

        private void Add(OrderCustomer customer)
        {
            customers.Add(customer);
            customer.OrderChanged += MarkDirty;
            customer.Left += Remove;
            dirty = true;
        }

        private void Remove(OrderCustomer customer)
        {
            customer.OrderChanged -= MarkDirty;
            customer.Left -= Remove;
            customers.Remove(customer);
            dirty = true;
        }

        private void MarkDirty() => dirty = true;

        private void LateUpdate()
        {
            // 다음 날로 넘어가며 지워진 손님은 떠났다는 알림 없이 사라진다.
            if (customers.RemoveAll(c => c == null) > 0) dirty = true;
            waiting.Clear();
            foreach (var customer in customers)
                if ((customer.IsWaiting || customer.RiderOnTheWay || customer.GroupOnTheWay) && customer.Order.Count > 0) waiting.Add(customer);
            if (dirty || !SameAsShown()) Rebuild();
            for (var i = 0; i < cards.Count; i++)
                if (i < shown.Count) UpdateTime(cards[i], shown[i]);
        }

        private bool SameAsShown()
        {
            var start = row * columns;
            var count = Mathf.Clamp(waiting.Count - start, 0, cards.Count);
            if (count != shown.Count) return false;
            for (var i = 0; i < count; i++)
                if (waiting[start + i] != shown[i]) return false;
            return true;
        }

        private void Rebuild()
        {
            dirty = false;
            row = Mathf.Clamp(row, 0, Rows - 1);
            shown.Clear();
            var start = row * columns;
            for (var i = start; i < waiting.Count && i < start + cards.Count; i++) shown.Add(waiting[i]);
            for (var i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                card.Root.SetActive(i < shown.Count);
                if (i < shown.Count) Fill(card, shown[i]);
            }
            var size = grid.cellSize;
            size.y = Rows > 1 ? peekHeight : fullHeight;
            grid.cellSize = size;
            scrollTrack.SetActive(Rows > 1);
            // 위쪽이 첫 줄이다.
            scrollHandle.anchorMin = new Vector2(0f, 1f - (row + 1f) / Rows);
            scrollHandle.anchorMax = new Vector2(1f, 1f - (float)row / Rows);
            emptyText.gameObject.SetActive(waiting.Count == 0);
            pageText.gameObject.SetActive(Rows > 1);
            pageText.text = $"{row + 1} / {Rows}";
        }

        // 메뉴 하나가 한 줄이다. 같은 메뉴가 둘이면 두 줄로 따로 보인다.
        private void Fill(Card card, OrderCustomer customer)
        {
            card.Number.text = customer.IsGroup ? Loc.Get("orderBoard.group") : Loc.Get(customer.IsDelivery ? "orderBoard.delivery" : "orderBoard.number", customer.Number);
            // 배달 칸은 주문을 받은 앱의 색으로 종이, 번호, 줄을 물들인다.
            card.Paper.color = customer.IsDelivery ? customer.App.BoardPaper : paperColor;
            card.Number.color = customer.IsDelivery ? customer.App.BoardNumber : numberColor;
            card.LineBar.color = customer.IsDelivery ? customer.App.BoardLine : lineColor;
            card.LineBar.sprite = customer.IsDelivery && customer.App.BoardLineSprite != null ? customer.App.BoardLineSprite : lineSprite;
            foreach (var line in card.Lines) Destroy(line);
            card.Lines.Clear();
            // 단체 주문은 한 줄에 남은 개수로 모아 보인다.
            for (var i = 0; i < (customer.IsGroup ? 1 : customer.Order.Count); i++)
            {
                var menu = customer.Order[i];
                var line = Instantiate(card.LineTemplate, card.LineTemplate.transform.parent);
                line.SetActive(true);
                var icon = line.transform.Find("Icon").GetComponent<RawImage>();
                icon.texture = menu.Icon;
                icon.enabled = menu.Icon != null;
                line.transform.Find("Name").GetComponent<TMP_Text>().text = customer.IsGroup ? Loc.Get("orderBoard.groupMenu", menu.DisplayName, customer.Order.Count) : menu.DisplayName;
                card.Lines.Add(line);
            }
        }

        private void UpdateTime(Card card, OrderCustomer customer)
        {
            // 배달 기사가 아직 오지 않았으면 남은 시간 대신 배차 중이라고 보인다.
            if (customer.RiderOnTheWay)
            {
                card.Time.text = Loc.Get("orderBoard.dispatching");
                card.Time.color = timeColors.Pick(1f);
                return;
            }
            if (customer.GroupOnTheWay)
            {
                card.Time.text = Loc.Get("orderBoard.pickupAt", BusinessDay.Clock(customer.PickupMinutes));
                card.Time.color = timeColors.Pick(1f);
                return;
            }
            var ratio = customer.WaitSeconds > 0f ? customer.TimeLeft / customer.WaitSeconds : 0f;
            var seconds = Mathf.CeilToInt(customer.TimeLeft);
            card.Time.text = $"{seconds / 60}:{seconds % 60:00}";
            card.Time.color = timeColors.Pick(ratio);
        }
    }
}
