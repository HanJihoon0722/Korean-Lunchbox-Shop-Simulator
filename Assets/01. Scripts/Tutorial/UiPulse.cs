// 강조 테두리처럼 UI 그림의 알파와 크기를 천천히 깜빡이게 하는 컴포넌트
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Tutorial
{
    [RequireComponent(typeof(Graphic))]
    public class UiPulse : MonoBehaviour
    {
        [SerializeField] private float minAlpha = 0.35f;
        [Tooltip("1초에 몇 번 깜빡이는지.")]
        [SerializeField] private float speed = 1.2f;
        [Tooltip("밝을 때 커지는 비율. 0.02면 2% 커졌다 돌아온다.")]
        [SerializeField] private float scaleAmount = 0.02f;
        [Tooltip("크기가 바뀌지 않게 둘 자식(구매 수 표 등). 커지는 만큼 거꾸로 줄여 그대로 보이게 한다.")]
        [SerializeField] private Transform keepSize;

        private Graphic graphic;
        private float baseAlpha;
        private Vector3 keepScale;

        private void Awake()
        {
            graphic = GetComponent<Graphic>();
            baseAlpha = graphic.color.a;
            if (keepSize != null) keepScale = keepSize.localScale;
        }

        // 배속(timeScale)과 상관없이 같은 빠르기로 깜빡인다.
        private void Update()
        {
            var t = 0.5f + 0.5f * Mathf.Cos(Time.unscaledTime * speed * Mathf.PI * 2f);
            var c = graphic.color;
            c.a = baseAlpha * Mathf.Lerp(minAlpha, 1f, t);
            graphic.color = c;
            var scale = 1f + scaleAmount * t;
            transform.localScale = Vector3.one * scale;
            if (keepSize != null) keepSize.localScale = keepScale / scale;
        }
    }
}
