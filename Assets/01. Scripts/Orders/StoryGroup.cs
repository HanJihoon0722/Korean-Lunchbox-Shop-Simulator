// 스토리 단체 주문의 진행. 전화가 올 차례를 정하고, 받은 다음 날을 단체 전용 날로 만들고, 차에 실은 개수를 세어 배달 결과(돈, 별점, 경험치)를 낸다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Orders
{
    public class StoryGroup : MonoBehaviour
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private DayLedger ledger;
        [SerializeField] private ShopReputation reputation;
        [SerializeField] private Settlement settlement;
        [Tooltip("도착해서 대표와 나누는 대화를 보일 화면.")]
        [SerializeField] private CallScreen screen;
        [Tooltip("차례대로 하나씩 온다. 앞의 것을 배달해야 다음 것의 전화가 온다.")]
        [SerializeField] private StoryOrderData[] stories;
        [Tooltip("도착하는 시각(시). 출발하면 시계가 이 시각으로 넘어간다.")]
        [SerializeField] private float arriveHour = 12f;

        private int next;
        private int deliveryDay;

        // 받은 주문. 배달을 마치면 null이다.
        public StoryOrderData Active { get; private set; }
        public int Loaded { get; private set; }
        public bool IsDeliveryDay => Active != null && day.Day >= deliveryDay;
        public int Missing => Active != null ? Mathf.Max(0, Active.Count - Loaded) : 0;
        public string ArriveClock => BusinessDay.Clock(arriveHour * 60f);

        // 오늘 전화가 올 스토리. 없으면 null이다. 못 받으면 다음 날에도 그대로 남는다.
        public StoryOrderData Due
        {
            get
            {
                if (Active != null || next >= stories.Length) return null;
                var story = stories[next];
                return day.Day >= story.CallDay && reputation.Level >= story.CallLevel ? story : null;
            }
        }

        // 차례가 아니어도 다음 스토리(개발자 패널의 전화 버튼).
        public StoryOrderData Next => Active == null && next < stories.Length ? stories[next] : null;

        private void OnEnable() => day.DayStarted += OnDayStarted;
        private void OnDisable() => day.DayStarted -= OnDayStarted;

        private void OnDayStarted() => day.GroupOnly = IsDeliveryDay;

        public void Accept(StoryOrderData story)
        {
            Active = story;
            Loaded = 0;
            deliveryDay = day.Day + 1;
            next++;
        }

        // 뚜껑을 덮은 보울이나 그것이 든 봉투를 싣는다. 주문한 메뉴가 하나도 없으면 싣지 않는다.
        public bool CanLoad(Item item) => IsDeliveryDay && !settlement.Busy && CountIn(item) > 0;

        public void Load(Item item)
        {
            Loaded += CountIn(item);
            Destroy(item.gameObject);
        }

        private int CountIn(Item item)
        {
            if (item == null || Active == null) return 0;
            if (!item.TryGetComponent<TakeoutBag>(out var bag)) return IsOrdered(item) ? 1 : 0;
            var count = 0;
            foreach (var food in bag.Foods)
                if (IsOrdered(food)) count++;
            return count;
        }

        private bool IsOrdered(Item food) => TakeoutBag.TryGetMenu(food, out var menu, out _, out _) && menu == Active.Menu;

        // 배달을 나간다. 모자라면 몇 개가 모자라고 어떻게 되는지 먼저 알린다.
        public void Depart(ShopVan van)
        {
            if (!IsDeliveryDay || settlement.Busy) return;
            if (Missing == 0)
            {
                Arrive(van);
                return;
            }
            settlement.Ask(Loc.Get("story.shortWarning", Active.Menu.DisplayName, Active.Count, Loaded, Missing, Active.FailPenalty.ToString("0.0")),
                Loc.Get("story.departAnyway"), () => Arrive(van));
        }

        private void Arrive(ShopVan van)
        {
            var story = Active;
            var missing = Missing;
            var delivered = Mathf.Min(Loaded, story.Count);
            day.JumpTo(arriveHour * 60f);
            screen.Open(story.Portrait, Lines(missing == 0 ? story.Success : story.Failure), null, null, _ =>
            {
                for (var i = 0; i < delivered; i++) ledger.RecordSale(story.Menu);
                reputation.RecordStory(missing == 0, story.Exp, story.FailPenalty);
                Active = null;
                var result = missing == 0
                    ? Loc.Get("story.success", story.Menu.DisplayName, story.Count, story.Exp)
                    : Loc.Get("story.failure", story.Menu.DisplayName, story.Count, delivered, missing, story.FailPenalty.ToString("0.0"));
                settlement.Tell(result, Loc.Get("story.confirm"), () => settlement.Begin(van, true));
            }, story.SpeakerKey);
        }

        // 통화 화면에 보일 줄. {0}은 메뉴 이름, {1}은 개수, {2}는 모두의 값, {3}은 모자란 개수다.
        public CallScreen.Line[] Lines(IReadOnlyList<StoryLine> lines)
        {
            var story = Active != null ? Active : Next;
            var result = new CallScreen.Line[lines.Count];
            for (var i = 0; i < result.Length; i++)
                result[i] = new CallScreen.Line(lines[i].Guest, Loc.Get(lines[i].Key, story.Menu.DisplayName, story.Count, Wallet.Format(story.Menu.Price * story.Count), Missing));
            return result;
        }
    }
}
