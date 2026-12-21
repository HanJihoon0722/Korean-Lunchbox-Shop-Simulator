// 강조 테두리처럼 UI 그림의 알파를 천천히 깜빡이게 하는 컴포넌트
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

        private Graphic graphic;
        private float baseAlpha;

        private void Awake()
        {
            graphic = GetComponent<Graphic>();
            baseAlpha = graphic.color.a;
        }

        // 배속(timeScale)과 상관없이 같은 빠르기로 깜빡인다.
        private void Update()
        {
            var t = 0.5f + 0.5f * Mathf.Cos(Time.unscaledTime * speed * Mathf.PI * 2f);
            var c = graphic.color;
            c.a = baseAlpha * Mathf.Lerp(minAlpha, 1f, t);
            graphic.color = c;
        }
    }
}
