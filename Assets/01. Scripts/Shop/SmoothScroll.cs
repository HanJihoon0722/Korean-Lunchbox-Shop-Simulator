// 구매 창 목록을 마우스 휠로 굴릴 때 한 칸씩 툭툭 끊기지 않고 부드럽게 미끄러지게 하는 컴포넌트
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Dosirak.Shop
{
    [RequireComponent(typeof(ScrollRect))]
    public class SmoothScroll : MonoBehaviour, IScrollHandler
    {
        [Tooltip("휠 한 칸에 움직일 거리(캔버스 단위). 0이면 ScrollRect의 원래 감도를 쓴다.")]
        [SerializeField] private float step;
        [Tooltip("목표 자리까지 따라가는 데 걸리는 시간(초). 작을수록 빠르다.")]
        [SerializeField] private float smoothTime = 0.12f;

        private ScrollRect scroll;
        private float target;
        private float velocity;
        private bool moving;
        // 이 컴포넌트가 마지막으로 놓은 자리. 다른 것(스크롤바, 끌기)이 옮겼는지 알아본다.
        private float placed;

        private void Awake()
        {
            scroll = GetComponent<ScrollRect>();
            if (step <= 0f) step = scroll.scrollSensitivity;
            // 휠은 이 컴포넌트가 맡는다. ScrollRect는 끌기와 스크롤바만 맡는다.
            scroll.scrollSensitivity = 0f;
        }

        public void OnScroll(PointerEventData eventData)
        {
            var content = scroll.content;
            if (!moving) target = placed = content.anchoredPosition.y;
            target = Mathf.Clamp(target - eventData.scrollDelta.y * step, 0f, MaxOffset());
            moving = true;
        }

        private float MaxOffset() => Mathf.Max(0f, scroll.content.rect.height - scroll.viewport.rect.height);

        // 배속(timeScale)과 상관없이 같은 빠르기로 움직인다.
        private void LateUpdate()
        {
            if (!moving) return;
            var content = scroll.content;
            var p = content.anchoredPosition;
            // 미끄러지는 동안 스크롤바를 잡으면 손에 맡긴다.
            if (Mathf.Abs(p.y - placed) > 1f)
            {
                moving = false;
                velocity = 0f;
                return;
            }
            p.y = Mathf.SmoothDamp(p.y, target, ref velocity, smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
            if (Mathf.Abs(p.y - target) < 0.5f)
            {
                p.y = target;
                moving = false;
                velocity = 0f;
            }
            content.anchoredPosition = p;
            placed = p.y;
        }

        // 목록을 새로 그려 맨 위로 돌릴 때는 굴리던 것을 멈춘다.
        private void OnDisable() => moving = false;
    }
}
