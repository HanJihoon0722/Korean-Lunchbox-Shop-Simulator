// Esc로 여는 메뉴. 여는 동안 게임과 소리를 멈추고, 계속하기, 음량 조절, 메인 메뉴, 게임 종료를 보인다. 메인 화면에서는 음량만 있는 설정 창으로 쓴다
using Dosirak.Audio;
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
        [SerializeField] private VolumeSettings volumes;
        [SerializeField] private GameObject root;
        [Tooltip("메뉴 판. 메인 화면의 설정 창에서는 버튼이 적어 높이를 줄인다.")]
        [SerializeField] private RectTransform panel;
        [SerializeField] private float settingsHeight = 510f;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text volumeTitle;
        [SerializeField] private Button resumeButton;
        [SerializeField] private TMP_Text resumeText;
        [SerializeField] private Button quitButton;
        [SerializeField] private TMP_Text quitText;
        [SerializeField] private Button titleButton;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private MainMenu mainMenu;
        [Tooltip("메인 메뉴나 종료 버튼을 한 번 누르면 나오는 안내.")]
        [SerializeField] private TMP_Text quitNote;
        [SerializeField] private Color buttonTextColor = new Color(0.17f, 0.13f, 0.09f);
        [Tooltip("한 번 누른 뒤의 버튼 색과 글자 색.")]
        [SerializeField] private Color askedColor = new Color(0.85f, 0.24f, 0.18f);
        [SerializeField] private Color askedTextColor = Color.white;

        private InputAction closeMenu;
        // 지난 프레임에 자유롭게 움직이고 있었는지. PC나 건설 모드를 Esc로 닫은 그 누르기로 메뉴가 열리지 않게 한다.
        private bool wasFree;
        private bool open;
        private bool quitAsked;
        private bool titleAsked;
        // 메인 화면에서 설정 창으로 열려 있는지. 게임을 멈추지 않는다.
        private bool settings;
        private float timeScale;

        private void Awake()
        {
            closeMenu = actions.FindActionMap("Player", true).FindAction("CloseMenu", true);
            resumeButton.onClick.AddListener(Close);
            quitButton.onClick.AddListener(Quit);
            titleButton.onClick.AddListener(ReturnToTitle);
            root.SetActive(false);
        }

        // 다른 화면이 같은 프레임에 Esc를 먼저 처리한 뒤에 본다.
        private void LateUpdate()
        {
            var pressed = closeMenu.WasPressedThisFrame();
            if (settings)
            {
                if (pressed) Close();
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

        // 메인 화면의 설정. 음량과 닫기만 보인다.
        public void OpenSettings()
        {
            settings = true;
            root.SetActive(true);
            // 플레이어가 꺼져 있어 입력 액션도 꺼져 있다. Esc로 닫을 수 있게 이것만 켠다.
            closeMenu.Enable();
            Label("pause.settings", "pause.close");
            panel.sizeDelta = new Vector2(panel.sizeDelta.x, settingsHeight);
            titleButton.gameObject.SetActive(false);
            quitButton.gameObject.SetActive(false);
        }

        private void Close()
        {
            if (!settings)
            {
                SetOpen(false);
                return;
            }
            settings = false;
            closeMenu.Disable();
            root.SetActive(false);
            volumes.Save();
        }

        private void Label(string titleKey, string resumeKey)
        {
            title.text = Loc.Get(titleKey);
            volumeTitle.text = Loc.Get("pause.volume");
            resumeText.text = Loc.Get(resumeKey);
            quitNote.text = "";
            volumes.RefreshTexts();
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
                volumes.Save();
                return;
            }
            timeScale = Time.timeScale;
            Time.timeScale = 0f;
            Label("pause.title", "pause.resume");
            ResetButtons();
        }

        private void ResetButtons()
        {
            quitText.text = Loc.Get("pause.quit");
            titleText.text = Loc.Get("pause.toTitle");
            quitNote.text = "";
            quitAsked = titleAsked = false;
            Paint(quitButton, quitText, false);
            Paint(titleButton, titleText, false);
        }

        private void Paint(Button button, TMP_Text text, bool asked)
        {
            button.image.color = asked ? askedColor : Color.white;
            text.color = asked ? askedTextColor : buttonTextColor;
        }

        // 하루를 마칠 때만 저장되므로 두 버튼 모두 누르면 빨개지며 알려 주고, 한 번 더 눌러야 나간다.
        private void ReturnToTitle()
        {
            if (!titleAsked)
            {
                ResetButtons();
                titleAsked = true;
                Paint(titleButton, titleText, true);
                quitNote.text = Loc.Get("pause.leaveNote");
                return;
            }
            volumes.Save();
            mainMenu.ReturnToTitle();
        }

        private void Quit()
        {
            if (!quitAsked)
            {
                ResetButtons();
                quitAsked = true;
                Paint(quitButton, quitText, true);
                quitNote.text = Loc.Get("pause.leaveNote");
                return;
            }
            volumes.Save();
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
