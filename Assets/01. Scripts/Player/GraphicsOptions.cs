// 설정 창의 그래픽 탭. 화면 모드, 해상도, 수직 동기화, 프레임 제한, 안티 에일리어싱, 그림자 등을 고르고, 적용 버튼을 누르면 바뀌고 컴퓨터에 저장된다
using System;
using System.Collections.Generic;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Dosirak.Player
{
    public class GraphicsOptions : MonoBehaviour
    {
        // rows, defaults 배열의 순서와 같다. 화면에 보이는 순서는 씬에서 줄을 놓은 자리로 정한다.
        private enum Option { Display, Resolution, VSync, FrameLimit, AntiAliasing, RenderScale, Shadows, Occlusion, MotionBlur }

        [Serializable]
        private struct Row
        {
            public TMP_Text label;
            public TMP_Text value;
            public Button previous;
            public Button next;
        }

        [Serializable]
        private struct ShadowLevel
        {
            public int sunResolution;
            [Range(2, 4)] public int sunCascades;
            [Tooltip("이 거리(m)까지 그림자를 그린다.")]
            public float distance;
            public SoftShadowQuality sunSoftness;
            [Tooltip("형광등들이 나눠 쓰는 그림자 그림의 크기.")]
            public int lampResolution;
        }

        // 저장 이름이자 문자열 표 키의 끝부분.
        private static readonly string[] Names = { "display", "resolution", "vsync", "limit", "aa", "scale", "shadow", "ao", "blur" };

        [Tooltip("화면 모드, 해상도, 수직 동기화, 프레임 제한, 안티 에일리어싱, 렌더링 배율, 그림자, 주변 음영, 모션 블러 순서.")]
        [SerializeField] private Row[] rows;
        [SerializeField] private Button applyButton;
        [SerializeField] private TMP_Text applyText;
        [Tooltip("설정 이름에 마우스를 올리면 그 줄 아래에 뜨는 설명.")]
        [SerializeField] private RectTransform tip;
        [SerializeField] private TMP_Text tipText;
        [Tooltip("줄 가운데에서 설명 패널 위쪽 끝까지의 거리.")]
        [SerializeField] private float tipGap = 30f;
        [SerializeField] private Color normalColor = new Color(0.169f, 0.129f, 0.09f);
        [Tooltip("골랐지만 아직 적용하지 않은 값의 글자색.")]
        [SerializeField] private Color pickedColor = new Color(0.8f, 0.4f, 0.05f);
        [Tooltip("고를 수 없는 줄의 글자색.")]
        [SerializeField] private Color lockedColor = new Color(0.169f, 0.129f, 0.09f, 0.3f);
        [Tooltip("저장한 값이 없을 때의 칸 번호. rows와 같은 순서이고, 화면 모드와 해상도는 쓰지 않는다.")]
        [SerializeField] private int[] defaults = { 0, 0, 1, 1, 2, 3, 1, 1, 0 };

        [Header("고를 수 있는 값")]
        [Tooltip("0은 제한 없음이다.")]
        [SerializeField] private int[] frameLimits = { 30, 60, 120, 144, 240, 0 };
        [SerializeField] private float[] renderScales = { 0.5f, 0.7f, 0.85f, 1f };
        [Tooltip("낮음, 보통, 높음.")]
        [SerializeField] private ShadowLevel[] shadowLevels;
        [Tooltip("주변 음영 끔, 보통, 높음에 쓸 렌더러의 번호(URP 에셋의 Renderer List).")]
        [SerializeField] private int[] occlusionRenderers = { 2, 0, 1 };
        [Tooltip("모션 블러 끔, 약하게, 강하게의 볼륨 세기.")]
        [SerializeField] private float[] blurWeights = { 0f, 0.4f, 1f };

        [Header("설정을 받는 것")]
        [Tooltip("메인 화면 카메라, 플레이어 카메라, 손 카메라.")]
        [SerializeField] private UniversalAdditionalCameraData[] cameras;
        [SerializeField] private UniversalAdditionalLightData sun;
        [SerializeField] private Volume motionBlur;

        // 지금 적용된 칸과, 화면에서 고른 칸. 적용 버튼을 눌러야 고른 칸이 적용된다.
        private readonly int[] current = new int[Names.Length];
        private readonly int[] picked = new int[Names.Length];
        private readonly List<Vector2Int> resolutions = new List<Vector2Int>();
        private UniversalRenderPipelineAsset pipeline;

        private void Awake()
        {
            pipeline = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            KeepEditorAsset();
            applyButton.onClick.AddListener(ApplyPicked);
            for (var i = 0; i < rows.Length; i++)
            {
                var option = (Option)i;
                rows[i].previous.onClick.AddListener(() => Step(option, -1));
                rows[i].next.onClick.AddListener(() => Step(option, 1));
                AddTip(rows[i].label, Names[i]);
                // 화면 모드와 해상도는 유니티가 스스로 기억한다.
                if (option <= Option.Resolution) continue;
                current[i] = Mathf.Clamp(PlayerPrefs.GetInt(SaveName(i), defaults[i]), 0, Count(option) - 1);
                Apply(option);
            }
        }

        // 설정 창을 열 때마다 지금 화면 크기와 언어로 다시 쓴다. 지난번에 적용하지 않고 닫은 값은 버린다.
        public void RefreshTexts()
        {
            ReadScreen();
            Array.Copy(current, picked, current.Length);
            tip.gameObject.SetActive(false);
            applyText.text = Loc.Get("graphics.apply");
            for (var i = 0; i < rows.Length; i++) rows[i].label.text = Loc.Get("graphics." + Names[i]);
            Refresh();
        }

        // 문자열 표에 설명(graphics.이름.tip)이 있는 설정만 뜬다.
        private void AddTip(TMP_Text label, string option)
        {
            label.raycastTarget = true;
            var trigger = label.gameObject.AddComponent<EventTrigger>();
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enter.callback.AddListener(_ =>
            {
                var key = $"graphics.{option}.tip";
                if (!Loc.Has(key)) return;
                tipText.text = Loc.Get(key);
                tip.anchoredPosition = new Vector2(tip.anchoredPosition.x, label.rectTransform.anchoredPosition.y - tipGap);
                tip.gameObject.SetActive(true);
            });
            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ => tip.gameObject.SetActive(false));
            trigger.triggers.Add(enter);
            trigger.triggers.Add(exit);
        }

        private static string SaveName(int index) => "Graphics." + Names[index];

        // 창 크기를 손으로 바꿀 수 있으므로 열 때마다 지금 화면을 읽는다.
        private void ReadScreen()
        {
            resolutions.Clear();
            foreach (var r in Screen.resolutions)
            {
                var size = new Vector2Int(r.width, r.height);
                if (!resolutions.Contains(size)) resolutions.Add(size);
            }
            var now = new Vector2Int(Screen.width, Screen.height);
            if (!resolutions.Contains(now)) resolutions.Add(now);
            resolutions.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            current[(int)Option.Resolution] = resolutions.IndexOf(now);
            current[(int)Option.Display] = Screen.fullScreen ? 0 : 1;
        }

        private void Step(Option option, int direction)
        {
            var i = (int)option;
            picked[i] = Mathf.Clamp(picked[i] + direction, 0, Count(option) - 1);
            Refresh();
        }

        private void ApplyPicked()
        {
            for (var i = 0; i < picked.Length; i++)
            {
                if (picked[i] == current[i]) continue;
                current[i] = picked[i];
                if ((Option)i > Option.Resolution) PlayerPrefs.SetInt(SaveName(i), current[i]);
                Apply((Option)i);
            }
            PlayerPrefs.Save();
            Refresh();
        }

        private int Count(Option option)
        {
            switch (option)
            {
                case Option.Resolution: return resolutions.Count;
                case Option.FrameLimit: return frameLimits.Length;
                case Option.AntiAliasing: return 4;
                case Option.RenderScale: return renderScales.Length;
                case Option.Shadows: return shadowLevels.Length;
                case Option.Occlusion: return occlusionRenderers.Length;
                case Option.MotionBlur: return blurWeights.Length;
                default: return 2;
            }
        }

        private void Refresh()
        {
            // 수직 동기화를 켜면 모니터가 프레임을 정하므로 프레임 제한을 고를 수 없다.
            var synced = picked[(int)Option.VSync] == 1;
            var changed = false;
            for (var i = 0; i < rows.Length; i++)
            {
                var option = (Option)i;
                var locked = option == Option.FrameLimit && synced;
                var different = picked[i] != current[i];
                changed |= different;
                rows[i].value.text = ValueText(option);
                rows[i].label.color = locked ? lockedColor : normalColor;
                rows[i].value.color = locked ? lockedColor : different ? pickedColor : normalColor;
                rows[i].previous.interactable = !locked && picked[i] > 0;
                rows[i].next.interactable = !locked && picked[i] < Count(option) - 1;
            }
            applyButton.interactable = changed;
        }

        private string ValueText(Option option)
        {
            var value = picked[(int)option];
            switch (option)
            {
                case Option.Resolution: return $"{resolutions[value].x} x {resolutions[value].y}";
                case Option.FrameLimit: return frameLimits[value] == 0 ? Loc.Get("graphics.limit.none") : frameLimits[value].ToString();
                case Option.RenderScale: return $"{Mathf.RoundToInt(renderScales[value] * 100f)}%";
                default: return Loc.Get($"graphics.{Names[(int)option]}.{value}");
            }
        }

        private void Apply(Option option)
        {
            var value = current[(int)option];
            switch (option)
            {
                case Option.Display:
                case Option.Resolution:
                    var size = resolutions[current[(int)Option.Resolution]];
                    Screen.SetResolution(size.x, size.y, current[(int)Option.Display] == 0 ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
                    break;
                case Option.VSync:
                    QualitySettings.vSyncCount = value;
                    break;
                case Option.FrameLimit:
                    Application.targetFrameRate = frameLimits[value] == 0 ? -1 : frameLimits[value];
                    break;
                case Option.AntiAliasing:
                    // 끔, FXAA, SMAA는 다 그린 화면을 다듬고, MSAA는 그릴 때 가장자리를 여러 번 찍는다.
                    pipeline.msaaSampleCount = value == 3 ? 4 : 1;
                    foreach (var cam in cameras)
                        cam.antialiasing = value == 1 ? AntialiasingMode.FastApproximateAntialiasing
                            : value == 2 ? AntialiasingMode.SubpixelMorphologicalAntiAliasing : AntialiasingMode.None;
                    break;
                case Option.RenderScale:
                    pipeline.renderScale = renderScales[value];
                    break;
                case Option.Shadows:
                    var level = shadowLevels[value];
                    pipeline.mainLightShadowmapResolution = level.sunResolution;
                    pipeline.shadowCascadeCount = level.sunCascades;
                    pipeline.shadowDistance = level.distance;
                    pipeline.additionalLightsShadowmapResolution = level.lampResolution;
                    sun.softShadowQuality = level.sunSoftness;
                    break;
                case Option.Occlusion:
                    foreach (var cam in cameras) cam.SetRenderer(occlusionRenderers[value]);
                    break;
                case Option.MotionBlur:
                    motionBlur.weight = blurWeights[value];
                    break;
            }
        }

#if UNITY_EDITOR
        private Action restore;

        // 에디터에서는 URP 에셋과 품질 설정이 플레이를 끝내도 바뀐 채로 남으므로 처음 값을 기억했다가 되돌린다.
        private void KeepEditorAsset()
        {
            var p = pipeline;
            int msaa = p.msaaSampleCount, sunMap = p.mainLightShadowmapResolution, lampMap = p.additionalLightsShadowmapResolution, cascades = p.shadowCascadeCount;
            float scale = p.renderScale, distance = p.shadowDistance;
            var sync = QualitySettings.vSyncCount;
            restore = () =>
            {
                p.msaaSampleCount = msaa;
                p.mainLightShadowmapResolution = sunMap;
                p.additionalLightsShadowmapResolution = lampMap;
                p.shadowCascadeCount = cascades;
                p.renderScale = scale;
                p.shadowDistance = distance;
                QualitySettings.vSyncCount = sync;
                Application.targetFrameRate = -1;
            };
        }

        private void OnDestroy() => restore?.Invoke();
#else
        private void KeepEditorAsset() { }
#endif
    }
}
