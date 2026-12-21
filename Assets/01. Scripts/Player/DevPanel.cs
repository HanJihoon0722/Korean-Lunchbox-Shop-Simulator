// 에디터와 개발 빌드에서 ~로 여닫는 개발자 패널. 게임 언어를 바꾸고, 포장 손님과 배달 주문을 바로 들인다
using Dosirak.Orders;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;

namespace Dosirak.Player
{
    public class DevPanel : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [Tooltip("IMGUI는 TMP 에셋을 쓸 수 없어 배민 주아체 TTF를 직접 받는다.")]
        [SerializeField] private Font font;
        [SerializeField] private int fontSize = 20;
        [Tooltip("이 화면 높이(1080p) 기준 크기로 그리고, 화면 높이에 맞춰 늘리거나 줄인다.")]
        [SerializeField] private float referenceHeight = 1080f;
        [SerializeField] private Rect area = new Rect(20f, 20f, 320f, 350f);
        [Tooltip("일반 손님 입장 버튼이 손님을 만드는 스포너.")]
        [SerializeField] private CustomerSpawner spawner;
        [Tooltip("배달 손님 입장 버튼이 주문을 띄우는 포스기.")]
        [SerializeField] private PosTerminal pos;

        // 언어 코드와 패널에 보일 이름. 개발자 도구라 번역하지 않고 한국어로 고정한다(배민 주아체에 중국어, 일본어 글자가 없다).
        private static readonly string[] Codes = { "ko", "en", "zh-Hans", "ja" };
        private static readonly string[] Labels = { "한국어", "영어", "중국어", "일본어" };

        private InputAction toggle;
        private InputAction closeMenu;
        private bool open;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            toggle = map.FindAction("DevPanel", true);
            closeMenu = map.FindAction("CloseMenu", true);
            // 출시 빌드에서는 열리지 않는다. 에디터는 늘 개발 빌드로 친다.
            if (!Debug.isDebugBuild) enabled = false;
        }

        private void OnDisable()
        {
            if (open) SetOpen(false);
        }

        private void Update()
        {
            if (open)
            {
                if (toggle.WasPressedThisFrame() || closeMenu.WasPressedThisFrame()) SetOpen(false);
            }
            // 구매 창처럼 다른 메뉴가 열려 있으면 열지 않는다. 닫을 때 그 메뉴의 커서 상태를 건드리지 않기 위해서다.
            else if (toggle.WasPressedThisFrame() && !controller.MenuOpen) SetOpen(true);
        }

        private void SetOpen(bool value)
        {
            open = value;
            controller.MenuOpen = value;
        }

        private void OnGUI()
        {
            if (!open) return;
            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label) { font = font, fontSize = fontSize };
                buttonStyle = new GUIStyle(GUI.skin.button) { font = font, fontSize = fontSize };
            }

            var scale = Screen.height / referenceHeight;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            GUILayout.BeginArea(area, GUI.skin.box);
            GUILayout.Label("개발자 패널 (~로 닫기)", labelStyle);
            GUILayout.Space(8f);
            GUILayout.Label("언어", labelStyle);
            var current = LocalizationSettings.SelectedLocale;
            for (var i = 0; i < Codes.Length; i++)
            {
                var selected = current != null && current.Identifier.Code == Codes[i];
                if (GUILayout.Button(selected ? $"{Labels[i]} (지금)" : Labels[i], buttonStyle) && !selected)
                    LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(Codes[i]);
            }
            GUILayout.Space(8f);
            GUILayout.Label("손님", labelStyle);
            if (GUILayout.Button("일반 손님 입장", buttonStyle) && spawner != null) spawner.SpawnNow();
            if (GUILayout.Button(pos != null && pos.Ringing ? "배달 손님 입장 (주문이 떠 있음)" : "배달 손님 입장", buttonStyle) && pos != null) pos.Ring();
            GUILayout.EndArea();
        }
    }
}
