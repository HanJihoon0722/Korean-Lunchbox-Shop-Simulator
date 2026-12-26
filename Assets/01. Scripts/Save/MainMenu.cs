// 게임을 켜면 나오는 메인 화면. 노을 진 가게 앞 거리를 실시간으로 비추며 로고와 버튼, 저장 칸 셋을 보이고, 고르면 화면을 덮고 씬을 다시 열어 게임을 시작한다
using System.Collections;
using Dosirak.Orders;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Save
{
    // 메인 화면에서 쓰지 않는 것을 깨어나기 전에 꺼 둔다.
    [DefaultExecutionOrder(-1000)]
    public class MainMenu : MonoBehaviour
    {
        [Header("배경")]
        [Tooltip("거리를 비추는 카메라. 게임 중에는 꺼 둔다.")]
        [SerializeField] private GameObject view;
        [Tooltip("메인 화면에서 끄는 것들(플레이어, HUD, 튜토리얼 등).")]
        [SerializeField] private GameObject[] gameOnly;
        [Tooltip("메인 화면에서는 거리 카메라 자리로 옮긴다. 야외 소리와 음악은 플레이어 카메라가 있는 자리로 크기를 정한다.")]
        [SerializeField] private Transform player;
        [SerializeField] private BusinessDay day;
        [Tooltip("배경의 시각(시).")]
        [SerializeField] private float hour = 18.25f;
        [SerializeField] private ShopBlind[] blinds;
        [SerializeField] private ShopSign sign;

        [Header("첫 화면")]
        [SerializeField] private GameObject home;
        [SerializeField] private Button startButton;
        [SerializeField] private TMP_Text startText;
        [SerializeField] private Button settingsButton;
        [SerializeField] private TMP_Text settingsText;
        [SerializeField] private Button quitButton;
        [SerializeField] private TMP_Text quitText;
        [SerializeField] private PauseMenu pause;

        [Header("저장 칸")]
        [SerializeField] private GameObject slots;
        [SerializeField] private TMP_Text slotsTitle;
        [SerializeField] private SaveSlotCard[] cards;
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backText;

        [Header("화면 덮개")]
        [Tooltip("씬을 다시 여는 동안 화면을 덮는 검은 판.")]
        [SerializeField] private CanvasGroup cover;
        [SerializeField] private TMP_Text coverText;
        [SerializeField] private float fadeSeconds = 0.5f;
        [SerializeField] private SaveGame save;

        [Header("에디터")]
        [Tooltip("에디터에서 플레이할 때 메인 화면을 건너뛰고 바로 첫날을 시작한다. 이때는 저장되지 않는다.")]
        [SerializeField] private bool skipInEditor;

        private bool leaving;

        private bool Showing => SaveSession.Slot < 0 && !(Application.isEditor && skipInEditor);

        private void Awake()
        {
            var showing = Showing;
            view.SetActive(showing);
            home.SetActive(showing);
            slots.SetActive(false);
            cover.alpha = 1f;
            cover.blocksRaycasts = true;
            coverText.text = "";
            if (!showing) return;
            foreach (var go in gameOnly) go.SetActive(false);
            player.position = view.transform.position;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            startButton.onClick.AddListener(OpenSlots);
            settingsButton.onClick.AddListener(() => pause.OpenSettings());
            quitButton.onClick.AddListener(Application.Quit);
            backButton.onClick.AddListener(CloseSlots);
            foreach (var card in cards) card.Chosen += (slot, data) => Leave(() => SaveSession.Play(slot, data));
        }

        private IEnumerator Start()
        {
            if (Showing)
            {
                startText.text = Loc.Get("title.start");
                settingsText.text = Loc.Get("title.settings");
                quitText.text = Loc.Get("pause.quit");
                day.JumpTo(hour * 60f);
                foreach (var blind in blinds) blind.ShowRaised();
                var newest = SaveFiles.Newest();
                sign.SetName(newest != null ? newest.shopName : Loc.Get("sign.defaultName"));
            }
            else if (!save.Ready) coverText.text = Loc.Get("title.loading");
            // 저장을 다 되돌리고, 첫 프레임의 끊김이 지난 뒤에 화면을 연다.
            while (!save.Ready) yield return null;
            yield return null;
            yield return null;
            coverText.text = "";
            yield return Fade(1f, 0f);
            cover.blocksRaycasts = false;
        }

        // Esc 메뉴의 "메인 화면으로".
        public void ReturnToTitle() => Leave(() => SaveSession.ToTitle());

        private void OpenSlots()
        {
            home.SetActive(false);
            slots.SetActive(true);
            slotsTitle.text = Loc.Get("save.title");
            backText.text = Loc.Get("save.back");
            for (var i = 0; i < cards.Length; i++) cards[i].Show(i);
        }

        private void CloseSlots()
        {
            slots.SetActive(false);
            home.SetActive(true);
        }

        private void Leave(System.Func<AsyncOperation> load)
        {
            if (leaving) return;
            leaving = true;
            StopAllCoroutines();
            StartCoroutine(Cover(load));
        }

        private IEnumerator Cover(System.Func<AsyncOperation> load)
        {
            cover.blocksRaycasts = true;
            yield return Fade(cover.alpha, 1f);
            coverText.text = Loc.Get("title.loading");
            yield return null;
            load();
        }

        // 게임이 멈춰 있어도(Esc 메뉴) 같은 빠르기로 바뀐다.
        private IEnumerator Fade(float from, float to)
        {
            for (var t = 0f; t < 1f; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeSeconds)
            {
                cover.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }
            cover.alpha = to;
        }
    }
}
