// 스토리 단체 주문의 진행. 전화가 올 차례를 정하고, 받은 다음 날을 단체 전용 날로 만들고, 차에 실은 개수를 세어 배달 결과(돈, 별점, 경험치)를 낸다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Placement;
using Dosirak.Player;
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
        [SerializeField] private PlayerInteractor interactor;
        [Tooltip("배달할 건물에 다녀오는 연출.")]
        [SerializeField] private StoryTrip trip;
        [Tooltip("봉투를 싣는 봉고 짐칸.")]
        [SerializeField] private VanCargo cargo;
        [Tooltip("보상 장식이 놓이는 자리(뒷마당 택배 존).")]
        [SerializeField] private Transform rewardPoint;
        [Tooltip("차례대로 하나씩 온다. 앞의 것을 배달해야 다음 것의 전화가 온다.")]
        [SerializeField] private StoryOrderData[] stories;
        [Tooltip("도착하는 시각(시). 출발하면 시계가 이 시각으로 넘어간다.")]
        [SerializeField] private float arriveHour = 12f;

        private int next;
        private int deliveryDay;
        // 다음 날 놓아 둘 보상 장식.
        private Movable reward;
        private StoryOrderData rewardFrom;

        // 받은 주문. 배달을 마치면 null이다.
        public StoryOrderData Active { get; private set; }
        // 스토리 단체 주문을 한 번이라도 받았는지(단체 도시락 박스 해금).
        public bool Taken => next > 0;
        // 짐칸에 실린 주문한 메뉴의 개수.
        public int Loaded => Active != null ? cargo.CountOf(Active.Menu) : 0;
        // 배달을 나서려면 손이 비어 있어야 한다. 짐칸의 봉투 하나를 들고 들어가기 때문이다.
        public bool HandsFree => interactor.HandsEmpty;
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

        // 지금까지 받은 스토리 수와 배달할 날. 저장할 때 읽는다.
        public int TakenCount => next;
        public int DeliveryDay => deliveryDay;

        // 저장한 진행을 되돌린다. 받아 둔 주문이 있으면(active) 마지막으로 받은 스토리다.
        public void Restore(int taken, bool active, int savedDeliveryDay)
        {
            next = Mathf.Min(taken, stories.Length);
            Active = active && next > 0 ? stories[next - 1] : null;
            deliveryDay = savedDeliveryDay;
        }

        private void OnEnable() => day.DayStarted += OnDayStarted;
        private void OnDisable()
        {
            day.DayStarted -= OnDayStarted;
            Item.CoolingPaused = false;
        }

        private void OnDayStarted()
        {
            day.GroupOnly = IsDeliveryDay;
            // 많은 양을 천천히 만들 수 있게 배달하는 날에는 음식이 식지 않는다.
            Item.CoolingPaused = IsDeliveryDay;
            trip.Close();
            if (reward == null) return;
            var prize = Instantiate(reward, rewardPoint.position, rewardPoint.rotation);
            prize.name = reward.name;
            prize.Origin = rewardFrom;
            reward = null;
        }

        public void Accept(StoryOrderData story)
        {
            Active = story;
            deliveryDay = day.Day + 1;
            next++;
        }

        // 배달을 나간다. 모자라면 몇 개가 모자라고 어떻게 되는지 먼저 알린다.
        public void Depart(ShopVan van)
        {
            // 하나도 싣지 않았거나 손에 든 것이 있으면 나가지 않는다.
            if (!IsDeliveryDay || settlement.Busy || trip.Away || Loaded == 0 || !HandsFree) return;
            if (Missing == 0)
            {
                Arrive(van, Loaded, cargo.TakeFullest(Active.Menu));
                return;
            }
            settlement.Ask(Loc.Get("story.shortWarning", Active.Menu.DisplayName, Active.Count, Loaded, Missing, Active.FailPenalty.ToString("0.0")),
                Loc.Get("story.departAnyway"), () => Arrive(van, Loaded, cargo.TakeFullest(Active.Menu)));
        }

        // 개발자 패널용. 다 실은 것으로 치고 bag을 들려 바로 건물로 보낸다. 받은 주문이 없으면 다음 스토리를, 다 끝났으면 마지막 스토리를 다시 받는다.
        public bool CanSkip => !settlement.Busy && !trip.Away && HandsFree;

        public void SkipToVenue(ShopVan van, Item bag)
        {
            if (Active == null) Accept(Next != null ? Next : stories[stories.Length - 1]);
            deliveryDay = day.Day;
            Arrive(van, Active.Count, bag);
        }

        // 개발자 패널의 하루 스킵. 배달하는 날이면 건물에 가지 않고 다 배달한 것으로 친다.
        public void SkipDelivery()
        {
            if (!IsDeliveryDay) return;
            Finish(Active, Active.Count, 0);
        }

        // 배달 결과(돈, 별점, 경험치, 보상)를 낸다.
        private void Finish(StoryOrderData story, int delivered, int missing)
        {
            for (var i = 0; i < delivered; i++) ledger.RecordSale(story.Menu);
            reputation.RecordStory(missing == 0, story.Exp, story.FailPenalty, story.LevelAtLeast);
            if (missing == 0)
            {
                reward = story.Reward;
                rewardFrom = story;
            }
            cargo.Clear();
            Active = null;
        }

        private void Arrive(ShopVan van, int loaded, Item bag)
        {
            var story = Active;
            var missing = Mathf.Max(0, story.Count - loaded);
            var delivered = Mathf.Min(loaded, story.Count);
            van.PlayDepart();
            trip.Go(story, bag, () => day.JumpTo(arriveHour * 60f), () => missing == 0 ? story.Success : story.Failure, lines => Lines(lines, missing, trip), () =>
            {
                Finish(story, delivered, missing);
                settlement.BeginStory(van, story, missing);
            });
        }

        // 배달을 나설 때 봉투 하나를 짐칸에서 꺼내 들므로, 모자란 개수는 나서기 전에 센 값을 받는다.
        // 통화 화면에 보일 줄. stage를 주면 도착 연출이라 줄마다 동작과 카메라, 대답 고르기, 결투를 잇는다. {0}은 메뉴 이름, {1}은 개수, {2}는 모두의 값, {3}은 모자란 개수다.
        public CallScreen.Line[] Lines(IReadOnlyList<StoryLine> lines, int missing = 0, StoryTrip stage = null)
        {
            var story = Active != null ? Active : Next;
            var result = new CallScreen.Line[lines.Count];
            for (var i = 0; i < result.Length; i++)
            {
                var line = lines[i];
                var started = stage != null ? () => stage.Act(line) : (System.Action)null;
                if (line.Duel) result[i] = new CallScreen.Line(() => stage.Fight(story));
                else if (line.Choice > 0) result[i] = Question(story.Choices[line.Choice - 1], missing, stage, started);
                else if (line.SilentSeconds > 0f) result[i] = new CallScreen.Line(line.SilentSeconds, started);
                else result[i] = new CallScreen.Line(line.Guest, Text(story, line.Key, missing), started);
            }
            return result;
        }

        private static string Text(StoryOrderData story, string key, int missing) =>
            Loc.Get(key, story.Menu.DisplayName, story.Count, Wallet.Format(story.Menu.Price * story.Count), missing);

        private CallScreen.Line Question(StoryChoice choice, int missing, StoryTrip stage, System.Action started)
        {
            var answers = new string[choice.Answers.Count];
            var replies = new IReadOnlyList<CallScreen.Line>[answers.Length];
            for (var i = 0; i < answers.Length; i++)
            {
                answers[i] = Text(Active != null ? Active : Next, choice.Answers[i].Key, missing);
                replies[i] = Lines(choice.Answers[i].Reply, missing, stage);
            }
            return new CallScreen.Line(answers, replies, started);
        }
    }
}
