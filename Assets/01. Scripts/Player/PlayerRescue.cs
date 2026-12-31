// 맵 아래에 넓게 깐 트리거. 맵 밖으로 떨어진 플레이어를 뒷마당으로 되돌린다. Esc 메뉴의 탈출 버튼도 이것을 부른다
using System.Collections;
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
        [Tooltip("퇴근할 때와 같은 검은 화면을 쓴다.")]
        [SerializeField] private Settlement settlement;
        [Tooltip("다 어두워진 채로 머무는 시간(초).")]
        [SerializeField] private float blackSeconds = 0.3f;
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

        // 화면을 어둡게 한 동안 옮기고 다시 밝힌다. 그동안 조작과 떨어지기를 멈춘다.
        private IEnumerator Run()
        {
            busy = true;
            controller.Frozen = true;
            yield return settlement.Fade(0f, 1f);
            var to = trip.Entrance != null ? trip.Entrance : point;
            controller.Teleport(FreeSpot(to.position), to.eulerAngles.y);
            yield return new WaitForSeconds(blackSeconds);
            yield return settlement.Fade(1f, 0f);
            controller.Frozen = false;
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
