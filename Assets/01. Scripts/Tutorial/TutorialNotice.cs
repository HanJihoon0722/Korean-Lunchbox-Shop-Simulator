// 물건 바로 위에 짧은 알림 글을 잠깐 띄웠다가 페이드로 지우는 패널. 물건을 따라다니고, 화면 밖이면 가장자리에 붙는다
using TMPro;
using UnityEngine;

namespace Dosirak.Tutorial
{
    [RequireComponent(typeof(CanvasGroup))]
    public class TutorialNotice : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private TMP_Text label;
        [Tooltip("화면 가장자리에서 띄울 거리(캔버스 단위).")]
        [SerializeField] private float edgeMargin = 40f;
        [Tooltip("알림을 띄워 두는 시간(초). 페이드 시간은 따로 든다.")]
        [SerializeField] private float showSeconds = 3f;
        [SerializeField] private float fadeSeconds = 0.25f;

        private CanvasGroup group;
        private float left;
        private Transform target;
        private float height;
        private RectTransform rect;
        private RectTransform canvasRect;

        // 알림을 띄우고 있는지.
        public bool IsShowing => left > 0f;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            rect = (RectTransform)transform;
            canvasRect = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        // aboveHeight는 대상 원점에서 패널 밑까지의 높이(m).
        public void Show(Transform newTarget, string text, float aboveHeight)
        {
            target = newTarget;
            height = aboveHeight;
            label.text = text;
            left = showSeconds + fadeSeconds;
        }

        public void Hide() => left = 0f;

        private void LateUpdate()
        {
            if (target == null) left = 0f;
            left = Mathf.Max(0f, left - Time.unscaledDeltaTime);
            group.alpha = Mathf.MoveTowards(group.alpha, IsShowing ? 1f : 0f, fadeSeconds > 0f ? Time.unscaledDeltaTime / fadeSeconds : 1f);
            if (target == null || group.alpha <= 0f) return;
            // 피벗이 아래 가운데라, 패널이 화면 밖으로 나가지 않게 위로는 높이만큼, 옆으로는 폭의 절반만큼 안쪽에 둔다.
            var half = canvasRect.rect.size * 0.5f - new Vector2(rect.rect.width * 0.5f + edgeMargin, rect.rect.height + edgeMargin);
            TutorialMarker.Project(cam, canvasRect, target.position + Vector3.up * height, half, out var at, out _);
            rect.anchoredPosition = at;
        }
    }
}
