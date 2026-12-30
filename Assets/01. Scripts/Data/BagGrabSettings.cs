// 손님과 배달 기사가 카운터의 봉투를 집어 드는 동작의 수치 묶음
using System;
using UnityEngine;

namespace Dosirak.Data
{
    [Serializable]
    public class BagGrabSettings
    {
        [Tooltip("봉투 바닥에서 손가락을 거는 손잡이 안쪽까지의 높이(m).")]
        public float handleHeight = 0.375f;
        [Tooltip("오른쪽 어깨에서 손잡이까지 이만큼(m) 안이면 선 자리에서 집는다. 더 멀면 봉투 앞까지 걸어간 뒤에 집는다.")]
        public float reachDistance = 0.8f;
        [Tooltip("앞사람 옆에 설 때 두 사람 사이의 거리(m).")]
        public float besideGap = 0.6f;
        [Tooltip("손 뻗기, 손가락 걸기, 들어 올리기, 몸 옆으로 당겨 늘어뜨리기에 걸리는 시간(초).")]
        public float reachSeconds = 0.55f;
        public float gripSeconds = 0.2f;
        public float liftSeconds = 0.3f;
        public float lowerSeconds = 0.95f;
        [Tooltip("봉투를 상판에서 들어 올리는 높이(m).")]
        public float liftHeight = 0.06f;
        [Tooltip("손을 뻗을 때 허리를 숙이는 각도(도)의 최소와 최대. 봉투가 멀수록 더 숙인다.")]
        public Vector2 leanRange = new Vector2(7f, 32f);
        [Tooltip("손을 뻗을 때 오른쪽 어깨를 내미는 각도와, 봉투를 당길 때 몸을 오른쪽으로 트는 각도(도).")]
        public float reachTwist = 16f;
        public float pullTwist = 14f;
        [Tooltip("봉투를 집는 동안 고개를 봉투 쪽으로 돌리는 정도.")]
        [Range(0f, 1f)] public float look = 0.6f;
        [Tooltip("손을 뻗을 때 손끝이 아래로 기우는 각도(도).")]
        public float handPitch = 45f;
        [Tooltip("손잡이를 걸었을 때 손가락 첫째, 둘째, 셋째 마디를 굽히는 각도(도).")]
        public Vector3 curl = new Vector3(45f, 70f, 40f);
        [Tooltip("손잡이 두 개를 한 손에 모을 때 사이가 좁아지는 비율.")]
        [Range(0f, 1f)] public float gather = 0.45f;
        [Tooltip("봉투를 늘어뜨려 들었을 때 팔을 옆으로 벌리는 각도(도).")]
        public float carrySpread = 11f;
        [Tooltip("플레이어가 단체 손님에게 봉투를 건넬 때 손으로 옮겨 가는 시간(초).")]
        public float handOverSeconds = 0.4f;
        [Tooltip("한 손에 봉투를 여럿 들 때 이웃한 봉투 사이가 앞뒤로 벌어지는 각도(도)와, 손잡이가 떨어지는 거리(m).")]
        public float stackAngle = 30f;
        public float stackShift = 0.05f;
        [Tooltip("걸을 때 봉투가 손을 따라오는 빠르기. 작을수록 크게 흔들린다.")]
        public float swing = 12f;
    }
}
