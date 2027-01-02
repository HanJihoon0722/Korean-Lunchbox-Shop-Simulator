// 맵 아래에 넓게 깐 트리거. 맵 밖으로 떨어진 플레이어를 뒷마당으로 되돌린다. Esc 메뉴의 탈출 버튼도 이것을 부른다
using System.Collections;
using Dosirak.Dishes;
using Dosirak.Orders;
using UnityEngine;

namespace Dosirak.Player
{
    public class PlayerRescue : MonoBehaviour
    {
        [SerializeField] private PlayerController controller;
        [Tooltip("되돌아올 뒷마당 자리.")]
        [SerializeField] private Transform point;
        [Tooltip("스토리 배달로 건물에 가 있으면 뒷마당 대신 그 건물의 입구로 되돌린다.")]
        [SerializeField] private StoryTrip trip;
        [Tooltip("설거지 알바를 하는 중이면 그 방의 입구로 되돌린다.")]
        [SerializeField] private DishJob job;
        [Tooltip("퇴근할 때와 같은 검은 화면을 쓴다.")]
        [SerializeField] private Settlement settlement;
        [Tooltip("자리가 물건으로 막혔을 때 둘레에서 빈 곳을 찾는 간격과 가장 먼 거리(m).")]
        [SerializeField] private float searchStep = 0.6f;
        [SerializeField] private float searchRadius = 2.4f;

        private bool busy;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == controller.gameObject) Rescue();
        }

        public void Rescue()
        {
            if (!busy) StartCoroutine(Run());
        }

        // 화면이 다 어두워진 순간 옮기고 다시 밝힌다. 그동안에도 플레이어는 멈추지 않고 움직인다.
        private IEnumerator Run()
        {
            busy = true;
            yield return settlement.Fade(0f, 1f);
            var to = trip.Entrance != null ? trip.Entrance : job.Working ? job.Entrance : point;
            controller.Teleport(FreeSpot(to.position), to.eulerAngles.y);
            yield return settlement.Fade(1f, 0f);
            busy = false;
        }

        // 가까운 곳부터 여덟 방향으로 넓혀 가며 서 있을 수 있는 자리를 찾는다. 없으면 원래 자리다.
        private Vector3 FreeSpot(Vector3 from)
        {
            if (controller.CanStandAt(from)) return from;
            for (var r = searchStep; r <= searchRadius + 0.01f; r += searchStep)
                for (var i = 0; i < 8; i++)
                {
                    var at = from + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * r;
                    if (controller.CanStandAt(at)) return at;
                }
            return from;
        }
    }
}
