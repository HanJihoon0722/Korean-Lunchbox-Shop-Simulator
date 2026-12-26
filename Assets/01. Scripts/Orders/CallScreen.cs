// 통화 화면. 게임을 멈추고 화면을 어둡게 한 뒤, 아래 대화 창에 한 글자씩 말을 찍고 오른쪽에 손님(일반은 검은 모습, 스토리는 사진)을 세우며, 마지막에 수락과 거절을 고르게 한다
using System;
using System.Collections;
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Player;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    public class CallScreen : MonoBehaviour
    {
        // 말 한 줄. 손님이 하는 말이 아니면 사장(플레이어)이 하는 말이다.
        public readonly struct Line
        {
            public readonly bool Guest;
            public readonly string Text;
            // 0보다 크면 말이 아니라, 대화 창을 내리고 동작만 보이는 시간(초)이다.
            public readonly float SilentSeconds;

            public Line(bool guest, string text)
            {
                Guest = guest;
                Text = text;
                SilentSeconds = 0f;
            }

            public Line(float silentSeconds)
            {
                Guest = true;
                Text = "";
                SilentSeconds = silentSeconds;
            }
        }

        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;

        [Header("화면")]
        [SerializeField] private GameObject root;
        [Tooltip("화면 전체를 어둡게 덮는 그림과 그 진하기.")]
        [SerializeField] private CanvasGroup dim;
        [SerializeField] private float dimSeconds = 0.12f;
        [Tooltip("아래에서 올라오는 대화 창. 씬에 놓인 자리가 다 올라온 자리다.")]
        [SerializeField] private RectTransform box;
        [SerializeField] private float boxSeconds = 0.25f;
        [Tooltip("오른쪽 밖에서 들어오는 손님. 씬에 놓인 자리가 다 들어온 자리다.")]
        [SerializeField] private RectTransform guest;
        [SerializeField] private CanvasGroup guestGlow;
        [SerializeField] private RawImage guestImage;
        [SerializeField] private float guestSeconds = 0.5f;
        [Tooltip("손님이 말하지 않을 때 손님에게 곱하는 색과 뒤쪽 빛의 세기. 빛의 세기는 사장의 수화기도 같다. 말할 때는 둘 다 1이다.")]
        [SerializeField] private Color quietColor = new Color(0.22f, 0.22f, 0.25f);
        [Tooltip("사진이 보이는 스토리 인물이 말하지 않을 때 곱하는 색. 너무 어두우면 검은 모습과 구별되지 않는다.")]
        [SerializeField] private Color quietPhotoColor = new Color(0.6f, 0.6f, 0.65f);
        [Range(0f, 1f)] [SerializeField] private float quietGlow = 0.12f;
        [Tooltip("말하는 사람이 바뀔 때 밝기가 바뀌는 데 걸리는 시간(초).")]
        [SerializeField] private float quietSeconds = 0.2f;
        [Tooltip("전화를 받고 화면이 어두워지기까지(초). 수화기를 드는 모습이 보인다.")]
        [SerializeField] private float pickUpSeconds = 0.5f;

        [Header("사장의 수화기 (도착 대화처럼 수화기가 없으면 보이지 않는다)")]
        [SerializeField] private CanvasGroup owner;
        [SerializeField] private CanvasGroup ownerGlow;
        [Tooltip("화면 전체에 겹치는 수화기 그림. 어둡게 덮인 진짜 수화기 위에 같은 자리로 놓인다.")]
        [SerializeField] private RawImage ownerImage;
        [Tooltip("사장이 말하지 않을 때 수화기에 곱하는 색.")]
        [SerializeField] private Color quietHandsetColor = new Color(0.42f, 0.42f, 0.46f);

        [Header("말")]
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text speech;
        [Tooltip("1초에 찍는 글자 수.")]
        [SerializeField] private float lettersPerSecond = 26f;
        [Tooltip("다음으로 넘길 수 있을 때 대화 창 오른쪽 아래에 떠다니는 세모.")]
        [SerializeField] private RectTransform arrow;
        [SerializeField] private float arrowSwing = 7f;
        [SerializeField] private float arrowSpeed = 5f;
        [SerializeField] private AudioSource voice;
        [SerializeField] private AudioClip guestLetter;
        [SerializeField] private AudioClip ownerLetter;
        [Tooltip("몇 글자마다 글자 소리를 내는지.")]
        [SerializeField] private int lettersPerSound = 2;
        [Tooltip("글자 소리를 낼 때마다 높낮이에 곱하는 범위.")]
        [SerializeField] private Vector2 letterPitchRange = new Vector2(0.94f, 1.06f);

        [Header("고르기 (위가 수락, 아래가 거절)")]
        [SerializeField] private GameObject choices;
        [SerializeField] private Image[] choiceBoxes;
        [SerializeField] private TMP_Text[] choiceTexts;
        [SerializeField] private Color normalBox = Color.white;
        [SerializeField] private Color pickedBox = new Color(1f, 0.83f, 0.42f);
        [SerializeField] private float pickedScale = 1.06f;
        [Tooltip("고른 칸이 커지고 색이 바뀌는 빠르기(1/초). 클수록 빠르다.")]
        [SerializeField] private float pickedSpeed = 14f;
        [Tooltip("고르기가 뜨고 이 시간(초)이 지나야 고를 수 있다. 대화를 빨리 넘기다 잘못 고르지 않게 한다.")]
        [SerializeField] private float choiceGuard = 0.3f;

        private InputActionMap map;
        private InputAction confirm;
        private InputAction click;
        private InputAction up;
        private InputAction down;
        private InputAction point;
        private Vector2 boxHome;
        private Vector2 guestHome;
        private Vector2 arrowHome;
        private float timeScale;
        private bool open;
        private string guestName;
        // 스토리 인물의 이름과 목소리. 일반 단체의 전화면 null이다.
        private StoryOrderData story;
        private bool photo;
        // 사람을 화면에 세우지 않고 3D 장면 위에 대화 창만 띄우는지(도착 연출).
        private bool staged;
        private Action<int> lineStarted;
        // 손님의 밝기. 1이면 말하는 중, 0이면 듣는 중이다.
        private float guestLight;

        private void Awake()
        {
            map = actions.FindActionMap("Dialogue", true);
            confirm = map.FindAction("Confirm", true);
            click = map.FindAction("Click", true);
            up = map.FindAction("Up", true);
            down = map.FindAction("Down", true);
            point = map.FindAction("Point", true);
            boxHome = box.anchoredPosition;
            guestHome = guest.anchoredPosition;
            arrowHome = arrow.anchoredPosition;
            root.SetActive(false);
        }

        private void OnDisable()
        {
            if (open) Resume();
        }

        // 통화를 시작한다. 말을 다 주고받으면 고르게 하고, 고른 쪽의 말까지 끝나 화면이 닫히면 answered(수락 여부)를 부른다.
        // accepted가 null이면 고르지 않고 talk만 보인 뒤 닫는다(스토리 단체).
        // onLine을 주면 3D 장면에서 나누는 대화다. 화면을 어둡게 하지도 사람 그림을 세우지도 않고, talk의 줄이 시작될 때마다 그 번호로 부른다.
        // speaker는 이름과 목소리를 가진 스토리 인물이다. 주면 portrait가 검은 모습이 아니라 사진이다.
        public void Open(Texture portrait, IReadOnlyList<Line> talk, IReadOnlyList<Line> accepted, IReadOnlyList<Line> rejected, Action<bool> answered, StoryOrderData speaker = null, Action<int> onLine = null)
        {
            if (open) return;
            open = true;
            story = speaker;
            photo = story != null;
            guestName = photo ? story.SpeakerKey : "phone.guestName";
            staged = onLine != null;
            lineStarted = onLine;
            guest.gameObject.SetActive(!staged);
            dim.gameObject.SetActive(!staged);
            guestImage.texture = portrait;
            owner.gameObject.SetActive(false);
            timeScale = Time.timeScale;
            Time.timeScale = 0f;
            controller.MenuOpen = true;
            map.Enable();
            StartCoroutine(Run(talk, accepted, rejected, answered));
        }

        // 들고 있는 수화기를 어두운 화면 위에 다시 보여 사장이 말할 때 빛나게 한다. shot은 화면 전체 크기의 그림이고 spot은 수화기의 자리(0~1)다.
        public void ShowHandset(Texture shot, Vector2 spot)
        {
            ownerImage.texture = shot;
            var glow = (RectTransform)ownerGlow.transform;
            glow.anchorMin = glow.anchorMax = spot;
            owner.gameObject.SetActive(true);
        }

        private void Resume()
        {
            open = false;
            root.SetActive(false);
            map.Disable();
            Time.timeScale = timeScale;
            controller.MenuOpen = false;
        }

        // 게임이 멈춰 있으므로 모든 움직임은 멈추지 않는 시간(unscaled)으로 잰다.
        private IEnumerator Run(IReadOnlyList<Line> talk, IReadOnlyList<Line> accepted, IReadOnlyList<Line> rejected, Action<bool> answered)
        {
            yield return new WaitForSecondsRealtime(pickUpSeconds);
            speech.text = "";
            ShowSpeaker(talk[0]);
            LightGuest(talk[0].Guest ? 1f : 0f);
            arrow.gameObject.SetActive(false);
            choices.SetActive(false);
            root.SetActive(true);
            var total = Mathf.Max(dimSeconds, boxSeconds, guestSeconds);
            for (var t = 0f; t < total; t += Time.unscaledDeltaTime)
            {
                Slide(t / dimSeconds, t / boxSeconds, t / guestSeconds);
                yield return null;
            }
            Slide(1f, 1f, 1f);

            for (var i = 0; i < talk.Count; i++)
            {
                lineStarted?.Invoke(i);
                if (talk[i].SilentSeconds > 0f) yield return Silent(talk[i].SilentSeconds);
                else yield return Say(talk[i]);
            }
            var accept = false;
            if (accepted != null)
            {
                yield return Choose(picked => accept = picked);
                foreach (var line in accept ? accepted : rejected) yield return Say(line);
            }

            for (var t = 0f; t < boxSeconds; t += Time.unscaledDeltaTime)
            {
                var left = 1f - t / boxSeconds;
                Slide(left, left, left);
                yield return null;
            }
            Resume();
            answered(accept);
        }

        // 화면이 어두워지고, 창이 아래에서, 손님이 오른쪽에서 들어온 정도(0~1)를 맞춘다.
        private void Slide(float dark, float panel, float person)
        {
            dim.alpha = Mathf.Clamp01(dark);
            owner.alpha = dim.alpha;
            PlaceBox(panel);
            guest.anchoredPosition = guestHome + Vector2.right * ((1f - Ease(person)) * guest.rect.width * 1.1f);
        }

        private static float Ease(float t) => 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);

        // 대화 창을 내리고 동작만 보인 뒤 빈 창을 다시 올린다.
        private IEnumerator Silent(float seconds)
        {
            yield return SlideBox(1f, 0f);
            speech.text = "";
            yield return new WaitForSecondsRealtime(seconds - boxSeconds);
            yield return SlideBox(0f, 1f);
        }

        private IEnumerator SlideBox(float from, float to)
        {
            for (var t = 0f; t < boxSeconds; t += Time.unscaledDeltaTime)
            {
                PlaceBox(Mathf.Lerp(from, to, t / boxSeconds));
                yield return null;
            }
            PlaceBox(to);
        }

        private void PlaceBox(float panel) => box.anchoredPosition = boxHome + Vector2.down * ((1f - Ease(panel)) * (box.rect.height + boxHome.y + 80f));

        // 한 줄을 한 글자씩 찍는다. 찍는 중에 누르면 다 보이고, 다 보인 뒤에 누르면 다음으로 넘어간다.
        private IEnumerator Say(Line line)
        {
            ShowSpeaker(line);
            speech.text = line.Text;
            speech.maxVisibleCharacters = 0;
            speech.ForceMeshUpdate();
            var count = speech.textInfo.characterCount;
            var shown = 0f;
            var storyVoice = line.Guest && story != null;
            var sound = storyVoice ? story.LetterSound : line.Guest ? guestLetter : ownerLetter;
            var pitch = storyVoice ? story.LetterPitch : 1f;
            var every = storyVoice ? story.LettersPerSound : lettersPerSound;
            var sounded = -every;
            var target = line.Guest ? 1f : 0f;
            yield return null;
            while (shown < count)
            {
                shown = Pressed() ? count : shown + lettersPerSecond * Time.unscaledDeltaTime;
                var letters = Mathf.Min(count, Mathf.FloorToInt(shown));
                speech.maxVisibleCharacters = letters;
                if (letters < count && letters - sounded >= every && !char.IsWhiteSpace(speech.textInfo.characterInfo[letters].character))
                {
                    sounded = letters;
                    voice.pitch = pitch * UnityEngine.Random.Range(letterPitchRange.x, letterPitchRange.y);
                    voice.PlayOneShot(sound);
                }
                LightGuest(Mathf.MoveTowards(guestLight, target, Time.unscaledDeltaTime / quietSeconds));
                yield return null;
            }
            LightGuest(target);
            arrow.gameObject.SetActive(true);
            while (!Pressed())
            {
                arrow.anchoredPosition = arrowHome + Vector2.up * (Mathf.Sin(Time.unscaledTime * arrowSpeed) * arrowSwing);
                yield return null;
            }
            arrow.gameObject.SetActive(false);
        }

        private void ShowSpeaker(Line line) => nameText.text = Loc.Get(line.Guest ? guestName : "phone.ownerName");

        private void LightGuest(float light)
        {
            guestLight = light;
            guestImage.color = Color.Lerp(photo ? quietPhotoColor : quietColor, Color.white, light);
            guestGlow.alpha = Mathf.Lerp(quietGlow, 1f, light);
            ownerImage.color = Color.Lerp(Color.white, quietHandsetColor, light);
            ownerGlow.alpha = Mathf.Lerp(1f, quietGlow, light);
        }

        private bool Pressed() => confirm.WasPressedThisFrame() || click.WasPressedThisFrame();

        // 가운데에 위아래로 놓인 수락과 거절을 고른다. 마우스를 올려 누르거나, 위아래 키로 옮기고 확인 키를 누른다.
        private IEnumerator Choose(Action<bool> picked)
        {
            choiceTexts[0].text = Loc.Get("pos.accept");
            choiceTexts[1].text = Loc.Get("pos.reject");
            foreach (var box in choiceBoxes)
            {
                box.color = normalBox;
                box.rectTransform.localScale = Vector3.one;
            }
            choices.SetActive(true);
            var index = 0;
            var mouse = point.ReadValue<Vector2>();
            for (var wait = 0f; ; wait += Time.unscaledDeltaTime)
            {
                var now = point.ReadValue<Vector2>();
                var over = Array.FindIndex(choiceBoxes, b => RectTransformUtility.RectangleContainsScreenPoint(b.rectTransform, now));
                if (over >= 0 && now != mouse) index = over;
                mouse = now;
                if (up.WasPressedThisFrame()) index = 0;
                if (down.WasPressedThisFrame()) index = 1;
                for (var i = 0; i < choiceBoxes.Length; i++)
                {
                    var step = 1f - Mathf.Exp(-pickedSpeed * Time.unscaledDeltaTime);
                    var scale = Vector3.one * (i == index ? pickedScale : 1f);
                    choiceBoxes[i].color = Color.Lerp(choiceBoxes[i].color, i == index ? pickedBox : normalBox, step);
                    choiceBoxes[i].rectTransform.localScale = Vector3.Lerp(choiceBoxes[i].rectTransform.localScale, scale, step);
                }
                if (wait >= choiceGuard)
                {
                    if (click.WasPressedThisFrame() && over >= 0)
                    {
                        index = over;
                        break;
                    }
                    if (confirm.WasPressedThisFrame()) break;
                }
                yield return null;
            }
            choices.SetActive(false);
            picked(index == 0);
        }
    }
}
