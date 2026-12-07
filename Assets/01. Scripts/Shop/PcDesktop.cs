// 가게 PC 화면. 모니터 위 월드 캔버스에 바탕화면이 늘 켜져 있고, 켜면 카메라가 모니터 앞으로 다가가 마우스로 쓸 수 있게 된다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Player;
using Dosirak.Texts;
using UnityEngine.Localization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Dosirak.Shop
{
    public class PcDesktop : MonoBehaviour
    {
        private enum State { Off, ZoomIn, Desktop, ZoomOut }

        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private Camera cam;
        [SerializeField] private ShopWindow window;
        [Tooltip("모니터 위 캔버스의 클릭 판정. 쓰는 동안에만 켠다.")]
        [SerializeField] private GraphicRaycaster raycaster;
        [Header("시점")]
        [Tooltip("모니터 화면 가운데. 앞(z)이 화면 안쪽을 본다.")]
        [SerializeField] private Transform viewAnchor;
        [Tooltip("모니터 화면의 가로, 세로(m).")]
        [SerializeField] private Vector2 screenSize = new Vector2(0.5f, 0.3f);
        [Tooltip("다가간 뒤 모니터 화면이 게임 화면에서 차지하는 비율.")]
        [SerializeField] private float fill = 0.85f;
        [SerializeField] private float zoomSeconds = 0.6f;
        [Header("앱")]
        [SerializeField] private Button ingredientApp;
        [SerializeField] private LocalizedString ingredientTitle = new LocalizedString(Loc.UiTable, "pc.ingredientApp");
        [SerializeField] private List<ShopCategory> ingredientCategories = new List<ShopCategory> { ShopCategory.Ingredient };
        [SerializeField] private Button shopApp;
        [SerializeField] private LocalizedString shopTitle = new LocalizedString(Loc.UiTable, "pc.shopApp");
        [SerializeField] private List<ShopCategory> shopCategories = new List<ShopCategory> { ShopCategory.Cooking, ShopCategory.Storage, ShopCategory.Interior, ShopCategory.Finish };

        private InputAction closeMenu;
        // 오른쪽 클릭도 Esc처럼 뒤로 간다(앱 닫기, 바탕화면에서는 PC 나가기).
        private InputAction back;
        private State state;
        private float timer;
        // 켜기 전 카메라 자리. 끄면 여기로 돌아간 뒤 로컬 자리를 되돌린다.
        private Vector3 homePosition;
        private Quaternion homeRotation;
        private Vector3 localPosition;
        private Quaternion localRotation;
        private Vector3 viewPosition;
        private Quaternion viewRotation;

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            closeMenu = map.FindAction("CloseMenu", true);
            back = map.FindAction("Whole", true);
            raycaster.enabled = false;
            ingredientApp.onClick.AddListener(() => window.Open(Loc.Get(ingredientTitle), ingredientCategories));
            shopApp.onClick.AddListener(() => window.Open(Loc.Get(shopTitle), shopCategories));
        }

        public void Open()
        {
            if (state != State.Off) return;
            controller.MenuOpen = true;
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
            switch (state)
            {
                case State.ZoomIn:
                    if (!Move(homePosition, homeRotation, viewPosition, viewRotation)) break;
                    raycaster.enabled = true;
                    state = State.Desktop;
                    break;
                case State.Desktop:
                    if (!closeMenu.WasPressedThisFrame() && !back.WasPressedThisFrame()) break;
                    if (window.IsOpen) window.Close();
                    else TurnOff();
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

        // 앱을 닫고 바탕화면으로 둔 채 시선을 되돌린다. 커서는 곧바로 잠그고, 시선이 다 돌아올 때까지 조작만 멈춘다.
        private void TurnOff()
        {
            if (window.IsOpen) window.Close();
            raycaster.enabled = false;
            controller.Frozen = true;
            controller.MenuOpen = false;
            Begin(State.ZoomOut);
        }
    }
}
