// Esc로 여는 메뉴. 여는 동안 게임과 효과음을 멈추고(음악과 환경음은 이어진다), 계속하기, 설정, 탈출, 메인 메뉴, 게임 종료를 보인다. 메인 화면의 설정도 여기서 연다
using Dosirak.Save;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Dosirak.Player
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private GameObject root;
        [Tooltip("메뉴 판. 설정 창이 떠 있는 동안에는 숨긴다.")]
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text title;
        [SerializeField] private Button resumeButton;
        [SerializeField] private TMP_Text resumeText;
        [SerializeField] private SettingsWindow window;
        [SerializeField] private Button settingsButton;
        [SerializeField] private TMP_Text settingsText;
        [Tooltip("끼이거나 맵 밖으로 나갔을 때 뒷마당으로 되돌리는 버튼.")]
        [SerializeField] private Button escapeButton;
        [SerializeField] private TMP_Text escapeText;
        [SerializeField] private PlayerRescue rescue;
        [SerializeField] private Button quitButton;
        [SerializeField] private AskButton quitAsk;
        [SerializeField] private TMP_Text quitText;
        [SerializeField] private Button titleButton;
        [SerializeField] private AskButton titleAsk;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private MainMenu mainMenu;
        [Tooltip("메인 메뉴나 종료 버튼을 한 번 누르면 나오는 안내.")]
        [SerializeField] private TMP_Text quitNote;

        private InputAction closeMenu;
        // 지난 프레임에 자유롭게 움직이고 있었는지. PC나 건설 모드를 Esc로 닫은 그 누르기로 메뉴가 열리지 않게 한다.
        private bool wasFree;
        private bool open;
        // 메인 화면에서 설정 창만 열려 있는지. 게임을 멈추지 않는다.
        private bool settings;
        private float timeScale;

        private void Awake()
        {
            closeMenu = actions.FindActionMap("Player", true).FindAction("CloseMenu", true);
            resumeButton.onClick.AddListener(() => SetOpen(false));
            settingsButton.onClick.AddListener(() => ShowSettings("settings.back"));
            window.BackButton.onClick.AddListener(CloseSettings);
            escapeButton.onClick.AddListener(Escape);
            quitButton.onClick.AddListener(Quit);
            titleButton.onClick.AddListener(ReturnToTitle);
            root.SetActive(false);
        }

        // 다른 화면이 같은 프레임에 Esc를 먼저 처리한 뒤에 본다.
        private void LateUpdate()
        {
            var pressed = closeMenu.WasPressedThisFrame();
            if (window.Shown)
            {
                if (pressed) CloseSettings();
                return;
            }
            if (open)
            {
                if (pressed) SetOpen(false);
                return;
            }
            // 에디터는 Esc를 누르면 커서를 풀어 버리므로 이번 프레임의 커서 상태는 보지 않는다.
            if (pressed && wasFree && !controller.MenuOpen && !controller.Frozen)
            {
                SetOpen(true);
                return;
            }
            wasFree = controller.IsActive && !interactor.InteriorMode;
        }

        // 설정 창은 메뉴 판 자리에 대신 보인다.
        private void ShowSettings(string backKey)
        {
            ResetButtons();
            panel.SetActive(false);
            window.Show(backKey);
        }

        // 메인 화면의 설정. 메뉴 판 없이 설정 창만 보인다.
        public void OpenSettings()
        {
            settings = true;
            root.SetActive(true);
            // 플레이어가 꺼져 있어 입력 액션도 꺼져 있다. Esc로 닫을 수 있게 이것만 켠다.
            closeMenu.Enable();
            ShowSettings("pause.close");
        }

        private void CloseSettings()
        {
            window.Hide();
            panel.SetActive(true);
            if (!settings) return;
            settings = false;
            closeMenu.Disable();
            root.SetActive(false);
        }

        private void SetOpen(bool value)
        {
            open = value;
            wasFree = false;
            root.SetActive(value);
            controller.MenuOpen = value;
            AudioListener.pause = value;
            if (!value)
            {
                Time.timeScale = timeScale;
                return;
            }
            timeScale = Time.timeScale;
            Time.timeScale = 0f;
            title.text = Loc.Get("pause.title");
            resumeText.text = Loc.Get("pause.resume");
            settingsText.text = Loc.Get("pause.settings");
            escapeText.text = Loc.Get("pause.escape");
            ResetButtons();
        }

        private void Escape()
        {
            SetOpen(false);
            rescue.Rescue();
        }

        private void ResetButtons()
        {
            quitText.text = Loc.Get("pause.quit");
            titleText.text = Loc.Get("pause.toTitle");
            quitNote.text = "";
            quitAsk.Asked = titleAsk.Asked = false;
        }

        // 하루를 마칠 때만 저장되므로 두 버튼 모두 누르면 빨개지며 알려 주고, 한 번 더 눌러야 나간다.
        private void ReturnToTitle()
        {
            if (!titleAsk.Asked)
            {
                ResetButtons();
                titleAsk.Asked = true;
                quitNote.text = Loc.Get("pause.leaveNote");
                return;
            }
            mainMenu.ReturnToTitle();
        }

        private void Quit()
        {
            if (!quitAsk.Asked)
            {
                ResetButtons();
                quitAsk.Asked = true;
                quitNote.text = Loc.Get("pause.leaveNote");
                return;
            }
            Application.Quit();
        }

        // 메뉴를 연 채 플레이를 끝내도 멈춤이 남지 않게 한다.
        private void OnDestroy()
        {
            if (!open) return;
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
}
