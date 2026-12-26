// 지금 할 일의 대상 위에 화살표와 짧은 글을 띄우는 HUD. 화면 위에 그려 늘 맨 앞에 보이고, 대상이 화면 밖이면 가장자리에서 그쪽을 가리킨다. 화살표만 흔들리고 글은 멈춰 있다
using TMPro;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialMarker : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [Tooltip("화살표와 글을 담은 묶음. 숨기면 꺼진다. 피벗이 화살표 끝(아래 가운데)이다.")]
        [SerializeField] private RectTransform root;
        [Tooltip("아래를 가리키는 화살표 그림. 화면 밖일 때 대상 쪽으로 돌린다.")]
        [SerializeField] private RectTransform arrow;
        [SerializeField] private TMP_Text label;
        [Tooltip("대상 위치에서 화살표 끝을 띄울 높이(m).")]
        [SerializeField] private float worldHeight = 0.15f;
        [Tooltip("화면 가장자리에서 띄울 거리(캔버스 단위).")]
        [SerializeField] private float edgeMargin = 90f;
        [Tooltip("화면 위에서 화살표 끝을 띄울 거리(캔버스 단위). 글이 돈 표시와 시계 밑에 오게 한다.")]
        [SerializeField] private float topMargin = 205f;
        [Tooltip("글을 담은 칩과, 칩이 화면 옆 끝에서 떨어져 있을 거리(캔버스 단위).")]
        [SerializeField] private RectTransform chip;
        [SerializeField] private float chipMargin = 20f;
        [Tooltip("화살표만 흔들리는 높이(캔버스 단위). 글은 움직이지 않는다.")]
        [SerializeField] private float bobHeight = 7.8f;
        [SerializeField] private float bobSpeed = 1.5f;

        private Transform target;
        private RectTransform canvasRect;
        private float height;

        private void Awake()
        {
            canvasRect = (RectTransform)root.GetComponentInParent<Canvas>().rootCanvas.transform;
            Hide();
        }

        // extraHeight는 대상 원점에서 윗면까지의 높이(m). 바닥이 원점인 큰 물건에 쓴다.
        public void Show(Transform newTarget, string text, float extraHeight = 0f)
        {
            target = newTarget;
            height = worldHeight + extraHeight;
            label.text = text;
            root.gameObject.SetActive(true);
            LateUpdate();
        }

        public void Hide()
        {
            target = null;
            root.gameObject.SetActive(false);
        }

        public void SetVisible(bool visible)
        {
            if (target != null) root.gameObject.SetActive(visible);
        }

        private void LateUpdate()
        {
            if (target == null || !root.gameObject.activeSelf) return;
            var half = canvasRect.rect.size * 0.5f - Vector2.one * edgeMargin;
            var inside = Project(cam, canvasRect, target.position + Vector3.up * height, half, out var at, out var dir);
            // 돈 표시와 시계에 가리는 높이면 그 밑으로 내리고 위를 가리킨다.
            var top = canvasRect.rect.height * 0.5f - topMargin;
            if (at.y > top)
            {
                at.y = top;
                if (inside) dir = Vector2.up;
                inside = false;
            }
            // 글이 길면 화살표는 그대로 두고 칩만 화면 안쪽으로 민다.
            var room = Mathf.Max(0f, (canvasRect.rect.width - chip.rect.width) * 0.5f - chipMargin);
            chip.anchoredPosition = new Vector2(Mathf.Clamp(at.x, -room, room) - at.x, chip.anchoredPosition.y);
            var bob = Mathf.Sin(Time.unscaledTime * bobSpeed * Mathf.PI * 2f) * bobHeight;

            if (inside)
            {
                root.anchoredPosition = at + Vector2.up * bobHeight;
                arrow.anchoredPosition = Vector2.up * bob;
                arrow.localRotation = Quaternion.identity;
                return;
            }

            root.anchoredPosition = at;
            arrow.anchoredPosition = -dir * bob;
            // 화살표는 기본으로 아래(-y)를 가리킨다.
            arrow.localRotation = Quaternion.FromToRotation(Vector2.down, dir);
        }

        // 월드 위치를 캔버스 가운데 기준 자리로 바꾼다. 가운데에서 half 안에 들면 true다.
        // 밖이면 가운데에서 대상 쪽(dir)으로 뻗은 선이 그 가장자리와 만나는 곳이다.
        public static bool Project(Camera cam, RectTransform canvasRect, Vector3 world, Vector2 half, out Vector2 at, out Vector2 dir)
        {
            var screen = cam.WorldToScreenPoint(world);
            var behind = screen.z < 0f;
            if (behind) screen = new Vector3(Screen.width - screen.x, Screen.height - screen.y, 0f);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out at);
            dir = at.sqrMagnitude > 0.01f ? at.normalized : Vector2.down;
            if (!behind && Mathf.Abs(at.x) <= half.x && Mathf.Abs(at.y) <= half.y) return true;
            if (behind && dir.y > 0f) dir.y = -dir.y;
            at = dir * Mathf.Min(Mathf.Abs(half.x / (dir.x == 0f ? 1e-4f : dir.x)), Mathf.Abs(half.y / (dir.y == 0f ? 1e-4f : dir.y)));
            return false;
        }
    }
}
