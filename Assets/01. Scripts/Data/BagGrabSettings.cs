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
        [Tooltip("봉투와 이만큼(m) 떨어진 자리까지 다가선다.")]
        public float standBack = 0.58f;
        [Tooltip("줄 맨 앞자리에서 카운터 쪽으로 다가설 수 있는 최대 거리(m).")]
        public float maxStep = 0.28f;
        [Tooltip("봉투를 든 뒤 팔을 내리기 전에 뒤로 물러나는 거리(m).")]
        public float stepBack = 0.28f;
        [Tooltip("봉투가 몸 가운데보다 이만큼(m) 오른쪽에 오게 선다.")]
        public float handSide = 0.14f;
        [Tooltip("앞사람이 막고 있으면 이만큼(m) 옆으로 비켜 선다.")]
        public float besideGap = 0.65f;
        [Tooltip("다가서는 걸음의 빠르기(m/초).")]
        public float stepSpeed = 0.8f;
        [Tooltip("손 뻗기, 손가락 걸기, 들어 올리기, 몸 옆으로 당기기, 팔 내리기에 걸리는 시간(초).")]
        public float reachSeconds = 0.5f;
        public float gripSeconds = 0.22f;
        public float liftSeconds = 0.4f;
        public float pullSeconds = 0.5f;
        public float lowerSeconds = 0.45f;
        [Tooltip("봉투를 상판에서 들어 올리는 높이(m).")]
        public float liftHeight = 0.13f;
        [Tooltip("손을 뻗을 때 허리를 숙이는 각도(도).")]
        public float lean = 12f;
        [Tooltip("손을 뻗을 때 손끝이 아래로 기우는 각도(도).")]
        public float handPitch = 45f;
        [Tooltip("손잡이를 걸었을 때 손가락 첫째, 둘째, 셋째 마디를 굽히는 각도(도).")]
        public Vector3 curl = new Vector3(45f, 70f, 40f);
        [Tooltip("손잡이 두 개를 한 손에 모을 때 사이가 좁아지는 비율.")]
        [Range(0f, 1f)] public float gather = 0.45f;
        [Tooltip("봉투를 늘어뜨려 들었을 때 팔을 옆으로 벌리는 각도(도).")]
        public float carrySpread = 11f;
        [Tooltip("걸을 때 봉투가 손을 따라오는 빠르기. 작을수록 크게 흔들린다.")]
        public float swing = 12f;
    }
}
