// 설정 창의 오디오 탭. 전체, 효과음, 배경 음량 슬라이더를 믹서에 잇고, 다른 창을 보는 동안 소리를 낼지 고른다. 값은 컴퓨터에 저장한다
using System;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Dosirak.Audio
{
    public class VolumeSettings : MonoBehaviour
    {
        [Serializable]
        private struct Row
        {
            [Tooltip("믹서에 노출한 음량 값 이름이자 저장 이름.")]
            public string parameter;
            public string labelKey;
            public Slider slider;
            public TMP_Text label;
            public TMP_Text percent;
            [Tooltip("다른 화면(워터멜론 앱)에 있는 같은 음량의 슬라이더와 글자. 한쪽을 움직이면 다른 쪽도 움직인다. 비우면 없다.")]
            public Slider twin;
            public TMP_Text twinPercent;
            [Tooltip("움직이는 동안 크기를 들려주는 재생기. 비우면 소리가 없다.")]
            public AudioSource sample;
        }

        [SerializeField] private AudioMixer mixer;
        [SerializeField] private Row[] rows;
        [SerializeField, Range(0f, 1f)] private float defaultVolume = 0.8f;
        [Tooltip("움직이는 동안 들려주는 소리 사이의 간격(초).")]
        [SerializeField] private float sampleGap = 0.15f;

        [Header("백그라운드 소리. 다른 창을 보는 동안 소리를 낼지")]
        [SerializeField] private TMP_Text backgroundLabel;
        [SerializeField] private TMP_Text backgroundValue;
        [Tooltip("왼쪽은 끔, 오른쪽은 켬이다.")]
        [SerializeField] private Button backgroundOff;
        [SerializeField] private Button backgroundOn;
        [Tooltip("이름에 마우스를 올리면 그 줄 아래에 뜨는 설명.")]
        [SerializeField] private GameObject backgroundTip;
        [SerializeField] private TMP_Text backgroundTipText;

        private const string BackgroundName = "BackgroundSound";
        private bool background;
        private float nextSample;

        // 믹서 값은 Awake에서 넣으면 무시되므로 Start에서 넣는다.
        private void Start()
        {
            foreach (var row in rows)
            {
                var value = PlayerPrefs.GetFloat(row.parameter, defaultVolume);
                if (row.sample != null) row.sample.ignoreListenerPause = true;
                Apply(row, value);
                row.slider.onValueChanged.AddListener(v => Change(row, v));
                if (row.twin != null) row.twin.onValueChanged.AddListener(v => Change(row, v));
            }
            background = PlayerPrefs.GetInt(BackgroundName, 1) == 1;
            backgroundOff.onClick.AddListener(() => SetBackground(false));
            backgroundOn.onClick.AddListener(() => SetBackground(true));
            OnApplicationFocus(Application.isFocused);
            backgroundLabel.raycastTarget = true;
            var trigger = backgroundLabel.gameObject.AddComponent<EventTrigger>();
            AddHover(trigger, EventTriggerType.PointerEnter, true);
            AddHover(trigger, EventTriggerType.PointerExit, false);
        }

        // 듣는 쪽의 크기만 바꾸므로 소리는 조용히 계속 흐르고, 돌아오면 그 자리부터 들린다.
        private void OnApplicationFocus(bool focused) => AudioListener.volume = focused || background ? 1f : 0f;

        private void OnDestroy() => AudioListener.volume = 1f;

        private void AddHover(EventTrigger trigger, EventTriggerType type, bool shown)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(_ => backgroundTip.SetActive(shown));
            trigger.triggers.Add(entry);
        }

        private void SetBackground(bool value)
        {
            background = value;
            PlayerPrefs.SetInt(BackgroundName, value ? 1 : 0);
            RefreshTexts();
        }

        // 열 때마다 지금 언어로 이름을 다시 쓴다.
        public void RefreshTexts()
        {
            foreach (var row in rows) row.label.text = Loc.Get(row.labelKey);
            backgroundLabel.text = Loc.Get("settings.background");
            backgroundValue.text = Loc.Get(background ? "settings.background.on" : "settings.background.off");
            backgroundTipText.text = Loc.Get("settings.background.tip");
            backgroundTip.SetActive(false);
            backgroundOff.interactable = background;
            backgroundOn.interactable = !background;
        }

        private void Change(Row row, float value)
        {
            PlayerPrefs.SetFloat(row.parameter, value);
            Apply(row, value);
            if (row.sample == null || Time.unscaledTime < nextSample) return;
            nextSample = Time.unscaledTime + sampleGap;
            row.sample.Play();
        }

        // 두 슬라이더와 글자를 맞추고 믹서에 넣는다. 믹서는 데시벨을 쓴다. 0은 들리지 않는 -80dB다.
        private void Apply(Row row, float value)
        {
            mixer.SetFloat(row.parameter, value > 0.0001f ? 20f * Mathf.Log10(value) : -80f);
            var percent = $"{Mathf.RoundToInt(value * 100f)}%";
            row.slider.SetValueWithoutNotify(value);
            row.percent.text = percent;
            if (row.twin == null) return;
            row.twin.SetValueWithoutNotify(value);
            row.twinPercent.text = percent;
        }
    }
}
