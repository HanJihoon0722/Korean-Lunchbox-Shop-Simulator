// 영업을 시작할 때 그날 주문 계획(건수, 메뉴, 시각)을 세우고, 방문 손님 건은 그 시각에 등장 점에 만들어 빈자리가 있는 가장 짧은 포장 줄에 세우며, 배달 건은 포스기에 넘기고, 포스기에서 수락한 배달 주문의 기사를 배달 칸 줄에 세우는 스포너
using System.Collections;
using System.Collections.Generic;
using Dosirak.Data;
using UnityEngine;

namespace Dosirak.Orders
{
    public class CustomerSpawner : MonoBehaviour
    {
        [SerializeField] private CustomerFlowData flow;
        [Tooltip("영업 상태. 영업을 시작해야 첫 손님이 오고, 손님을 받는 동안에만 다음 손님이 온다.")]
        [SerializeField] private BusinessDay day;
        [Tooltip("손님이 나타나는 자리. 앞 방향으로 처음 서 있다.")]
        [SerializeField] private Transform spawnPoint;
        [Tooltip("포장 손님이 서는 카운터 줄.")]
        [SerializeField] private CounterLane[] lanes;
        [Tooltip("배달 기사가 서는 배달 칸 줄.")]
        [SerializeField] private CounterLane deliveryLane;
        [Tooltip("전화로 받은 단체 손님이 서는 배달 칸 옆자리. 단체 전화가 없는 씬은 비운다.")]
        [SerializeField] private CounterLane groupLane;
        [Tooltip("손님이 떠나며 걸어가 사라지는 자리.")]
        [SerializeField] private Transform exitPoint;
        [Tooltip("손님 애니메이터(걷기와 서기, Moving 값).")]
        [SerializeField] private RuntimeAnimatorController animatorController;
        [Tooltip("손님 머리 위에 붙일 주문 패널.")]
        [SerializeField] private OrderPanel panelPrefab;
        [Tooltip("그날 판 메뉴와 번 돈을 모으는 장부.")]
        [SerializeField] private DayLedger ledger;
        [Tooltip("손님 결과로 별점과 레벨을 올리고 깎는 곳.")]
        [SerializeField] private ShopReputation reputation;
        [Tooltip("이 가게 레벨까지 열린 메뉴만 손님이 시킨다. 비우면 모든 메뉴를 시킨다.")]
        [SerializeField] private ShopReputation menuLevel;

        private readonly List<OrderCustomer> customers = new List<OrderCustomer>();
        // 그날 주문 계획 중 아직 들어오지 않은 건. 이른 순이다.
        private readonly List<PlannedOrder> plan = new List<PlannedOrder>();

        // 와 있는 손님 모두(걸어오는 중과 떠나는 중 포함).
        public IReadOnlyList<OrderCustomer> Customers => customers;
        // 새 손님을 만들어 주문을 정한 직후.
        public event System.Action<OrderCustomer> Spawned;

        // 그날 만든 손님 수. 손님 번호로 쓴다.
        private int count;
        // 그날 수락한 배달 주문 수. 영수증 번호로 쓴다.
        private int deliveryCount;
        // 방문 손님 사이 최소 간격(게임 분)과 마지막 방문 손님이 들어온 시각.
        private float walkInGap;
        private float lastWalkIn = float.NegativeInfinity;

        // 튜토리얼 손님의 메뉴와 영업 시작부터 오기까지의 게임 분. 메뉴가 없으면 평소처럼 하루 계획을 세운다.
        private MenuData onlyMenu;
        private float onlyMinutes;

        // 배달 칸에 기사가 더 설 자리가 있는지. 배차 중인 기사도 자리를 차지한다.
        public bool RiderRoom => deliveryLane != null && deliveryLane.HasRoom;

        // 단체 손님이 설 자리가 비었는지. 앞 손님이 돌아서 나가기 시작하면 빈다.
        public bool GroupRoom => groupLane != null && groupLane.HasRoom;

        // 손님이 시킬 메뉴를 고를 때 쓰는 가게 레벨.
        public int MenuLevel => menuLevel != null ? menuLevel.Level : int.MaxValue;

        private void OnEnable()
        {
            day.Opened += OnOpened;
            day.DayStarted += OnDayStarted;
        }

