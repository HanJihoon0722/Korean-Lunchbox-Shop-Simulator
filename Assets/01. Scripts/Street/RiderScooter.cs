// 배달 기사의 스쿠터 한 대. 길을 따라 달릴 때의 자리와 기울기, 뒤 음식 통 뚜껑, 기사가 앉고 잡고 딛는 자리를 맡는 MonoBehaviour
using System.Collections.Generic;
using Dosirak.Audio;
using Dosirak.Data;
using UnityEngine;

namespace Dosirak.Street
{
    [RequireComponent(typeof(StreetCar))]
    public class RiderScooter : MonoBehaviour
    {
        [Tooltip("앉았을 때 골반 뼈가 올 자리.")]
        [SerializeField] private Transform seat;
        [SerializeField] private Transform leftGrip;
        [SerializeField] private Transform rightGrip;
        [SerializeField] private Transform leftFoot;
        [SerializeField] private Transform rightFoot;
        [Tooltip("음식 통 뚜껑. 축은 안장 쪽 위 모서리다.")]
        [SerializeField] private Transform lid;
        [Tooltip("뚜껑을 다 열었을 때 각도(도).")]
        [SerializeField] private float lidAngle = -100f;
        [Tooltip("뚜껑을 여닫을 때 손으로 잡는 자리.")]
        [SerializeField] private Transform lidHandle;
        [Tooltip("봉투를 넣어 둘 통 안쪽 바닥.")]
        [SerializeField] private Transform boxFloor;
        [Tooltip("모퉁이를 돌 때 가장 많이 기우는 각도(도).")]
        [SerializeField] private float maxLean = 14f;
        [Tooltip("길이 1m에 1도 꺾일 때 기우는 각도(도). 빠르기에도 비례한다.")]
        [SerializeField] private float leanPerBend = 0.12f;
        [Tooltip("시동을 거는 소리와, 시동이 걸려 있는 동안 되풀이하는 소리.")]
        [SerializeField] private SoundData startSound;
        [SerializeField] private SoundLoop engineLoop;
        [Tooltip("시동 거는 소리를 튼 뒤 걸려 있는 소리가 이어 나기까지의 시간(초).")]
        [SerializeField] private float startSeconds = 1.3f;

        private StreetCar body;
        private float lean;

        // 시동이 걸린 채 길에 있는 스쿠터들. 행인이 비켜 간다.
        public static readonly List<RiderScooter> Running = new List<RiderScooter>();

        public float StartSeconds => startSeconds;

        public Transform Seat => seat;
        public Transform LeftGrip => leftGrip;
        public Transform RightGrip => rightGrip;
        public Transform LeftFoot => leftFoot;
        public Transform RightFoot => rightFoot;
        public Transform LidHandle => lidHandle;
        public Transform BoxFloor => boxFloor;

        private void Awake() => body = GetComponent<StreetCar>();

        private void OnDisable() => Running.Remove(this);

        // 시동 거는 소리를 한 번 낸다. 걸린 뒤에는 SetEngine(true)를 부른다.
        public void PlayStart()
        {
            if (startSound != null) startSound.Play(transform.position);
        }

        // 시동이 걸려 있는 소리를 켜고 끈다.
        public void SetEngine(bool on)
        {
            if (engineLoop != null) engineLoop.Amount = on ? 1f : 0f;
            Running.Remove(this);
            if (on) Running.Add(this);
        }

        // 길 시작에서 distance만큼 간 곳에 놓는다. speed(m/초)가 클수록 모퉁이에서 안쪽으로 더 기운다.
        public void Place(StreetPath path, float distance, float speed)
        {
            var front = path.PointAt(distance + body.FrontAxle);
            var rear = path.PointAt(distance - body.RearAxle);
            body.Place(front, rear, front - rear, distance);
            var bend = Vector3.SignedAngle(path.PointAt(distance) - path.PointAt(distance - 1f), path.PointAt(distance + 1f) - path.PointAt(distance), Vector3.up);
            lean = Mathf.Lerp(lean, Mathf.Clamp(-bend * speed * leanPerBend, -maxLean, maxLean), Time.deltaTime * 6f);
            transform.rotation *= Quaternion.Euler(0f, 0f, lean);
        }

        // 뚜껑을 0(닫힘)에서 1(열림)까지 연다.
        public void SetLid(float open) => lid.localRotation = Quaternion.Euler(lidAngle * Mathf.SmoothStep(0f, 1f, open), 0f, 0f);
    }
}
