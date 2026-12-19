// 주문 내역 모니터. 보고 E나 왼쪽 클릭을 하면 화면 앞으로 다가가고, 다가가 있거나 화면을 보고 있으면 휠로 다음 손님 줄을 넘긴다
using Dosirak.Interaction;
using Dosirak.Player;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Dosirak.Orders
{
    public class OrderMonitor : MonoBehaviour, IInteractable
    {
        private enum State { Off, ZoomIn, Viewing, ZoomOut }

        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private Camera cam;
        [SerializeField] private OrderBoard board;
        [SerializeField] private LocalizedString useLabel = new LocalizedString(Loc.UiTable, "orderMonitor.use");
        [Header("시점")]
        [Tooltip("모니터 화면 가운데. 앞(z)이 화면 안쪽을 본다.")]
        [SerializeField] private Transform viewAnchor;
        [Tooltip("모니터 화면의 가로, 세로(m).")]
        [SerializeField] private Vector2 screenSize = new Vector2(0.6f, 0.34f);
        [Tooltip("다가간 뒤 모니터 화면이 게임 화면에서 차지하는 비율.")]
        [SerializeField] private float fill = 0.85f;
        [SerializeField] private float zoomSeconds = 0.6f;

        private InputAction scroll;
        private InputAction use;
        private InputAction hand;
        private InputAction back;
        private InputAction closeMenu;
        private State state;
        private float timer;
        // 다가가기 전 카메라 자리. 물러나면 여기로 돌아간 뒤 로컬 자리를 되돌린다.
        private Vector3 homePosition;
        private Quaternion homeRotation;
        private Vector3 localPosition;
        private Quaternion localRotation;
        private Vector3 viewPosition;
        private Quaternion viewRotation;

        public string UseLabel => Loc.Get(useLabel);
        // 화면 앞으로 다가가 있는 동안 참. 오른쪽 아래 키 안내가 모니터 조작으로 바뀐다.
        public bool IsViewing => state == State.Viewing;

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            scroll = map.FindAction("ScrollScreen", true);
            use = map.FindAction("Use", true);
            hand = map.FindAction("Hand", true);
            back = map.FindAction("Whole", true);
            closeMenu = map.FindAction("CloseMenu", true);
        }

        public void Use()
        {
            if (state != State.Off) return;
            controller.Frozen = true;
            var t = cam.transform;
            localPosition = t.localPosition;
            localRotation = t.localRotation;
            homePosition = t.position;
            homeRotation = t.rotation;
            viewRotation = viewAnchor.rotation;
            viewPosition = viewAnchor.position - viewAnchor.forward * ViewDistance();
            Begin(State.ZoomIn);
        }

        private void Update()
        {
            var wheel = scroll.ReadValue<float>();
            if (wheel != 0f && (state == State.Viewing || (state == State.Off && Aimed()))) board.Scroll(wheel > 0f ? -1 : 1);

            switch (state)
            {
                case State.ZoomIn:
                    if (Move(homePosition, homeRotation, viewPosition, viewRotation)) state = State.Viewing;
                    break;
                case State.Viewing:
                    if (use.WasPressedThisFrame() || hand.WasPressedThisFrame() || back.WasPressedThisFrame() || closeMenu.WasPressedThisFrame())
                        Begin(State.ZoomOut);
                    break;
                case State.ZoomOut:
                    if (!Move(viewPosition, viewRotation, homePosition, homeRotation)) break;
                    cam.transform.localPosition = localPosition;
                    cam.transform.localRotation = localRotation;
                    controller.Frozen = false;
                    state = State.Off;
                    break;
            }
        }

        // 조작 중에 이 모니터를 보고 있으면 true.
        private bool Aimed() => controller.IsActive && interactor.Target != null && interactor.Target.transform.IsChildOf(transform);

        // 모니터 화면이 가로와 세로 모두 fill 안에 들어오는 거리.
        private float ViewDistance()
        {
            var halfV = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var halfH = halfV * cam.aspect;
            return Mathf.Max(screenSize.y * 0.5f / halfV, screenSize.x * 0.5f / halfH) / fill;
        }

        private void Begin(State next)
        {
            state = next;
            timer = 0f;
        }

        // 부드럽게 출발하고 멈추며 옮긴다. 다 옮겼으면 true.
        private bool Move(Vector3 fromPosition, Quaternion fromRotation, Vector3 toPosition, Quaternion toRotation)
        {
            timer += zoomSeconds > 0f ? Time.deltaTime / zoomSeconds : 1f;
            var s = Mathf.SmoothStep(0f, 1f, timer);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(fromPosition, toPosition, s), Quaternion.Slerp(fromRotation, toRotation, s));
            return timer >= 1f;
        }
    }
}
