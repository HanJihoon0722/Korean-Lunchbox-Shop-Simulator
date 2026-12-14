// 손님 남은 시간 비율에 따라 초록, 연초록, 노랑, 주황, 빨강 중 하나를 고르는 색 묶음. 머리 위 전표와 주문 내역 화면이 함께 쓴다
using System;
using UnityEngine;

namespace Dosirak.Orders
{
    [Serializable]
    public class TimeColors
    {
        [SerializeField] private Color green = new Color(0.36f, 0.70f, 0.30f);
        [SerializeField] private Color lightGreen = new Color(0.64f, 0.82f, 0.36f);
        [SerializeField] private Color yellow = new Color(0.95f, 0.80f, 0.25f);
        [SerializeField] private Color orange = new Color(0.96f, 0.56f, 0.20f);
        [SerializeField] private Color red = new Color(0.88f, 0.25f, 0.20f);
        [Tooltip("남은 비율이 이 값 이하가 되면 연초록.")]
        [SerializeField] private float lightGreenRatio = 0.7f;
        [Tooltip("남은 비율이 이 값 이하가 되면 노랑.")]
        [SerializeField] private float yellowRatio = 0.5f;
        [Tooltip("남은 비율이 이 값 이하가 되면 주황.")]
        [SerializeField] private float orangeRatio = 0.3f;
        [Tooltip("남은 비율이 이 값 이하가 되면 빨강.")]
        [SerializeField] private float redRatio = 0.15f;

        public Color Pick(float ratio)
        {
            if (ratio > lightGreenRatio) return green;
            if (ratio > yellowRatio) return lightGreen;
            if (ratio > orangeRatio) return yellow;
            if (ratio > redRatio) return orange;
            return red;
        }
    }
}
