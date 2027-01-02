// 손님이 오고 주문하고 떠나는 루프의 모든 수치(하루 주문 계획, 메뉴 확률, 기다리는 시간, 배달 주문, 걷기)를 담는 데이터
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dosirak.Data
{
    [Serializable]
    public struct MenuChance
    {
        [SerializeField] private MenuData menu;
        [Tooltip("뽑힐 가중치. 다른 메뉴 가중치와의 비율로 뽑힌다.")]
        [SerializeField] private float weight;

        public MenuData Menu => menu;
        public float Weight => weight;
    }

    // 하루 계획 속 주문 한 건. 그 시각이 되면 방문 손님이 오거나 포스기에 배달 주문이 뜬다.
    public class PlannedOrder
    {
        // 자정부터 센 게임 분.
        public float Minutes;
        public bool Delivery;
        public readonly List<MenuData> Menus = new List<MenuData>();
    }

    [CreateAssetMenu(menuName = "Dosirak/Customer Flow")]
    public class CustomerFlowData : ScriptableObject
    {
        [Header("하루 주문")]
        [Tooltip("하루 주문 건수(최소, 최대). 영업을 시작할 때 뽑는다. overlapFromDay일차 전에는 방문 손님과 배달을 합친 수이고, 그날부터는 방문 손님만의 수다.")]
        [SerializeField] private Vector2Int dailyOrders = new Vector2Int(9, 10);
        [Tooltip("2일차 주문 건수. 무작위로 뽑지 않고 늘 이만큼 온다. 단체 전화까지 받으면 두 번쯤 실수해도 2일차에 레벨 2가 된다. 0이면 다른 날처럼 뽑는다.")]
        [SerializeField] private int secondDayOrders = 8;
        [Tooltip("2일차에 만들 음식 수의 상한(단체 전화 포함). 단체가 가장 많이 시켜도(groupCount 최대) 넘지 않게 주문의 메뉴 개수를 줄인다.")]
        [SerializeField] private int secondDayFoods = 20;
        [Tooltip("주문 한 건의 메뉴 개수 확률 가중치. [0]이 1개, [1]이 2개, [2]가 3개다. 건마다 따로 뽑는다. 난이도별로 바꿀 수 있다.")]
        [SerializeField] private float[] menuCountWeights = { 66f, 24f, 10f };
        [Tooltip("overlapFromDay일차 전 하루 주문 건수 중 배달 주문 비율.")]
        [Range(0f, 1f)] [SerializeField] private float deliveryShare = 0.3f;
        [Tooltip("이 날부터는 배달이 방문 손님과 따로 정해져 서로 겹칠 수 있다.")]
        [SerializeField] private int overlapFromDay = 3;
        [Tooltip("overlapFromDay일차 전에 앞 주문과 다음 주문이 벌어질 수 있는 최대 간격(게임 분). 한 명 오고 한참 비는 일을 막는다.")]
        [SerializeField] private float maxOrderGapMinutes = 100f;
        [Tooltip("overlapFromDay일차부터의 하루 배달 건수(최소, 최대).")]
        [SerializeField] private Vector2Int dailyDeliveries = new Vector2Int(3, 3);
        [Tooltip("overlapFromDay일차부터 배달과 배달 사이의 최소 간격(현실 초).")]
        [SerializeField] private float deliveryGapSeconds = 30f;
        [Tooltip("첫 주문은 늘 방문 손님이고, 문을 연 뒤 이 분(게임 분) 안에 온다. 열었는데 아무도 안 오면 답답해서다.")]
        [SerializeField] private float firstGuestWithinMinutes = 40f;
        [Tooltip("방문 손님 사이 최소 간격. 그날 방문 손님 평균 간격(문 연 시각부터 lastOrderHour까지를 방문 손님 수로 나눈 것)의 이 비율이다. 칸 경계에 두 명이 붙거나 줄이 막혀 밀려도 이 간격보다 붙어 들어오지 않는다.")]
        [Range(0f, 1f)] [SerializeField] private float walkInGapShare = 0.3f;
        [Tooltip("주문이 들어오는 마지막 시각(시). 문 닫기 직전에는 오지 않는다.")]
        [SerializeField] private float lastOrderHour = 20.5f;
        [Tooltip("하루를 주문 건수만큼 똑같은 칸으로 나누고 칸마다 한 건씩 둔다. 칸 가운데에 올 확률이 칸 양 끝에 올 확률의 몇 배인지. 1이면 칸 안에서 고르게 온다.")]
        [Min(1f)] [SerializeField] private float slotPeak = 2f;
        [Tooltip("칸 가운데에 몰리는 폭(정규분포의 표준편차). 칸 절반 길이에 대한 비율이다. 작을수록 가운데가 뾰족하다.")]
        [Range(0.05f, 1f)] [SerializeField] private float slotSpread = 0.35f;
        [Tooltip("손님 모습. 하나를 무작위로 고른다.")]
        [SerializeField] private List<GameObject> customerPrefabs = new List<GameObject>();

        [Header("주문")]
        [Tooltip("주문할 수 있는 메뉴와 뽑힐 가중치.")]
        [SerializeField] private List<MenuChance> menus = new List<MenuChance>();

        [Header("기다리는 시간")]
        [Tooltip("메뉴 개수와 상관없이 기본으로 기다리는 초.")]
        [SerializeField] private float waitBaseSeconds = 60f;
        [Tooltip("메뉴 하나마다 더 기다리는 초.")]
        [SerializeField] private float waitPerMenuSeconds = 35f;

        [Header("배달")]
        [Tooltip("포스기에 뜬 주문을 수락할 수 있는 시간(초). 넘기면 놓친 주문이다.")]
        [SerializeField] private float acceptSeconds = 40f;
        [Tooltip("배달 주문 전체 시간(수락부터 기사가 떠날 때까지)이 같은 메뉴를 시킨 방문 손님의 기다리는 시간에서 차지하는 비율.")]
        [Range(0f, 1f)] [SerializeField] private float riderTimeShare = 0.9f;
        [Tooltip("배달 주문 전체 시간 중 배차(수락 뒤 기사가 가게에 나타날 때까지, 주문 내역에 배차 중으로 보임)가 차지하는 비율. 나머지는 기사가 배달 칸에 선 뒤 기다리는 시간이다.")]
        [Range(0f, 1f)] [SerializeField] private float dispatchShare = 0.8f;
        [Tooltip("기사가 나타나 배달 칸에 서기까지 걷는 시간(초). 기사가 문 닫기 전에 도착하는지 셈할 때 쓴다.")]
        [SerializeField] private float riderWalkSeconds = 6f;
        [Tooltip("수락이 늦어 기사가 문 닫은 뒤에 도착할 것 같으면 배차를 남은 시간에 맞춰 줄인다. 이때 남은 시간의 이 비율만큼까지 무작위로 더 일찍 오게 해, 늘 닫는 시각에 딱 맞춰 오지 않게 한다.")]
        [Range(0f, 1f)] [SerializeField] private float lateRiderSpread = 0.25f;
        [Tooltip("밀린 배달 주문은 문 닫기까지 남은 시간이 원래 배차의 이 비율보다 적으면 띄우지 않고 버린다. 만들 시간이 없어서다.")]
        [Range(0f, 1f)] [SerializeField] private float minDispatchShare = 0.5f;
        [Tooltip("배차 중에 주문을 다 담은 봉투가 배달 칸에 놓이면, 이만큼(초, 최소와 최대) 뒤에 기사가 스쿠터로 출발한다. 원래 배차가 더 이르면 그대로 온다.")]
        [SerializeField] private Vector2 earlyRider = new Vector2(10f, 15f);
        [Tooltip("배달 기사 모습. 비워 두면 손님 모습에서 고른다.")]
        [SerializeField] private List<GameObject> riderPrefabs = new List<GameObject>();

        [Header("단체 전화")]
        [Tooltip("하루에 단체 전화가 올 확률. 안 온 날마다 groupChanceStep만큼 오르고, 오면 이 값으로 돌아간다. 하루에 한 번만 온다. 난이도별로 바꿀 수 있다.")]
        [Range(0f, 1f)] [SerializeField] private float groupChance = 0.3f;
        [Range(0f, 1f)] [SerializeField] private float groupChanceStep = 0.05f;
        [Tooltip("단체 전화가 처음 오는 날. 이날은 확률과 상관없이 온다.")]
        [SerializeField] private int groupFirstDay = 2;
        [Tooltip("전화가 오는 시각 범위(시).")]
        [SerializeField] private Vector2 groupCallHours = new Vector2(10f, 14f);
        [Tooltip("벨이 울리는 시간(초)과, 받지 못했을 때 다시 울리기까지의 게임 분.")]
        [SerializeField] private float groupRingSeconds = 20f;
        [SerializeField] private float groupRetryMinutes = 60f;
        [Tooltip("시키는 메뉴와 개수(최소, 최대).")]
        [SerializeField] private MenuData groupMenu;
        [SerializeField] private Vector2Int groupCount = new Vector2Int(5, 8);
        [Tooltip("전화를 받은 뒤 찾으러 오기까지의 현실 초(최소, 최대). 말해 주는 시각은 groupClockStep분 단위로 맞춘다.")]
        [SerializeField] private Vector2 groupPickupSeconds = new Vector2(150f, 180f);
        [SerializeField] private float groupClockStep = 10f;

        [Header("걷기")]
        [Tooltip("걷는 속도(m/초).")]
        [SerializeField] private float walkSpeed = 1.4f;
        [Tooltip("걷기 클립을 1배로 재생할 때 발걸음이 나아가는 속도(m/초). 클립의 루트 이동 속도에 캐릭터 크기를 곱한 값이다. 걷기 재생 빠르기를 실제 걷는 속도 / 이 값으로 맞춰 발이 미끄러지지 않게 한다.")]
        [SerializeField] private float walkClipSpeed = 1.91f;
        [Tooltip("사람마다 조금씩 다른 걸음새.")]
        [SerializeField] private WalkStyleSettings walkStyle = new WalkStyleSettings();
        [Tooltip("도는 속도(도/초).")]
        [SerializeField] private float turnSpeed = 180f;
        [Tooltip("나갈 때 제자리에서 뒤도는 속도(도/초). 서 있는 채로 재빨리 돈다.")]
        [SerializeField] private float turnAwaySpeed = 400f;
        [Tooltip("주문한 것을 다 받은 뒤 카운터에 서 있다가 돌아서기까지의 시간(초).")]
        [SerializeField] private float leaveDelay = 1f;
        [Tooltip("카운터에 놓인 봉투를 집어 드는 동작.")]
        [SerializeField] private BagGrabSettings bagGrab = new BagGrabSettings();
        [Tooltip("받은 메뉴 온도(0~1)가 이보다 낮으면 식었다고 보고 별점을 깎는다. 체온계의 흰 기준선(30%)과 같은 값이다.")]
        [SerializeField, Range(0f, 1f)] private float coldLimit = 0.3f;
        [Tooltip("뒤돌기를 이만큼(0~1, 돌아야 할 각도에 대한 비율) 돌았을 때부터 돌면서 걷기 시작한다.")]
        [Range(0f, 1f)]
        [SerializeField] private float walkStartTurnRatio = 0.45f;
        [Tooltip("목표 점에 이만큼(m) 가까워지면 도착으로 본다.")]
        [SerializeField] private float arriveDistance = 0.05f;
        [Tooltip("도착 전 이 거리(m)부터 걸음을 늦춘다.")]
        [SerializeField] private float slowDownDistance = 0.6f;
        [Tooltip("다 왔을 때 가장 느려진 걸음(걷는 속도에 곱하는 비율).")]
        [SerializeField] private float slowestSpeedRatio = 0.35f;
        [Tooltip("곡선이 휘는 정도(m). 카운터 자리에서 정면 바깥쪽으로 이만큼 떨어진 점을 향해 휘며 들어오고 나간다. 0이면 직선이다.")]
        [SerializeField] private float approachDepth = 2.5f;
        [Tooltip("떠날 때 곡선 조절점을 나가는 쪽으로 이만큼(m) 비킨다. 뒷줄 손님을 뚫고 지나가지 않게 한다.")]
        [SerializeField] private float leaveSideStep = 1f;
        [Tooltip("포장 손님이 처음 카운터에 서서 주문할 때 한 번 나는 소리. 배달 기사는 내지 않는다. 비우면 없다.")]
        [SerializeField] private SoundData arriveSound;

        [Header("몸")]
        [Tooltip("봉투를 건넬 때 조준되는 충돌 캡슐 높이(m).")]
        [SerializeField] private float bodyHeight = 1.7f;
        [Tooltip("충돌 캡슐 반지름(m).")]
        [SerializeField] private float bodyRadius = 0.25f;

        [Header("주문 패널")]
        [Tooltip("손님 발밑에서 패널 가운데까지 높이(m).")]
        [SerializeField] private float panelHeight = 2.15f;

        public IReadOnlyList<GameObject> CustomerPrefabs => customerPrefabs;
        public float WaitBaseSeconds => waitBaseSeconds;
        public float WaitPerMenuSeconds => waitPerMenuSeconds;
        public float AcceptSeconds => acceptSeconds;
        public IReadOnlyList<GameObject> RiderPrefabs => riderPrefabs.Count > 0 ? riderPrefabs : customerPrefabs;
        public float WalkSpeed => walkSpeed;
        public float WalkClipSpeed => walkClipSpeed;
        public WalkStyleSettings WalkStyle => walkStyle;
        public float TurnSpeed => turnSpeed;
        public float TurnAwaySpeed => turnAwaySpeed;
        public float LeaveDelay => leaveDelay;
        public BagGrabSettings BagGrab => bagGrab;
        public float ColdLimit => coldLimit;
        public float WalkStartTurnRatio => walkStartTurnRatio;
        public float ArriveDistance => arriveDistance;
        public float SlowDownDistance => slowDownDistance;
        public float SlowestSpeedRatio => slowestSpeedRatio;
        public float ApproachDepth => approachDepth;
        public float LeaveSideStep => leaveSideStep;
        public float BodyHeight => bodyHeight;
        public float BodyRadius => bodyRadius;
        public float PanelHeight => panelHeight;
        public SoundData ArriveSound => arriveSound;

        public float GroupChance => groupChance;
        public float GroupChanceStep => groupChanceStep;
        public int GroupFirstDay => groupFirstDay;
        public float GroupLastCallMinutes => groupCallHours.y * 60f;
        public float GroupRingSeconds => groupRingSeconds;
        public float GroupRetryMinutes => groupRetryMinutes;
        public MenuData GroupMenu => groupMenu;
        // 단체 손님이 걸어 나와 서기까지 걷는 시간(초). 약속한 시각에 맞춰 서게 하려고 이만큼 먼저 나타난다.
        public float ArriveWalkSeconds => riderWalkSeconds;
        // 찾으러 온 단체 손님은 메뉴 하나를 시킨 방문 손님만큼 기다린다.
        public float GroupWaitSeconds => WaitSeconds(1);

        public int RollGroupCount() => UnityEngine.Random.Range(groupCount.x, groupCount.y + 1);

        // 단체 전화가 올 시각(게임 분).
        public float RollGroupCallMinutes() => UnityEngine.Random.Range(groupCallHours.x, groupCallHours.y) * 60f;

        // 지금 전화를 받았을 때 찾으러 올 시각(게임 분).
        public float RollGroupPickupMinutes(float now, float minutesPerSecond)
        {
            var minutes = now + UnityEngine.Random.Range(groupPickupSeconds.x, groupPickupSeconds.y) * minutesPerSecond;
            return Mathf.Round(minutes / groupClockStep) * groupClockStep;
        }

        // 주문 한 건의 메뉴 수 상한. 머리 위 패널 칸이 3개다.
        public const int MaxMenusPerOrder = 3;

        // 개발자 패널용 한 건. 메뉴 개수는 menuCountWeights로 뽑는다. level까지 열린 메뉴만 나온다.
        // 손님이 시키는 메뉴 전체(정산 화면의 해금 알림).
        public IEnumerable<MenuData> Menus => menus.ConvertAll(m => m.Menu);

        public List<MenuData> RollOrder(int level) => RollMenus(RollMenuCount(), level);

        // 메뉴 개수 확률로 1~MaxMenusPerOrder개 중 하나를 뽑는다.
        public int RollMenuCount() => Mathf.Clamp(Pick(Mathf.Min(menuCountWeights.Length, MaxMenusPerOrder), i => menuCountWeights[i]) + 1, 1, MaxMenusPerOrder);

        // level까지 열린 메뉴 중에서 가중치로 count개를 하나씩 뽑는다. 같은 메뉴가 겹칠 수 있고, 겹친 것은 나란히 붙인다.
        private List<MenuData> RollMenus(int count, int level)
        {
            var order = new List<MenuData>();
            for (var n = 0; n < count; n++)
            {
                var index = Pick(menus.Count, i => menus[i].Menu != null && menus[i].Menu.UnlockLevel <= level ? menus[i].Weight : 0f);
                if (index < 0 || menus[index].Menu == null) continue;
                var same = order.LastIndexOf(menus[index].Menu);
                order.Insert(same >= 0 ? same + 1 : order.Count, menus[index].Menu);
            }
            return order;
        }

        // 그날 주문 계획. openMinutes부터 마지막 주문 시각까지를 건수만큼 똑같은 칸으로 나누고, 칸마다 한 건을 가운데쯤에 둬서 한꺼번에 몰리지 않게 한다.
        // 첫 건은 방문 손님이고, 나머지 중 서로 붙지 않는 무작위 건이 배달이다. 앞 건과 maxOrderGapMinutes 넘게 벌어지면 그만큼만 떨어지게 당긴다. 기사가 문 닫은 뒤에 도착할 늦은 건은 배달로 뽑지 않는다. secondsLeft는 openMinutes부터 문 닫을 때까지의 현실 초다.
        // overlapFromDay일차부터는 이렇게 나눈 건이 모두 방문 손님이고, 배달은 따로 정해 방문 손님과 겹칠 수 있다.
        public List<PlannedOrder> PlanDay(int day, float openMinutes, int level, float closeMinutes, float secondsLeft)
        {
            var orderCount = day == 2 && secondDayOrders > 0 ? secondDayOrders : Mathf.Max(1, UnityEngine.Random.Range(dailyOrders.x, dailyOrders.y + 1));
            var plan = new List<PlannedOrder>();
            var canDeliver = new List<PlannedOrder>();
            var slot = Mathf.Max(0f, lastOrderHour * 60f - openMinutes) / orderCount;
            for (var i = 0; i < orderCount; i++)
            {
                var length = i == 0 ? Mathf.Min(slot, firstGuestWithinMinutes) : slot;
                var minutes = openMinutes + slot * i + length * RollInSlot();
                if (day < overlapFromDay && i > 0) minutes = Mathf.Min(minutes, plan[i - 1].Minutes + maxOrderGapMinutes);
                var order = new PlannedOrder { Minutes = minutes };
                order.Menus.AddRange(RollMenus(RollMenuCount(), level));
                plan.Add(order);
                var latest = closeMinutes - (closeMinutes - openMinutes) * (RiderDispatchSeconds(order.Menus.Count) + riderWalkSeconds) / Mathf.Max(1f, secondsLeft);
                if (i > 0 && order.Minutes <= latest) canDeliver.Add(order);
            }
            if (day >= overlapFromDay)
            {
                AddDeliveries(plan, openMinutes, level, closeMinutes, secondsLeft);
                return plan;
            }
            if (day == 2 && secondDayOrders > 0) TrimFoods(plan, secondDayFoods - groupCount.y);
            for (var left = Mathf.RoundToInt(orderCount * deliveryShare); left > 0 && canDeliver.Count > 0; left--)
            {
                var pick = canDeliver[UnityEngine.Random.Range(0, canDeliver.Count)];
                pick.Delivery = true;
                // 배달이 잇달아 오면 가게가 빈 것처럼 보이므로, 앞뒤 건은 배달로 뽑지 않는다.
                var at = plan.IndexOf(pick);
                canDeliver.RemoveAll(o => Mathf.Abs(plan.IndexOf(o) - at) <= 1);
            }
            return plan;
        }

        // 배달 건도 방문 손님처럼 하루를 건수만큼 똑같은 칸으로 나눠 칸마다 한 건씩 둔다. 방문 손님과는 겹칠 수 있고, 배달끼리는 deliveryGapSeconds 넘게 떨어진다.
        private void AddDeliveries(List<PlannedOrder> plan, float openMinutes, int level, float closeMinutes, float secondsLeft)
        {
            var perSecond = (closeMinutes - openMinutes) / Mathf.Max(1f, secondsLeft);
            var gap = deliveryGapSeconds * perSecond;
            // 메뉴가 가장 많은 건도 문 닫기 전에 기사가 올 수 있는 시각까지만 띄운다.
            var last = Mathf.Min(lastOrderHour * 60f, closeMinutes - (RiderDispatchSeconds(MaxMenusPerOrder) + riderWalkSeconds) * perSecond);
            var room = last - openMinutes;
            if (room <= 0f) return;
            var count = Mathf.Min(UnityEngine.Random.Range(dailyDeliveries.x, dailyDeliveries.y + 1), 1 + Mathf.FloorToInt(room / gap));
            var slot = room / count;
            var before = float.NegativeInfinity;
            for (var i = 0; i < count; i++)
            {
                before = Mathf.Max(before + gap, openMinutes + slot * (i + RollInSlot()));
                var order = new PlannedOrder { Minutes = before, Delivery = true };
                order.Menus.AddRange(RollMenus(RollMenuCount(), level));
                plan.Add(order);
            }
            plan.Sort((a, b) => a.Minutes.CompareTo(b.Minutes));
        }

        // 음식 수 합이 limit를 넘지 않을 때까지 메뉴가 가장 많은 건에서 하나씩 뺀다. 건마다 하나는 남긴다.
        private static void TrimFoods(List<PlannedOrder> plan, int limit)
        {
            while (true)
            {
                var total = 0;
                PlannedOrder biggest = null;
                foreach (var order in plan)
                {
                    total += order.Menus.Count;
                    if (biggest == null || order.Menus.Count > biggest.Menus.Count) biggest = order;
                }
                if (total <= limit || biggest == null || biggest.Menus.Count <= 1) return;
                biggest.Menus.RemoveAt(biggest.Menus.Count - 1);
            }
        }

        // 칸 안의 자리(0~1). 바닥을 높인 정규분포라 가운데가 가장 잦고, 양 끝은 그 1/slotPeak쯤이다.
        private float RollInSlot()
        {
            while (true)
            {
                var x = UnityEngine.Random.value;
                var z = (x * 2f - 1f) / slotSpread;
                if (UnityEngine.Random.value * slotPeak <= 1f + (slotPeak - 1f) * Mathf.Exp(-0.5f * z * z)) return x;
            }
        }

        // 그날 계획의 방문 손님 사이 최소 간격(게임 분). 방문 손님 평균 간격의 walkInGapShare배다.
        public float WalkInGapMinutes(IReadOnlyList<PlannedOrder> plan, float openMinutes)
        {
            var walkIns = 0;
            foreach (var order in plan)
                if (!order.Delivery) walkIns++;
            if (walkIns == 0) return 0f;
            return Mathf.Max(0f, lastOrderHour * 60f - openMinutes) / walkIns * walkInGapShare;
        }

        public float WaitSeconds(int menuCount) => waitBaseSeconds + waitPerMenuSeconds * menuCount;

        // 배달 주문 전체 시간은 방문 손님 기다리는 시간의 riderTimeShare배다. 그중 dispatchShare가 배차, 나머지가 기사가 서서 기다리는 시간이다.
        public float RiderDispatchSeconds(int menuCount) => WaitSeconds(menuCount) * riderTimeShare * dispatchShare;

        // 지금 수락한 주문의 배차 시간. 문 닫기 전에 도착하면 그대로고, 넘기면 남은 시간 안에서 lateRiderSpread만큼 흩트려 앞당긴다.
        public float RiderDispatchSeconds(int menuCount, float secondsLeft)
        {
            var normal = RiderDispatchSeconds(menuCount);
            var latest = Mathf.Max(0f, secondsLeft - riderWalkSeconds);
            return normal <= latest ? normal : latest * UnityEngine.Random.Range(1f - lateRiderSpread, 1f);
        }

        // 밀린 배달 주문을 지금 띄워도 만들 시간이 있는지.
        public bool CanStillDeliver(int menuCount, float secondsLeft) => secondsLeft - riderWalkSeconds >= RiderDispatchSeconds(menuCount) * minDispatchShare;

        // 다 된 봉투가 놓인 뒤 기사가 출발하기까지의 초. 부를 때마다 새로 뽑는다.
        public float EarlyRiderSeconds => UnityEngine.Random.Range(earlyRider.x, earlyRider.y);

        public float RiderWaitSeconds(int menuCount) => WaitSeconds(menuCount) * riderTimeShare * (1f - dispatchShare);

        // 가중치 비율로 칸 하나를 고른다. 가중치가 모두 0이면 첫 칸이다.
        private static int Pick(int count, Func<int, float> weightOf)
        {
            if (count <= 0) return -1;
            var total = 0f;
            for (var i = 0; i < count; i++) total += Mathf.Max(0f, weightOf(i));
            if (total <= 0f) return 0;
            var roll = UnityEngine.Random.value * total;
            for (var i = 0; i < count; i++)
            {
                roll -= Mathf.Max(0f, weightOf(i));
                if (roll <= 0f) return i;
            }
            return count - 1;
        }
    }
}
