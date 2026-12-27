// PC의 워터멜론 앱 창. 곡 칸을 눌러 배경음악을 고르고, 재생과 멈춤, 앞뒤 곡 넘기기, 재생 위치 옮기기를 한다
using System.Collections.Generic;
using Dosirak.Audio;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Shop
{
    public class MusicWindow : MonoBehaviour
    {
        [SerializeField] private MusicPlayer player;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Button closeButton;
        [Header("지금 나오는 곡")]
        [SerializeField] private TMP_Text stateText;
        [SerializeField] private TMP_Text trackText;
        [SerializeField] private TMP_Text moodText;
        [SerializeField] private TMP_Text elapsedText;
        [SerializeField] private TMP_Text lengthText;
        [Tooltip("진행 막대(0~1). 누르거나 끌면 그 자리부터 나온다.")]
        [SerializeField] private Slider progress;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button toggleButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Image toggleIcon;
        [SerializeField] private Sprite playSprite;
        [SerializeField] private Sprite pauseSprite;
        [Tooltip("음량 슬라이더 이름. 슬라이더 값은 VolumeSettings가 Esc 메뉴와 함께 맞춘다.")]
        [SerializeField] private TMP_Text volumeLabel;
        [Header("곡 칸")]
        [Tooltip("곡 칸의 본. 꺼 둔 채로 두고 복제해 쓴다. 자식 \"번호\", \"이름\", \"느낌\", \"길이\"(TMP)를 가진다.")]
        [SerializeField] private Button rowTemplate;
        [SerializeField] private Color rowColor = new Color(1f, 1f, 1f, 0.08f);
        [SerializeField] private Color selectedRowColor = new Color(0.94f, 0.36f, 0.38f);
        [Tooltip("빈 칸 전체에 곱하는 불투명도.")]
        [SerializeField, Range(0f, 1f)] private float emptyAlpha = 0.4f;

        private readonly List<Button> rows = new List<Button>();
        private int shownTrack;
        private bool shownPlaying;

        public bool IsOpen => panel.activeSelf;

        private void Awake()
        {
            panel.SetActive(false);
            rowTemplate.gameObject.SetActive(false);
            closeButton.onClick.AddListener(Close);
            previousButton.onClick.AddListener(() => player.Step(-1));
            toggleButton.onClick.AddListener(player.Toggle);
            nextButton.onClick.AddListener(() => player.Step(1));
            progress.onValueChanged.AddListener(value => player.Seek(value * player.Tracks[player.Current].clip.length));
            for (var i = 0; i < player.Tracks.Length; i++)
            {
                var index = i;
                var row = Instantiate(rowTemplate, rowTemplate.transform.parent);
                row.gameObject.SetActive(true);
                row.onClick.AddListener(() => player.Select(index));
                rows.Add(row);
            }
        }

        // 열 때마다 지금 언어로 글자를 다시 쓴다.
        public void Open()
        {
            panel.SetActive(true);
            titleText.text = Loc.Get("pc.musicApp");
            volumeLabel.text = Loc.Get("volume.bgm");
            for (var i = 0; i < rows.Count; i++)
            {
                var track = player.Tracks[i];
                var empty = track.clip == null;
                rows[i].interactable = !empty;
                rows[i].GetComponent<CanvasGroup>().alpha = empty ? emptyAlpha : 1f;
                SetText(rows[i], "번호", (i + 1).ToString());
                SetText(rows[i], "이름", Loc.Get(empty ? "music.empty" : track.titleKey));
                SetText(rows[i], "느낌", empty ? "" : Loc.Get(track.moodKey));
                SetText(rows[i], "길이", empty ? "" : Clock(track.clip.length));
            }
            ShowTrack();
        }

        public void Close() => panel.SetActive(false);

        private void Update()
        {
            if (!IsOpen) return;
            if (shownTrack != player.Current || shownPlaying != player.IsPlaying) ShowTrack();
            if (player.Current < 0) return;
            var length = player.Tracks[player.Current].clip.length;
            elapsedText.text = Clock(player.Elapsed);
            progress.SetValueWithoutNotify(player.Elapsed / length);
        }

        private void ShowTrack()
        {
            shownTrack = player.Current;
            shownPlaying = player.IsPlaying;
            var track = shownTrack < 0 ? null : player.Tracks[shownTrack];
            stateText.text = track == null ? "" : Loc.Get(shownPlaying ? "music.playing" : "music.paused");
            trackText.text = Loc.Get(track == null ? "music.none" : track.titleKey);
            moodText.text = track == null ? "" : Loc.Get(track.moodKey);
            elapsedText.text = Clock(0f);
            lengthText.text = Clock(track == null ? 0f : track.clip.length);
            progress.interactable = track != null;
            toggleIcon.sprite = shownPlaying ? pauseSprite : playSprite;
            for (var i = 0; i < rows.Count; i++) rows[i].image.color = i == shownTrack ? selectedRowColor : rowColor;
        }

        private static void SetText(Button row, string child, string text) => row.transform.Find(child).GetComponent<TMP_Text>().text = text;

        private static string Clock(float seconds) => $"{(int)seconds / 60}:{(int)seconds % 60:00}";
    }
}