        private void OnDisable()
        {
            day.Opened -= OnOpened;
            day.DayStarted -= OnDayStarted;
        }

        // 다음 날로 넘어가면 기다리던 손님 차례를 멈추고 남은 손님을 없앤다.
        private void OnDayStarted()
        {
            StopAllCoroutines();
            foreach (var customer in customers)
                if (customer != null) Destroy(customer.gameObject);
            customers.Clear();
            plan.Clear();
            foreach (var lane in lanes) lane.Clear();
            if (deliveryLane != null) deliveryLane.Clear();
            if (groupLane != null) groupLane.Clear();
            count = 0;
            deliveryCount = 0;
            lastWalkIn = float.NegativeInfinity;
        }

        private void OnOpened()
        {
            if (onlyMenu == null) PlanRest();
            else
            {
                plan.Clear();
                var order = new PlannedOrder { Minutes = day.Minutes + onlyMinutes };
                order.Menus.Add(onlyMenu);
                plan.Add(order);
            }
            StartCoroutine(SpawnLoop());
        }

        // 지금 시각부터의 주문 계획을 새로 세운다. 튜토리얼을 영업 중에 건너뛰면 남은 하루를 이것으로 채운다.
        public void PlanRest()
        {
            plan.Clear();
            plan.AddRange(flow.PlanDay(day.Day, day.Minutes, MenuLevel, day.CloseMinutes, day.SecondsLeft));
            walkInGap = flow.WalkInGapMinutes(plan, day.Minutes);
        }

        // 튜토리얼. 정해 두면 하루 계획 대신, 영업을 시작한 뒤 minutes분(게임 분)에 menu 하나를 시키는 손님 한 명만 온다. 배달도 없다. null이면 다음 영업부터 평소 계획이다.
        public void SetOnlyGuest(MenuData menu, float minutes)
        {
            onlyMenu = menu;
            onlyMinutes = minutes;
        }

        // 튜토리얼 손님을 시각과 상관없이 지금 들인다. 봉투를 잘못 건네 돌려보냈거나 단계를 스킵할 때 쓴다.
        public void SpawnOnlyGuest()
        {
            var lane = ShortestLane();
            if (lane == null || onlyMenu == null) return;
            plan.Clear();
            Spawn(lane, new List<MenuData> { onlyMenu });
        }

        // 시각이 된 배달 건을 하나 꺼낸다. 포스기가 주문을 띄울 수 있을 때 부른다. 너무 밀려 문 닫기 전에 만들 수 없는 건은 버린다.
        public bool TryTakeDelivery(out List<MenuData> menus)
        {
            menus = null;
            int index;
            while ((index = NextDue(true)) >= 0)
            {
                menus = plan[index].Menus;
                plan.RemoveAt(index);
                if (flow.CanStillDeliver(menus.Count, day.SecondsLeft)) return true;
            }
            return false;
        }

        // 시각이 된 건 중 가장 이른 방문 손님(delivery가 거짓) 또는 배달 건. 없으면 -1이다.
        private int NextDue(bool delivery)
        {
            for (var i = 0; i < plan.Count; i++)
            {
                if (plan[i].Minutes > day.Minutes) return -1;
                if (plan[i].Delivery == delivery) return i;
            }
            return -1;
        }

        private void Spawn(CounterLane lane, List<MenuData> menus)
        {
            var customer = Create(flow.CustomerPrefabs, "손님");
            if (customer == null) return;
            customer.Number = ++count;
            customer.Begin(flow, menus, exitPoint);
            Enter(customer, lane);
        }

        // 개발자 패널. 손님을 받지 않는 중이어도 빈 포장 줄이 있으면 바로 한 명 들인다.
        public void SpawnNow()
        {
            var lane = ShortestLane();
            if (lane != null) Spawn(lane, flow.RollOrder(MenuLevel));
        }

        // 포스기에서 수락한 배달 주문. 영수증 번호를 붙인 기사를 만들어 배달 칸 줄에 세운다. 기사는 dispatch초 뒤에 나타난다.
        public OrderCustomer SpawnRider(List<MenuData> menus, float dispatch)
        {
            if (!RiderRoom) return null;
            var rider = Create(flow.RiderPrefabs, "배달 기사");
            if (rider == null) return null;
            rider.Number = ++deliveryCount;
            rider.BeginDelivery(flow, menus, exitPoint, dispatch);
            Enter(rider, deliveryLane);
            return rider;
        }

