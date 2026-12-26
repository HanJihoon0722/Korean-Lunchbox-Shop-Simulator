// Esc로 여는 메뉴. 여는 동안 게임과 소리를 멈추고, 계속하기, 음량 조절, 게임 종료를 보인다
using Dosirak.Audio;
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
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text volumeTitle;
        [SerializeField] private Button resumeButton;
        [SerializeField] private TMP_Text resumeText;
        [SerializeField] private Button quitButton;
        [SerializeField] private TMP_Text quitText;
        [Tooltip("종료 버튼을 한 번 누르면 나오는 안내.")]
        [SerializeField] private TMP_Text quitNote;

        private InputAction closeMenu;
        // 지난 프레임에 자유롭게 움직이고 있었는지. PC나 건설 모드를 Esc로 닫은 그 누르기로 메뉴가 열리지 않게 한다.
        private bool wasFree;
        private bool open;
        private bool quitAsked;
        private float timeScale;

        private void Awake()
        {
            closeMenu = actions.FindActionMap("Player", true).FindAction("CloseMenu", true);
            resumeButton.onClick.AddListener(() => SetOpen(false));
            quitButton.onClick.AddListener(Quit);
            root.SetActive(false);
        }

        // 다른 화면이 같은 프레임에 Esc를 먼저 처리한 뒤에 본다.
        private void LateUpdate()
        {
            var pressed = closeMenu.WasPressedThisFrame();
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
            quitAsked = false;
            title.text = Loc.Get("pause.title");
            volumeTitle.text = Loc.Get("pause.volume");
            resumeText.text = Loc.Get("pause.resume");
            quitText.text = Loc.Get("pause.quit");
            quitNote.text = "";
            volumes.RefreshTexts();
        }

        // 저장 기능이 없어 끄면 진행이 사라진다. 한 번 더 눌러야 끈다.
        private void Quit()
        {
            if (!quitAsked)
            {
                quitAsked = true;
                quitText.text = Loc.Get("pause.quitAgain");
                quitNote.text = Loc.Get("pause.quitNote");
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
