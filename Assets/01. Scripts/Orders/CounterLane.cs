// 카운터 줄 하나. 줄 자리에 손님을 앞부터 세우고, 상판 위 봉투 놓을 자리에 놓인 봉투를 맨 앞 손님에게 넘긴다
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

        private readonly List<OrderCustomer> queue = new List<OrderCustomer>();
        private readonly Collider[] hits = new Collider[16];

        public int Count => queue.Count;
        public bool HasRoom => queue.Count < spots.Length;

        // 손님을 맨 뒤 빈자리에 세운다.
        public void Join(OrderCustomer customer)
        {
            queue.Add(customer);
            customer.Departing += OnDeparting;
            customer.MoveTo(spots[queue.Count - 1]);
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
            if (queue.Count == 0 || dropZone == null) return;
            var front = queue[0];
            if (!front.IsStanding || front.Spot != spots[0]) return;
            var count = Physics.OverlapBoxNonAlloc(dropZone.position + Vector3.up * dropSize.y * 0.5f, dropSize * 0.5f, hits, dropZone.rotation, ~0, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var item = hits[i].GetComponent<Item>();
                if (item == null || item.InHand || item.transform.parent != null || !item.TryGetComponent<TakeoutBag>(out _)) continue;
                front.Receive(item);
                return;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (dropZone == null) return;
            Gizmos.matrix = Matrix4x4.TRS(dropZone.position + Vector3.up * dropSize.y * 0.5f, dropZone.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, dropSize);
        }
    }
}
