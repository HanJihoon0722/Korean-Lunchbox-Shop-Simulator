// 사람마다 조금씩 다른 걸음새와 자세를 뽑는 범위 묶음
using System;
using UnityEngine;

namespace Dosirak.Data
{
    [Serializable]
    public class WalkStyleSettings
    {
        [Tooltip("걷는 속도에 곱하는 값(최소, 최대). 발걸음 빠르기도 함께 바뀌어 발은 미끄러지지 않는다.")]
        public Vector2 pace = new Vector2(0.88f, 1.1f);
        [Tooltip("팔을 앞뒤로 흔드는 크기에 곱하는 값(최소, 최대). 두 팔을 따로 뽑는다.")]
        public Vector2 armSwing = new Vector2(0.35f, 1.4f);
        [Tooltip("팔을 몸 옆으로 더 벌리는 각도(도).")]
        public Vector2 armOut = new Vector2(0f, 6f);
        [Tooltip("팔꿈치를 더 굽히는 각도(도). 두 팔을 따로 뽑는다.")]
        public Vector2 elbowBend = new Vector2(0f, 30f);
        [Tooltip("윗몸을 앞으로 숙이는 각도(도). 음수면 뒤로 젖힌다.")]
        public Vector2 lean = new Vector2(-4f, 8f);
        [Tooltip("걸을 때 어깨가 발과 반대로 더 도는 각도(도).")]
        public Vector2 shoulderTurn = new Vector2(0f, 9f);
        [Tooltip("고개를 숙이는 각도(도). 음수면 든다.")]
        public Vector2 headDown = new Vector2(-6f, 14f);
        [Tooltip("걷거나 서서 좌우를 천천히 둘러보는 최대 각도(도).")]
        public Vector2 glance = new Vector2(3f, 20f);
        [Tooltip("둘러보는 빠르기. 클수록 고개를 자주 돌린다.")]
        public float glanceSpeed = 0.25f;
    }
}
