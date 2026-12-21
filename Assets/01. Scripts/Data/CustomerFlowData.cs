// 손님이 오고 주문하고 떠나는 루프의 모든 수치(간격, 메뉴 확률, 기다리는 시간, 배달 주문, 걷기)를 담는 데이터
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

    [CreateAssetMenu(menuName = "Dosirak/Customer Flow")]
    public class CustomerFlowData : ScriptableObject
    {
        [Header("오는 간격")]
        [Tooltip("시작한 뒤 첫 손님이 나타날 때까지 초.")]
        [SerializeField] private float firstDelay = 3f;
        [Tooltip("손님이 나타난 뒤 다음 손님이 나타날 때까지 초(최소, 최대). 그때 빈 줄 자리가 없거나 손님을 받지 않는 중이면 더 기다린다.")]
        [SerializeField] private Vector2 spawnInterval = new Vector2(3f, 6f);
        [Tooltip("손님 모습. 하나를 무작위로 고른다.")]
        [SerializeField] private List<GameObject> customerPrefabs = new List<GameObject>();

        [Header("주문")]
        [Tooltip("주문할 수 있는 메뉴와 뽑힐 가중치.")]
        [SerializeField] private List<MenuChance> menus = new List<MenuChance>();
        [Tooltip("주문 메뉴 개수별 가중치. 첫 칸이 1개, 둘째가 2개, 셋째가 3개다. 패널 칸이 3개라 3개까지만 쓴다.")]
        [SerializeField] private List<float> menuCountWeights = new List<float> { 6f, 3f, 1f };

        [Header("기다리는 시간")]
        [Tooltip("메뉴 개수와 상관없이 기본으로 기다리는 초.")]
        [SerializeField] private float waitBaseSeconds = 60f;
        [Tooltip("메뉴 하나마다 더 기다리는 초.")]
        [SerializeField] private float waitPerMenuSeconds = 35f;

        [Header("배달")]
        [Tooltip("영업을 시작한 뒤 첫 배달 주문이 포스기에 들어올 때까지 초.")]
        [SerializeField] private float deliveryFirstDelay = 20f;
        [Tooltip("배달 주문 하나를 수락, 거절하거나 놓친 뒤 다음 주문이 들어올 때까지 초(최소, 최대). 그때 배달 칸이 꽉 찼거나 손님을 받지 않는 중이면 더 기다린다.")]
        [SerializeField] private Vector2 deliveryInterval = new Vector2(40f, 90f);
        [Tooltip("포스기에 뜬 주문을 수락할 수 있는 시간(초). 넘기면 놓친 주문이다.")]
        [SerializeField] private float acceptSeconds = 40f;
        [Tooltip("배달 주문 전체 시간(수락부터 기사가 떠날 때까지)이 같은 메뉴를 시킨 방문 손님의 기다리는 시간에서 차지하는 비율.")]
        [Range(0f, 1f)] [SerializeField] private float riderTimeShare = 0.9f;
        [Tooltip("배달 주문 전체 시간 중 배차(수락 뒤 기사가 가게에 나타날 때까지, 주문 내역에 배차 중으로 보임)가 차지하는 비율. 나머지는 기사가 배달 칸에 선 뒤 기다리는 시간이다.")]
        [Range(0f, 1f)] [SerializeField] private float dispatchShare = 0.8f;
        [Tooltip("배달 기사 모습. 비워 두면 손님 모습에서 고른다.")]
        [SerializeField] private List<GameObject> riderPrefabs = new List<GameObject>();

        [Header("걷기")]
        [Tooltip("걷는 속도(m/초).")]
        [SerializeField] private float walkSpeed = 1.4f;
        [Tooltip("걷기 클립을 1배로 재생할 때 발걸음이 나아가는 속도(m/초). 클립의 루트 이동 속도에 캐릭터 크기를 곱한 값이다. 걷기 재생 빠르기를 실제 걷는 속도 / 이 값으로 맞춰 발이 미끄러지지 않게 한다.")]
        [SerializeField] private float walkClipSpeed = 1.91f;
        [Tooltip("도는 속도(도/초).")]
        [SerializeField] private float turnSpeed = 180f;
        [Tooltip("나갈 때 제자리에서 뒤도는 속도(도/초). 서 있는 채로 재빨리 돈다.")]
        [SerializeField] private float turnAwaySpeed = 400f;
        [Tooltip("주문한 것을 다 받은 뒤 카운터에 서 있다가 돌아서기까지의 시간(초).")]
        [SerializeField] private float leaveDelay = 1f;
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

        [Header("몸")]
        [Tooltip("봉투를 건넬 때 조준되는 충돌 캡슐 높이(m).")]
        [SerializeField] private float bodyHeight = 1.7f;
        [Tooltip("충돌 캡슐 반지름(m).")]
        [SerializeField] private float bodyRadius = 0.25f;

        [Header("주문 패널")]
        [Tooltip("손님 발밑에서 패널 가운데까지 높이(m).")]
        [SerializeField] private float panelHeight = 2.15f;

        public float FirstDelay => firstDelay;
        public Vector2 SpawnInterval => spawnInterval;
        public IReadOnlyList<GameObject> CustomerPrefabs => customerPrefabs;
        public float WaitBaseSeconds => waitBaseSeconds;
        public float WaitPerMenuSeconds => waitPerMenuSeconds;
        public float DeliveryFirstDelay => deliveryFirstDelay;
        public Vector2 DeliveryInterval => deliveryInterval;
        public float AcceptSeconds => acceptSeconds;
        public IReadOnlyList<GameObject> RiderPrefabs => riderPrefabs.Count > 0 ? riderPrefabs : customerPrefabs;
        public float WalkSpeed => walkSpeed;
        public float WalkClipSpeed => walkClipSpeed;
        public float TurnSpeed => turnSpeed;
        public float TurnAwaySpeed => turnAwaySpeed;
        public float LeaveDelay => leaveDelay;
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

        // 개수 가중치로 몇 개를 시킬지 정하고, 메뉴 가중치로 하나씩 뽑는다. 같은 메뉴가 겹칠 수 있다.
        public List<MenuData> RollOrder()
        {
            var order = new List<MenuData>();
            var count = Pick(Mathf.Min(menuCountWeights.Count, 3), i => menuCountWeights[i]) + 1;
            for (var n = 0; n < count; n++)
            {
                var index = Pick(menus.Count, i => menus[i].Menu != null ? menus[i].Weight : 0f);
                if (index >= 0 && menus[index].Menu != null) order.Add(menus[index].Menu);
            }
            return order;
        }

        public float WaitSeconds(int menuCount) => waitBaseSeconds + waitPerMenuSeconds * menuCount;

        // 배달 주문 전체 시간은 방문 손님 기다리는 시간의 riderTimeShare배다. 그중 dispatchShare가 배차, 나머지가 기사가 서서 기다리는 시간이다.
        public float RiderDispatchSeconds(int menuCount) => WaitSeconds(menuCount) * riderTimeShare * dispatchShare;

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
