// 화면 위쪽에 짧은 알림 글을 잠깐 띄웠다가 페이드로 지우는 패널
using TMPro;
using UnityEngine;

namespace Dosirak.Tutorial
{
    [RequireComponent(typeof(CanvasGroup))]
    public class TutorialNotice : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [Tooltip("알림을 띄워 두는 시간(초). 페이드 시간은 따로 든다.")]
        [SerializeField] private float showSeconds = 3f;
        [SerializeField] private float fadeSeconds = 0.25f;

        private CanvasGroup group;
        private float left;

        // 알림을 띄우고 있는지.
        public bool IsShowing => left > 0f;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        public void Show(string text)
        {
            label.text = text;
            left = showSeconds + fadeSeconds;
        }

        public void Hide() => left = 0f;

        private void Update()
        {
            left = Mathf.Max(0f, left - Time.unscaledDeltaTime);
            group.alpha = Mathf.MoveTowards(group.alpha, IsShowing ? 1f : 0f, fadeSeconds > 0f ? Time.unscaledDeltaTime / fadeSeconds : 1f);
        }
    }
}
