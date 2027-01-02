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

        // 바탕화면 앱 하나. 누르면 이름과 분류 목록으로 구매 창을 연다. 장바구니는 앱마다 따로다.
        [System.Serializable]
        private class App
        {
            public Button button;
            public LocalizedString title;
            public List<ShopCategory> categories = new List<ShopCategory>();
            // 새로 열린 상품이 있을 때의 빨간 테두리.
            [System.NonSerialized] public GameObject New;
        }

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
        [Tooltip("바탕화면 앱. 위에서부터 아이콘 순서와 같다.")]
        [SerializeField] private List<App> apps = new List<App>();
        [Tooltip("워터멜론(배경음악) 앱 아이콘과 창. 비우면(메인 씬) 앱이 없다.")]
        [SerializeField] private Button musicButton;
        [SerializeField] private MusicWindow music;
        [Tooltip("새 상품 테두리 본. 꺼 둔 채로 두고 새 상품이 있는 앱 아이콘 위에 복제해 씌운다.")]
        [SerializeField] private GameObject highlightTemplate;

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

        // PC 화면을 쓰는 중이다(다가가는 중과 물러나는 중 포함).
        public bool IsOn => state != State.Off;
        private bool AppOpen => window.IsOpen || (music != null && music.IsOpen);

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            closeMenu = map.FindAction("CloseMenu", true);
            back = map.FindAction("Whole", true);
            raycaster.enabled = false;
            if (highlightTemplate != null) highlightTemplate.SetActive(false);
            foreach (var app in apps)
            {
                var a = app;
                a.button.onClick.AddListener(() => window.Open(Loc.Get(a.title), a.categories));
            }
            if (music != null) musicButton.onClick.AddListener(music.Open);
        }

        // 강조할 상품과 더 사야 할 개수를 구매 창에 넘긴다. 바탕화면의 앱 아이콘은 강조하지 않고 플레이어가 고르게 둔다.
        public void SetHighlights(IReadOnlyDictionary<ShopItemData, int> targets) => window.SetHighlights(targets);

        // 바탕화면을 보는 중이고 앱 창이 닫혀 있을 때만 새 상품 테두리를 켠다.
        private void UpdateNew()
        {
            if (highlightTemplate == null) return;
            var show = state == State.Desktop && !AppOpen;
            foreach (var app in apps)
            {
                var fresh = show && window.HasNew(app.categories);
                if (fresh && app.New == null) app.New = window.AddNewFrame(highlightTemplate, app.button.transform);
                if (app.New != null && app.New.activeSelf != fresh) app.New.SetActive(fresh);
            }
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
                    UpdateNew();
                    break;
                case State.Desktop:
                    UpdateNew();
                    if (!closeMenu.WasPressedThisFrame() && !back.WasPressedThisFrame()) break;
                    if (AppOpen) CloseApp();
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

        private void CloseApp()
        {
            if (window.IsOpen) window.Close();
            if (music != null) music.Close();
        }

        // 앱을 닫고 바탕화면으로 둔 채 시선을 되돌린다. 커서는 곧바로 잠그고, 시선이 다 돌아올 때까지 조작만 멈춘다.
        private void TurnOff()
        {
            CloseApp();
            raycaster.enabled = false;
            controller.Frozen = true;
            controller.MenuOpen = false;
            Begin(State.ZoomOut);
            UpdateNew();
        }
    }
}
