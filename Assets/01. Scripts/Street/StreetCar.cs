// 거리를 지나가는 차 한 대의 자리와 방향, 바퀴 회전을 맡는 MonoBehaviour
using UnityEngine;

namespace Dosirak.Street
{
    public class StreetCar : MonoBehaviour
    {
        [Tooltip("앞바퀴 축들. 굴러가면서 길이 꺾이는 쪽으로 돌아간다.")]
        [SerializeField] private Transform[] frontWheels;
        [Tooltip("뒷바퀴 축들. 굴러가기만 한다.")]
        [SerializeField] private Transform[] rearWheels;
        [Tooltip("바퀴 반지름(m).")]
        [SerializeField] private float wheelRadius = 0.32f;
        [Tooltip("차 가운데에서 앞바퀴 축까지의 거리(m).")]
        [SerializeField] private float frontAxle = 1.42f;
        [Tooltip("차 가운데에서 뒷바퀴 축까지의 거리(m).")]
        [SerializeField] private float rearAxle = 1.4f;

        public float FrontAxle => frontAxle;
        public float RearAxle => rearAxle;

        // 두 바퀴 축을 길 위의 점에 놓는다. heading은 앞바퀴가 향하는 쪽, distance는 지금까지 달린 거리다.
        public void Place(Vector3 front, Vector3 rear, Vector3 heading, float distance)
        {
            var forward = (front - rear).normalized;
            transform.localPosition = rear + forward * rearAxle;
            transform.localRotation = Quaternion.LookRotation(forward);
            var spin = Quaternion.Euler(distance / wheelRadius * Mathf.Rad2Deg % 360f, 0f, 0f);
            var steer = Quaternion.Euler(0f, Vector3.SignedAngle(forward, heading, Vector3.up), 0f);
            foreach (var wheel in frontWheels) wheel.localRotation = steer * spin;
            foreach (var wheel in rearWheels) wheel.localRotation = spin;
        }
    }
}