        // 전화로 받은 단체 주문. 손님(body 모습)은 숨어 있다가 pickupMinutes(게임 분)에 배달 칸 옆에 선다.
        public OrderCustomer SpawnGroup(GameObject body, MenuData menu, int menuCount, float pickupMinutes)
        {
            var guest = Create(new[] { body }, "단체 손님");
            if (guest == null) return null;
            var order = new List<MenuData>();
            for (var i = 0; i < menuCount; i++) order.Add(menu);
            guest.BeginGroup(flow, order, exitPoint, pickupMinutes);
            Enter(guest, groupLane);
            StartCoroutine(SendGroup(guest));
            return guest;
        }

        // 약속한 시각에 카운터 앞에 서도록 걷는 시간만큼 먼저 내보낸다.
        private IEnumerator SendGroup(OrderCustomer guest)
        {
            var minutes = guest.PickupMinutes - flow.ArriveWalkSeconds * day.MinutesPerSecond;
            while (day.Minutes < minutes) yield return null;
            guest.DispatchNow();
        }

        private OrderCustomer Create(IReadOnlyList<GameObject> prefabs, string bodyName)
        {
            if (prefabs.Count == 0) return null;
            var body = Instantiate(prefabs[Random.Range(0, prefabs.Count)], spawnPoint.position, spawnPoint.rotation);
            body.name = bodyName;
            var animator = body.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                animator.runtimeAnimatorController = animatorController;
                animator.applyRootMotion = false;
            }
            // 봉투를 건넬 때 조준되도록 몸에 충돌 캡슐을 둔다.
            var capsule = body.AddComponent<CapsuleCollider>();
            capsule.center = Vector3.up * flow.BodyHeight * 0.5f;
            capsule.height = flow.BodyHeight;
            capsule.radius = flow.BodyRadius;
            return body.AddComponent<OrderCustomer>();
        }

        // 머리 위 패널을 붙이고 장부, 별점과 잇고 줄에 세운다.
        private void Enter(OrderCustomer customer, CounterLane lane)
        {
            if (panelPrefab != null)
            {
                var panel = Instantiate(panelPrefab, customer.transform);
                panel.transform.localPosition = Vector3.up * flow.PanelHeight;
                panel.Bind(customer);
            }
            customer.Left += OnLeft;
            if (ledger != null) customer.Served += ledger.RecordSale;
            if (reputation != null) customer.Finished += reputation.Record;
            customers.Add(customer);
            lane.Join(customer);
            Spawned?.Invoke(customer);
        }

        private void OnLeft(OrderCustomer customer) => customers.Remove(customer);

        // 계획의 방문 손님 건을 시각이 되면 들인다. 받지 않는 중이거나 빈 줄 자리가 없으면 생길 때까지 미룬다. 미뤄진 건은 뒤 건보다 먼저 들어온다.
        private IEnumerator SpawnLoop()
        {
            while (true)
            {
                CounterLane lane;
                int index;
                // 시각이 된 손님이 여럿이어도 앞 손님과 walkInGap 넘게 떨어져야 들어온다.
                while ((index = NextDue(false)) < 0 || !day.Accepting || day.Minutes < lastWalkIn + walkInGap || (lane = ShortestLane()) == null) yield return null;
                var menus = plan[index].Menus;
                plan.RemoveAt(index);
                lastWalkIn = day.Minutes;
                Spawn(lane, menus);
            }
        }

        // 빈자리가 있는 줄 중 가장 짧은 줄. 같으면 무작위다.
        private CounterLane ShortestLane()
        {
            CounterLane best = null;
            var ties = 0;
            foreach (var lane in lanes)
            {
                if (lane == null || !lane.HasRoom) continue;
                if (best == null || lane.Count < best.Count)
                {
                    best = lane;
                    ties = 1;
                }
                else if (lane.Count == best.Count && Random.Range(0, ++ties) == 0) best = lane;
            }
            return best;
        }
    }
}
