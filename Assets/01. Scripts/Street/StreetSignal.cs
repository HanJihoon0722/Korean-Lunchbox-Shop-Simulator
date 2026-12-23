// 가게 앞 횡단보도의 차 신호와 보행자 신호를 시간에 맞춰 바꾸는 MonoBehaviour
using UnityEngine;

namespace Dosirak.Street
{
    public class StreetSignal : MonoBehaviour
    {
        [Header("켜진 불 (신호등마다 하나씩)")]
        [SerializeField] private Renderer[] carRed;
        [SerializeField] private Renderer[] carYellow;
        [SerializeField] private Renderer[] carGreen;
        [SerializeField] private Renderer[] walkRed;
        [SerializeField] private Renderer[] walkGreen;

        [Header("시간 (초)")]
        [Tooltip("차 초록불.")]
        [SerializeField] private float carGreenSeconds = 24f;
        [Tooltip("차 노란불.")]
        [SerializeField] private float carYellowSeconds = 3f;
        [Tooltip("차와 보행자가 모두 빨간불인 틈. 보행자 초록불 앞뒤에 한 번씩 둔다.")]
        [SerializeField] private float allRedSeconds = 1.5f;
        [Tooltip("보행자 초록불. 깜빡이는 시간을 포함한다.")]
        [SerializeField] private float walkSeconds = 12f;
        [Tooltip("보행자 초록불이 끝나기 전에 깜빡이는 시간.")]
        [SerializeField] private float blinkSeconds = 6f;
        [Tooltip("깜빡일 때 켜지고 꺼지는 간격.")]
        [SerializeField] private float blinkInterval = 0.5f;

        private float time;

        public bool CarsMayGo => time < carGreenSeconds;

        private void Update()
        {
            var yellowEnd = carGreenSeconds + carYellowSeconds;
            var walkStart = yellowEnd + allRedSeconds;
            var walkEnd = walkStart + walkSeconds;
            time = Mathf.Repeat(time + Time.deltaTime, walkEnd + allRedSeconds);

            var yellow = !CarsMayGo && time < yellowEnd;
            var walk = time >= walkStart && time < walkEnd;
            var left = walkEnd - time;
            Show(carGreen, CarsMayGo);
            Show(carYellow, yellow);
            Show(carRed, !CarsMayGo && !yellow);
            Show(walkGreen, walk && (left > blinkSeconds || Mathf.Repeat(left, blinkInterval * 2f) > blinkInterval));
            Show(walkRed, !walk);
        }

        private static void Show(Renderer[] lights, bool on)
        {
            foreach (var light in lights) light.enabled = on;
        }
    }
}
