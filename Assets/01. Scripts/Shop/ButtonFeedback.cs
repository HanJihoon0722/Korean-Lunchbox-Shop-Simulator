// PC 화면 버튼에 마우스를 올리면 아주 살짝 커지게 하는 컴포넌트. 색은 버튼의 색 바꾸기(Color Tint)가 맡는다
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Dosirak.Shop
{
    [RequireComponent(typeof(Selectable))]
    public class ButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private float hoverScale = 1.03f;
        [Tooltip("커지고 돌아오는 데 걸리는 시간(초).")]
        [SerializeField] private float seconds = 0.08f;

        private Selectable selectable;
        private Vector3 baseScale;
        private bool hover;

        private void Awake()
        {
            selectable = GetComponent<Selectable>();
            baseScale = transform.localScale;
        }

        public void OnPointerEnter(PointerEventData eventData) => hover = true;

        public void OnPointerExit(PointerEventData eventData) => hover = false;

        private void OnDisable()
        {
            hover = false;
            transform.localScale = baseScale;
        }

        // 배속(timeScale)과 상관없이 같은 빠르기로 바뀐다.
        private void Update()
        {
            var on = hover && selectable.IsInteractable();
            var target = baseScale * (on ? hoverScale : 1f);
            var step = (hoverScale - 1f) * baseScale.magnitude * (seconds > 0f ? Time.unscaledDeltaTime / seconds : 1f);
            transform.localScale = Vector3.MoveTowards(transform.localScale, target, Mathf.Max(step, 1e-5f));
        }
    }
}
