// 섯다 족보와 규칙을 적은 책자 화면. 바닥의 책자를 읽거나 섯다를 치는 중에 펼치고, Esc나 닫기 버튼으로 덮는다
using Dosirak.Player;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Dosirak.Sutda
{
    public class SutdaGuide : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private GameObject root;
        [SerializeField] private Button closeButton;
        [Tooltip("글자 칸과 UI 표의 키. 순서가 같다.")]
        [SerializeField] private TMP_Text[] texts;
        [SerializeField] private string[] keys;

        private InputAction closeMenu;
        private bool ownsMenu;

        public bool IsOpen => root.activeSelf;

        private void Awake()
        {
            closeMenu = actions.FindActionMap("Player", true).FindAction("CloseMenu", true);
            closeButton.onClick.AddListener(Close);
            root.SetActive(false);
        }

        // 섯다 판에서 열면 커서가 이미 풀려 있으므로 메뉴 상태를 건드리지 않는다.
        public void Open()
        {
            if (IsOpen) return;
            ownsMenu = !controller.MenuOpen;
            if (ownsMenu) controller.MenuOpen = true;
            for (var i = 0; i < texts.Length; i++) texts[i].text = Loc.Get(keys[i]);
            root.SetActive(true);
        }

        private void Close()
        {
            root.SetActive(false);
            if (ownsMenu) controller.MenuOpen = false;
        }

        // 같은 Esc로 섯다 판까지 닫히지 않게 판보다 나중에 닫는다.
        private void LateUpdate()
        {
            if (IsOpen && closeMenu.WasPressedThisFrame()) Close();
        }
    }
}
