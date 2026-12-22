// 강조 테두리의 알파와 두께를 천천히 깜빡이게 하는 컴포넌트. 안쪽 선은 대상에 붙어 있고 바깥쪽으로만 두꺼워진다
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Tutorial
{
    [RequireComponent(typeof(Image))]
    public class UiPulse : MonoBehaviour
    {
        [SerializeField] private float minAlpha = 0.35f;
        [Tooltip("1초에 몇 번 깜빡이는지.")]
        [SerializeField] private float speed = 1.2f;
        [Tooltip("테두리 바깥 선이 대상 밖으로 나온 거리(캔버스 단위). 테두리 본의 크기 여유 절반과 같게 둔다.")]
        [SerializeField] private float outset = 6f;
        [Tooltip("밝을 때 바깥 선이 사방으로 더 나가는 거리(캔버스 단위).")]
        [SerializeField] private float growth = 2.5f;

        private Image graphic;
        private float basePixels;
        private float baseAlpha;

        private void Awake()
        {
            graphic = GetComponent<Image>();
            basePixels = graphic.pixelsPerUnitMultiplier;
            baseAlpha = graphic.color.a;
        }

        // 배속(timeScale)과 상관없이 같은 빠르기로 깜빡인다.
        private void Update()
        {
            var t = 0.5f + 0.5f * Mathf.Cos(Time.unscaledTime * speed * Mathf.PI * 2f);
            var c = graphic.color;
            c.a = baseAlpha * Mathf.Lerp(minAlpha, 1f, t);
            graphic.color = c;
            // 바깥으로 나간 비율만큼 9분할 테두리도 두껍게 그려, 안쪽 선이 제자리에 머물고 대상과 사이가 벌어지지 않는다.
            var grow = growth * t;
            graphic.rectTransform.sizeDelta = Vector2.one * (grow * 2f);
            graphic.pixelsPerUnitMultiplier = basePixels * outset / (outset + grow);
        }
    }
}
