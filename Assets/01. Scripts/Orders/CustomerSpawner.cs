// 시간 간격을 두고 손님을 한 명씩 등장 점에 만들어 주문을 정해 주는 스포너
using System.Collections;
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
        [Tooltip("손님이 걸어와 서는 자리. 앞 방향이 손님이 바라볼 쪽(카운터)이다.")]
        [SerializeField] private Transform counterPoint;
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

        public OrderCustomer Current { get; private set; }
        // 새 손님을 만들어 주문을 정한 직후.
        public event System.Action<OrderCustomer> Spawned;

        // 그날 만든 손님 수. 손님 번호로 쓴다.
        private int count;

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
            if (Current != null) Destroy(Current.gameObject);
            Current = null;
            count = 0;
        }

        private void OnOpened() => StartCoroutine(SpawnAfter(flow.FirstDelay));

        private void Spawn()
        {
            var prefabs = flow.CustomerPrefabs;
            if (prefabs.Count == 0) return;
            var body = Instantiate(prefabs[Random.Range(0, prefabs.Count)], spawnPoint.position, spawnPoint.rotation);
            body.name = "손님";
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
            var customer = body.AddComponent<OrderCustomer>();
            if (panelPrefab != null)
            {
                var panel = Instantiate(panelPrefab, body.transform);
                panel.transform.localPosition = Vector3.up * flow.PanelHeight;
                panel.Bind(customer);
            }
            customer.Left += OnLeft;
            if (ledger != null) customer.Served += ledger.RecordSale;
            if (reputation != null) customer.Finished += reputation.Record;
            customer.Number = ++count;
            customer.Begin(flow, flow.RollOrder(), counterPoint, exitPoint);
            Current = customer;
            Spawned?.Invoke(customer);
        }

        private void OnLeft(OrderCustomer customer)
        {
            if (Current == customer) Current = null;
            StartCoroutine(SpawnAfter(Random.Range(flow.SpawnInterval.x, flow.SpawnInterval.y)));
        }

        // 기다린 뒤 손님을 받지 않는 중이면 다시 받을 때까지 기다렸다가 만든다.
        private IEnumerator SpawnAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            while (!day.Accepting) yield return null;
            Spawn();
        }
    }
}
