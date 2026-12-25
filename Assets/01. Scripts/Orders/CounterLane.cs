// 카운터 줄 하나. 줄 자리에 손님을 앞부터 세우고, 상판 위 봉투 놓을 자리에 놓인 봉투를 맨 앞 손님에게 넘긴다. 배달 칸은 영수증 번호가 맞는 기사에게 넘긴다
using System.Collections;
using System.Collections.Generic;
using Dosirak.Cooking;
using UnityEngine;

namespace Dosirak.Orders
{
    public class CounterLane : MonoBehaviour
    {
        [Tooltip("줄 자리. 첫 칸이 카운터 바로 앞이고 뒤로 갈수록 멀다. 앞 방향이 손님이 바라볼 쪽(카운터)이다.")]
        [SerializeField] private Transform[] spots;
        [Tooltip("봉투 놓을 자리의 가운데(상판 윗면). 충돌체는 두지 않는다.")]
        [SerializeField] private Transform dropZone;
        [Tooltip("봉투 놓을 자리 상자 크기(m). 봉투 바닥이 이 상자에 닿으면 놓인 것으로 본다.")]
        [SerializeField] private Vector3 dropSize = new Vector3(0.45f, 0.3f, 0.35f);
        [Tooltip("앞사람이 떠나기 시작한 뒤 뒷사람이 앞으로 걸어 나오기까지 초. 떠나는 사람과 엇갈리지 않게 한다.")]
        [SerializeField] private float stepUpDelay = 0.8f;
        [Tooltip("봉투를 들고 봉투 놓을 자리 상자 가장자리에서 이만큼(m) 안을 가리키면 자리 가운데로 맞춰 놓는다.")]
        [SerializeField] private float snapMargin = 0.12f;
        [Tooltip("맞춰 놓을 때 놓을 자리와 상판 윗면의 높이 차이 허용치(m).")]
        [SerializeField] private float snapHeight = 0.05f;
        [Tooltip("배달 칸. 켜면 봉투를 가운데로 맞추지 않고, 영수증을 붙인 봉투만 그 번호의 기사(줄 어디에 서 있든)에게 넘긴다.")]
        [SerializeField] private bool matchReceipt;

        [Tooltip("바로 옆에 사람이 서는 다른 줄. 봉투 앞으로 옮겨 설 때 그 줄 맨 앞사람도 피한다.")]
        [SerializeField] private CounterLane beside;
        [Tooltip("봉투 앞으로 옮겨 설 때 두 사람 사이의 거리(m).")]
        [SerializeField] private float besideGap = 0.6f;

        private readonly List<OrderCustomer> queue = new List<OrderCustomer>();
        private readonly Collider[] hits = new Collider[16];
        // 배달 칸 상판에 올라가 온도를 붙잡아 둔 봉투. 상판을 떠나면 다시 식게 한다.
        private readonly List<TakeoutBag> warmBags = new List<TakeoutBag>();
        private readonly List<TakeoutBag> onTop = new List<TakeoutBag>();

        public int Count => queue.Count;
        public Transform DropZone => dropZone;
        public bool HasRoom => queue.Count < spots.Length;
        public Transform FrontSpot => spots[0];
        // 다음 손님이 설 자리. 다 찼으면 맨 뒤 자리다.
        public Transform NextSpot => spots[Mathf.Min(queue.Count, spots.Length - 1)];

        // at에 놓인 봉투를 집으려고 설 자리. 봉투 바로 앞이고, 카운터에 이미 선 사람과 겹치면 봉투가 오른손 쪽에 오게 옆으로 비킨다.
        public Vector3 StandFor(OrderCustomer who, Vector3 at)
        {
            var front = spots[0];
            float Along(Vector3 p) => Vector3.Dot(p - front.position, front.right);
            var bag = Along(at);
            var taken = new List<float>();
            var others = new List<OrderCustomer>(queue);
            if (beside != null) others.AddRange(beside.queue);
            foreach (var other in others)
                if (other != null && other != who && other.IsStanding && Vector3.Dot(front.position - other.transform.position, front.forward) < 0.4f) taken.Add(Along(other.transform.position));
            bool Free(float x) => taken.TrueForAll(t => Mathf.Abs(x - t) > besideGap - 0.01f);
            var stand = bag;
            if (!Free(stand))
            {
                var near = taken.Find(t => Mathf.Abs(bag - t) < besideGap);
                var right = near + besideGap;
                stand = near - besideGap;
                if (Free(right) && (bag > near + 0.15f || !Free(stand))) stand = right;
            }
            return front.position + front.right * stand;
        }

