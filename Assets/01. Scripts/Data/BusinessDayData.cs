// 영업 시계의 수치(문 여는 시각, 닫는 시각, 하루가 흐르는 현실 시간)를 담는 데이터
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

        public float OpenMinutes => openHour * 60f;
        public float CloseMinutes => closeHour * 60f;
        // 현실 1초에 흐르는 게임 분.
        public float MinutesPerSecond => dayRealSeconds > 0f ? (CloseMinutes - OpenMinutes) / dayRealSeconds : 0f;
    }
}
