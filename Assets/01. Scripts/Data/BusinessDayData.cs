// 영업 시계의 수치(문 여는 시각, 닫는 시각, 하루가 흐르는 현실 시간)와 다음 날로 넘어가는 연출 시간을 담는 데이터
using UnityEngine;

namespace Dosirak.Data
{
    [CreateAssetMenu(menuName = "Dosirak/Business Day")]
    public class BusinessDayData : ScriptableObject
    {
        [Tooltip("영업을 시작하는 시각(시).")]
        [SerializeField] private float openHour = 9f;
        [Tooltip("영업이 끝나는 시각(시). 이 시각이 되면 시계가 멈추고 손님이 더 오지 않는다.")]
        [SerializeField] private float closeHour = 21f;
        [Tooltip("여는 시각부터 닫는 시각까지 흐르는 현실 시간(초).")]
        [SerializeField] private float dayRealSeconds = 420f;
        [Tooltip("다음 날로 넘어갈 때 화면이 어두워지는 시간, 다시 밝아지는 시간(초).")]
        [SerializeField] private float fadeSeconds = 0.8f;
        [Tooltip("다음 날 \"N일차\" 글자가 화면 가운데 떠 있는 시간(초).")]
        [SerializeField] private float dayTitleSeconds = 1.5f;

        public float OpenMinutes => openHour * 60f;
        public float FadeSeconds => fadeSeconds;
        public float DayTitleSeconds => dayTitleSeconds;
        public float CloseMinutes => closeHour * 60f;
        // 현실 1초에 흐르는 게임 분.
        public float MinutesPerSecond => dayRealSeconds > 0f ? (CloseMinutes - OpenMinutes) / dayRealSeconds : 0f;
    }
}