        // 손님을 맨 뒤 빈자리에 세운다.
        public void Join(OrderCustomer customer)
        {
            queue.Add(customer);
            customer.Departing += OnDeparting;
            customer.Lane = this;
            customer.MoveTo(spots[queue.Count - 1]);
        }

        // 놓을 자리(물건 바닥 가운데)가 봉투 놓을 자리 근처이고 자리에 다른 물건이 없으면, 높이는 그대로 두고 가로 자리만 가운데로 맞춘다.
        public bool TrySnap(Vector3 position, Item held, out Vector3 snapped)
        {
            snapped = position;
            if (dropZone == null || matchReceipt) return false;
            var local = Quaternion.Inverse(dropZone.rotation) * (position - dropZone.position);
            if (Mathf.Abs(local.x) > dropSize.x * 0.5f + snapMargin || Mathf.Abs(local.z) > dropSize.z * 0.5f + snapMargin || Mathf.Abs(local.y) > snapHeight) return false;
            var count = Physics.OverlapBoxNonAlloc(dropZone.position + Vector3.up * dropSize.y * 0.5f, dropSize * 0.5f, hits, dropZone.rotation, ~0, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
                if (hits[i].GetComponentInParent<Item>() is Item other && other != held) return false;
            snapped = dropZone.position + dropZone.rotation * new Vector3(0f, local.y, 0f);
            return true;
        }

        public void Clear()
        {
            StopAllCoroutines();
            queue.Clear();
        }

        private void OnDeparting(OrderCustomer customer)
        {
            customer.Departing -= OnDeparting;
            if (queue.Remove(customer)) StartCoroutine(StepUpAfter(stepUpDelay));
        }

        private IEnumerator StepUpAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            for (var i = 0; i < queue.Count; i++)
                if (queue[i] != null) queue[i].MoveTo(spots[i]);
        }

        private void Update()
        {
            // 다음 날로 넘어가며 지워진 손님은 떠난다는 알림 없이 사라진다.
            queue.RemoveAll(c => c == null);
            if (matchReceipt)
            {
                HoldWarm();
                foreach (var rider in queue) rider.ReadyBag = onTop.Find(b => b.Receipt != null && b.Receipt.Number == rider.Number);
            }
            if (queue.Count == 0 || dropZone == null) return;
            var front = queue[0];
            if (!matchReceipt && (!front.IsStanding || front.Spot != spots[0])) return;
            var count = Physics.OverlapBoxNonAlloc(dropZone.position + Vector3.up * dropSize.y * 0.5f, dropSize * 0.5f, hits, dropZone.rotation, ~0, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var item = hits[i].GetComponent<Item>();
                if (item == null || item.InHand || item.transform.parent != null || !item.TryGetComponent<TakeoutBag>(out var bag)) continue;
                if (!matchReceipt)
                {
                    front.TakeFrom(item);
                    return;
                }
                if (bag.Receipt == null) continue;
                var rider = queue.Find(c => c.IsStanding && c.Number == bag.Receipt.Number);
                if (rider == null) continue;
                // 손이 닿지 않으면 먼저 봉투 앞까지 걸어간다.
                if (rider.CanReach(item.transform.position)) rider.TakeFrom(item);
                else rider.StepTo(StandFor(rider, item.transform.position));
                return;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (dropZone == null) return;
            Gizmos.matrix = Matrix4x4.TRS(dropZone.position + Vector3.up * dropSize.y * 0.5f, dropZone.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, dropSize);
        }

        // 배달 칸 상판에 놓인 봉투는 놓인 순간 온도를 그대로 둔다. 기사가 늦게 와도 식지 않는다. 다시 들어 올리면 그때부터 식는다.
        private void HoldWarm()
        {
            onTop.Clear();
            if (dropZone != null)
            {
                var count = Physics.OverlapBoxNonAlloc(dropZone.position + Vector3.up * dropSize.y * 0.5f, dropSize * 0.5f, hits, dropZone.rotation, ~0, QueryTriggerInteraction.Ignore);
                for (var i = 0; i < count; i++)
                {
                    var item = hits[i].GetComponent<Item>();
                    if (item == null || item.InHand || item.transform.parent != null || !item.TryGetComponent<TakeoutBag>(out var bag) || onTop.Contains(bag)) continue;
                    onTop.Add(bag);
                }
            }
            foreach (var bag in warmBags)
                if (bag != null && !onTop.Contains(bag)) bag.KeepFoodsWarm = false;
            warmBags.Clear();
            foreach (var bag in onTop)
            {
                if (!bag.KeepFoodsWarm) bag.KeepFoodsWarm = true;
                warmBags.Add(bag);
            }
        }
    }
}
