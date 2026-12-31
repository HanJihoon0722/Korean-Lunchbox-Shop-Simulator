// 1인칭 이동(걷기, 달리기, 점프, 앉기), 시선 회전, 커서 잠금을 처리하는 플레이어 컴포넌트
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dosirak.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private Transform cameraRoot;
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float sprintSpeed = 5f;
        [SerializeField] private float crouchSpeed = 1.5f;
        [SerializeField] private float lookSensitivity = 0.1f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float jumpHeight = 0.6f;
        // 서 있을 때와 앉았을 때의 키. 눈높이는 키와 함께 내려가고, 머리 위와의 차이(standHeight - standEyeHeight)는 그대로다.
        [SerializeField] private float standHeight = 1.8f;
        [SerializeField] private float crouchHeight = 1.1f;
        [SerializeField] private float standEyeHeight = 1.65f;
        // 앉고 일어서는 속도(m/s).
        [SerializeField] private float crouchTransitionSpeed = 4f;

        private CharacterController controller;
        private InputActionMap map;
        private InputAction move;
        private InputAction look;
        private InputAction toggleCursor;
        private InputAction sprint;
        private InputAction jump;
        private InputAction crouch;
        private float pitch;
        private float verticalSpeed;
        private float height;

        [Tooltip("시작할 때 위아래 시선(도). 음수면 위를 본다.")]
        [SerializeField] private float startPitch;

        public bool IsActive => Cursor.lockState == CursorLockMode.Locked && !Frozen;
        // 켜져 있는 동안 커서는 잠긴 채로 두되 시선, 이동, 손 조작을 멈춘다. PC에서 나와 시선이 돌아오는 동안 쓴다.
        public bool Frozen { get; set; }
        // 켜져 있는 동안 마우스로 시선을 돌리지 않는다. 기구를 마우스로 돌리는 동안 쓴다.
        public bool LookLocked { get; set; }
        // 구매 창 같은 메뉴가 열려 있는 동안 커서를 풀어 두고, Tab으로 다시 잠그지 않는다.
        public bool MenuOpen
        {
            get => menuOpen;
            set
            {
                menuOpen = value;
                SetCursorLocked(!value);
            }
        }

        private bool menuOpen;
        // 잠가 두어야 하는 상태. Esc(에디터)나 창 전환으로 풀렸으면 다음 프레임에 다시 잠근다.
        private bool lockWanted;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            map = actions.FindActionMap("Player", true);
            move = map.FindAction("Move", true);
            look = map.FindAction("Look", true);
            toggleCursor = map.FindAction("ToggleCursor", true);
            sprint = map.FindAction("Sprint", true);
            jump = map.FindAction("Jump", true);
            crouch = map.FindAction("Crouch", true);
            height = standHeight;
            pitch = startPitch;
        }

        private void OnEnable()
        {
            map.Enable();
            SetCursorLocked(true);
        }

        private void OnDisable()
        {
            map.Disable();
            SetCursorLocked(false);
        }

        private void Update()
        {
            if (!menuOpen && toggleCursor.WasPressedThisFrame()) SetCursorLocked(Cursor.lockState != CursorLockMode.Locked);
            else if (lockWanted && Cursor.lockState != CursorLockMode.Locked && Application.isFocused) SetCursorLocked(true);
            if (!IsActive) return;

            var lookDelta = LookLocked ? Vector2.zero : look.ReadValue<Vector2>() * lookSensitivity;
            transform.Rotate(0f, lookDelta.x, 0f);
            pitch = Mathf.Clamp(pitch - lookDelta.y, -85f, 85f);
            cameraRoot.localEulerAngles = new Vector3(pitch, 0f, 0f);

            // 앉기 키를 떼도 머리 위가 막혀 있으면 일어서지 않는다.
            var crouching = crouch.IsPressed() || (height < standHeight && !CanStand());
            height = Mathf.MoveTowards(height, crouching ? crouchHeight : standHeight, crouchTransitionSpeed * Time.deltaTime);
            controller.height = height;
            controller.center = new Vector3(0f, height * 0.5f, 0f);
            cameraRoot.localPosition = new Vector3(0f, height - (standHeight - standEyeHeight), 0f);

            var input = move.ReadValue<Vector2>();
            var speed = crouching ? crouchSpeed : sprint.IsPressed() ? sprintSpeed : moveSpeed;
            var velocity = (transform.right * input.x + transform.forward * input.y) * speed;
            if (controller.isGrounded)
            {
                verticalSpeed = -1f;
                if (jump.WasPressedThisFrame() && !crouching) verticalSpeed = Mathf.Sqrt(-2f * gravity * jumpHeight);
            }
            else verticalSpeed += gravity * Time.deltaTime;
            velocity.y = verticalSpeed;
            controller.Move(velocity * Time.deltaTime);
        }

        // 다른 자리로 옮기고 시선을 수평으로 되돌린다. 다음 날 차 옆에서 시작할 때 쓴다.
        public void Teleport(Vector3 position, float yaw)
        {
            controller.enabled = false;
            // 충돌 캡슐이 바닥 위에 떠 있는 틈(skinWidth)만큼 올려 둔다. 바닥에 묻혀 있다가 움직일 때 덜컥 솟지 않게 한다.
            transform.SetPositionAndRotation(position + Vector3.up * controller.skinWidth, Quaternion.Euler(0f, yaw, 0f));
            controller.enabled = true;
            pitch = 0f;
            verticalSpeed = 0f;
            cameraRoot.localEulerAngles = Vector3.zero;
        }

        // 그 바닥 자리에 서 있는 키로 설 수 있게 비어 있는지. 투명 벽도 막힌 것으로 본다.
        public bool CanStandAt(Vector3 position)
        {
            var radius = controller.radius;
            var bottom = position + Vector3.up * (radius + 0.05f);
            foreach (var hit in Physics.OverlapCapsule(bottom, position + Vector3.up * (standHeight - radius), radius, Physics.AllLayers, QueryTriggerInteraction.Ignore))
                if (hit != controller) return false;
            return true;
        }

        // 지금 키에서 서 있는 키까지 머리 위 공간이 비어 있는지. 플레이어 자신은 Ignore Raycast 층이라 검사에 잡히지 않는다.
        private bool CanStand()
        {
            var radius = controller.radius;
            var from = transform.position + Vector3.up * (height - radius);
            return !Physics.SphereCast(from, radius * 0.95f, Vector3.up, out _, standHeight - height, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }

        private void SetCursorLocked(bool locked)
        {
            lockWanted = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
