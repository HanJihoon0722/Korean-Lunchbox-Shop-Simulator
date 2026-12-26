// 전체, 효과음, 배경 음량 슬라이더를 믹서에 잇고 값을 컴퓨터에 저장하는 컴포넌트
using System;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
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
        }

        // 열 때마다 지금 언어로 이름을 다시 쓴다.
        public void RefreshTexts()
        {
            foreach (var row in rows) row.label.text = Loc.Get(row.labelKey);
        }

        public void Save() => PlayerPrefs.Save();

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
