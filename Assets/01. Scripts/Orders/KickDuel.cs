// 스토리 대표와의 발차기 피하기 결투. 노래의 박자에 맞춰 세 방향에서 날아오는 발바닥 노트를 눌러 발을 피하는 리듬게임이고, 지면 약 올리는 대사 뒤에 다시 한다
using System;
using System.Collections;
using System.Collections.Generic;
using Dosirak.Audio;
using Dosirak.Data;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    public class KickDuel : MonoBehaviour
    {
        // 노트가 날아오는 길 하나. 순서는 왼쪽, 위, 오른쪽이다.
        [Serializable]
        private class Lane
        {
            [Tooltip("PlayerControls의 Duel 맵 액션 이름.")]
            public string action;
            [Tooltip("이 방향에서 오는 발차기의 애니메이터 상태.")]
            public string kick;
            [Tooltip("피할 때 카메라가 옮겨 가는 거리(카메라 기준, m)와 기울기(도. x는 위아래, z는 좌우 기울기).")]
            public Vector3 move;
            public Vector3 tilt;
            [Tooltip("노트가 나타나는 자리(키 기준, 캔버스 단위).")]
            public Vector2 from;
            public RectTransform slot;
            public Image key;
            public TMP_Text label;
        }

        [Serializable]
        private struct Note
        {
            [Tooltip("노래의 몇 번째 박인지. 첫 박이 0이다.")]
            public float beat;
            [Tooltip("0 왼쪽, 1 위, 2 오른쪽.")]
            public int lane;
        }

        // 판정 하나. 앞에서부터 완벽, 성공, 스읍(여기까지 피한 것), 빠름, 느림(맞은 것)이다.
        [Serializable]
        private struct Grade
        {
            public string textKey;
            public Color color;
        }

        [SerializeField] private InputActionAsset actions;
        [SerializeField] private CallScreen screen;
        [SerializeField] private Camera cam;
        [SerializeField] private Lane[] lanes = new Lane[0];

        [Header("노래")]
        [SerializeField] private AudioSource song;
        [Tooltip("결투하는 동안 멈춰 둘 가게 배경음악.")]
        [SerializeField] private MusicPlayer shopMusic;
        [Tooltip("노래의 빠르기(1분의 박 수)와 첫 박의 자리(초).")]
        [SerializeField] private float bpm = 119f;
        [SerializeField] private float firstBeat = 0.23f;
        [Tooltip("스피커로 들리기까지 늦는 시간(초). 노트가 소리보다 빠르면 키운다.")]
        [SerializeField] private float soundDelay = 0.03f;
        [Tooltip("박 순서대로 놓은 노트.")]
        [SerializeField] private Note[] notes = new Note[0];

        [Header("판정 (노트가 키에 닿는 순간과의 차이, 초)")]
        [SerializeField] private float perfect = 0.09f;
        [SerializeField] private float good = 0.17f;
        [Tooltip("이 안에만 누르면 스읍이고 아슬아슬하게 피한 것이다. 이만큼 지나도록 누르지 않으면 느림이고 맞는다.")]
        [SerializeField] private float close = 0.24f;
        [Tooltip("스읍보다 일찍, 이 안에서 누르면 빠름이고 맞는다. 노트가 이보다 멀 때 누른 것은 없던 것으로 친다.")]
        [SerializeField] private float tooEarly = 0.45f;
        [SerializeField] private Grade[] grades = new Grade[5];
        [Tooltip("이만큼 맞으면 진다. 하트의 수와 같다.")]
        [SerializeField] private int lives = 5;
        [Tooltip("이만큼 지면 다시 하기와 넘어가기를 고르게 한다.")]
        [SerializeField] private int losesToSkip = 2;

        [Header("발차기 동작")]
        [Tooltip("발차기 동작이 시작되고 발이 닿기까지(초). 동작 에셋의 길이와 같아야 한다. 앞 발과 가까우면 동작의 앞을 건너뛴다.")]
        [SerializeField] private float windup = 0.75f;
        [Tooltip("앞 발이 닿고 이만큼(초)은 다음 동작을 시작하지 않는다.")]
        [SerializeField] private float recover = 0.12f;

        [Header("화면")]
        [SerializeField] private GameObject root;
        [Tooltip("날아오는 노트의 본. 노트마다 하나씩 베껴 쓴다.")]
        [SerializeField] private Image noteTemplate;
        [Tooltip("노트가 나타나서 키에 닿기까지(초).")]
        [SerializeField] private float flySeconds = 1.5f;
        [SerializeField] private TMP_Text gradeText;
        [SerializeField] private float gradeSeconds = 0.45f;
        [SerializeField] private Image[] hearts = new Image[0];
        [SerializeField] private Image flash;
        [SerializeField] private Color flashColor = new Color(0.9f, 0.1f, 0.05f, 0.35f);
        [SerializeField] private Color restKey = new Color(1f, 1f, 1f, 0.8f);
        [SerializeField] private Color badKey = new Color(1f, 0.4f, 0.32f);
        [SerializeField] private Color lostHeart = new Color(0f, 0f, 0f, 0.45f);
        [Tooltip("키를 누른 순간의 크기와, 색과 크기가 돌아오는 빠르기(1/초).")]
        [SerializeField] private float pressedScale = 1.18f;
        [SerializeField] private float keySpeed = 9f;

        [Header("카메라")]
        [SerializeField] private float moveSpeed = 11f;
        [SerializeField] private float returnSpeed = 6f;
        [Tooltip("발이 닿고 이만큼(초) 지나면 제자리로 돌아온다.")]
        [SerializeField] private float holdSeconds = 0.12f;
        [Tooltip("맞았을 때 화면이 뒤로 밀리는 거리(m)와 기우는 각도, 잦아드는 시간(초).")]
        [SerializeField] private float hitPush = 0.14f;
        [SerializeField] private float hitTilt = 8f;
        [SerializeField] private float hitSeconds = 0.4f;

        [Header("소리")]
        [SerializeField] private AudioSource voice;
        [SerializeField] private AudioClip swing;
        [Range(0f, 1f)] [SerializeField] private float swingVolume = 0.5f;
        [SerializeField] private AudioClip hit;

        private InputActionMap map;
        private InputAction[] inputs;
        private Image[] flying;
        private Pose home;
        private Vector3 move;
        private Vector3 tilt;
        private Vector3 targetMove;
        private Vector3 targetTilt;
        private float hitLeft;
        private float hitSide;
        private float gradeLeft;
        private float volume;

        private void Awake()
        {
            map = actions.FindActionMap("Duel", true);
            inputs = Array.ConvertAll(lanes, l => map.FindAction(l.action, true));
            flying = Array.ConvertAll(notes, _ => Instantiate(noteTemplate, noteTemplate.transform.parent));
            noteTemplate.gameObject.SetActive(false);
            volume = song.volume;
            root.SetActive(false);
        }

        private void OnDisable() => map.Disable();

        // 이기거나 진 채로 넘어갈 때까지 되풀이한다. 게임이 멈춰 있으므로 모두 멈추지 않는 시간으로 잰다.
        public IEnumerator Play(StoryOrderData story, Animator host, Transform view, Func<IReadOnlyList<StoryLine>, CallScreen.Line[]> speak, Action stopCamera)
        {
            for (var i = 0; i < lanes.Length; i++) lanes[i].label.text = inputs[i].GetBindingDisplayString(0);
            // 판정 글자가 처음 뜨는 순간 글꼴에 새로 들어가면 다른 글자가 잠깐 빠지므로 미리 넣어 둔다.
            foreach (var grade in grades) gradeText.font.TryAddCharacters(Loc.Get(grade.textKey));
            song.clip.LoadAudioData();
            var shopPlaying = shopMusic.IsPlaying;
            if (shopPlaying) shopMusic.Toggle();
            yield return Rounds(story, host, view, speak, stopCamera);
            if (shopPlaying) shopMusic.Toggle();
        }

        private IEnumerator Rounds(StoryOrderData story, Animator host, Transform view, Func<IReadOnlyList<StoryLine>, CallScreen.Line[]> speak, Action stopCamera)
        {
            for (var loses = 0; ;)
            {
                yield return screen.HideBox();
                stopCamera();
                var won = false;
                yield return Round(host, view, result => won = result);
                yield return screen.ShowBox();
                if (won)
                {
                    yield return screen.Tell(speak(story.DuelWin));
                    yield break;
                }
                var taunt = story.DuelLose[loses % story.DuelLose.Count];
                yield return screen.Tell(speak(new[] { taunt }));
                loses++;
                if (loses < losesToSkip) continue;
                var picked = 0;
                yield return screen.Choose(new[] { Loc.Get("duel.retry"), Loc.Get("duel.giveUp") }, i => picked = i);
                if (picked == 0) continue;
                yield return screen.Tell(speak(story.DuelGiveUp));
                yield break;
            }
        }

        private float TimeOf(int note) => firstBeat + notes[note].beat * 60f / bpm;

        private IEnumerator Round(Animator host, Transform view, Action<bool> finished)
        {
            var left = lives;
            foreach (var heart in hearts) heart.color = Color.white;
            foreach (var image in flying) image.gameObject.SetActive(false);
            foreach (var lane in lanes)
            {
                lane.key.color = restKey;
                lane.slot.localScale = Vector3.one;
            }
            flash.color = Color.clear;
            gradeText.text = "";
            gradeLeft = 0f;
            move = tilt = targetMove = targetTilt = Vector3.zero;
            hitLeft = 0f;
            home = new Pose(view.position, view.rotation);
            host.speed = 1f;
            host.CrossFadeInFixedTime("Guard", 0.25f);
            root.SetActive(true);
            map.Enable();
            var from = new Pose(cam.transform.position, cam.transform.rotation);
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.7f)
            {
                var s = Mathf.SmoothStep(0f, 1f, t);
                cam.transform.SetPositionAndRotation(Vector3.Lerp(from.position, home.position, s), Quaternion.Slerp(from.rotation, home.rotation, s));
                yield return null;
            }

            song.volume = volume;
            song.time = 0f;
            song.Play();
            var clock = 0f;
            // 노트마다 이미 판정했는지. 발차기는 노트와 따로 차례대로 나간다.
            var judged = new bool[notes.Length];
            var first = 0;
            var kick = 0;
            var landed = 0;
            var release = 0f;
            while (left > 0 && (first < notes.Length || song.isPlaying))
            {
                clock = Follow(clock);
                if (kick < notes.Length)
                {
                    var at = TimeOf(kick);
                    var start = kick == 0 ? at - windup : Mathf.Max(at - windup, TimeOf(kick - 1) + recover);
                    if (clock >= start)
                    {
                        host.CrossFadeInFixedTime(lanes[notes[kick].lane].kick, 0.08f, 0, Mathf.Max(0f, windup - (at - clock)));
                        kick++;
                    }
                }
                if (landed < notes.Length && clock >= TimeOf(landed))
                {
                    landed++;
                    voice.pitch = UnityEngine.Random.Range(0.92f, 1.08f);
                    voice.PlayOneShot(swing, swingVolume);
                }

                for (var l = 0; l < lanes.Length; l++)
                {
                    if (!inputs[l].WasPressedThisFrame()) continue;
                    lanes[l].slot.localScale = Vector3.one * pressedScale;
                    var i = first;
                    while (i < notes.Length && (judged[i] || notes[i].lane != l)) i++;
                    if (left == 0 || i == notes.Length || TimeOf(i) - clock > tooEarly) continue;
                    judged[i] = true;
                    var off = clock - TimeOf(i);
                    if (off < -close)
                    {
                        hearts[--left].color = lostHeart;
                        Hit(l);
                        Show(3);
                        continue;
                    }
                    var grade = Mathf.Abs(off) <= perfect ? 0 : Mathf.Abs(off) <= good ? 1 : 2;
                    lanes[l].key.color = grades[grade].color;
                    Show(grade);
                    targetMove = lanes[l].move;
                    targetTilt = lanes[l].tilt;
                    release = Mathf.Max(clock, TimeOf(i)) + holdSeconds;
                }

                for (var i = first; i < notes.Length && TimeOf(i) - clock <= flySeconds; i++)
                {
                    if (left > 0 && !judged[i] && clock - TimeOf(i) > close)
                    {
                        judged[i] = true;
                        hearts[--left].color = lostHeart;
                        Hit(notes[i].lane);
                        Show(4);
                    }
                    Fly(i, judged[i], (TimeOf(i) - clock) / flySeconds);
                }
                while (first < notes.Length && judged[first]) first++;

                if (clock >= release) targetMove = targetTilt = Vector3.zero;
                Step();
                yield return null;
            }

            foreach (var image in flying) image.gameObject.SetActive(false);
            targetMove = targetTilt = Vector3.zero;
            for (var wait = 0.6f; wait > 0f; wait -= Time.unscaledDeltaTime)
            {
                song.volume = volume * wait / 0.6f;
                Step();
                yield return null;
            }
            song.Stop();
            song.volume = volume;
            voice.pitch = 1f;
            map.Disable();
            root.SetActive(false);
            cam.transform.SetPositionAndRotation(home.position, home.rotation);
            finished(left > 0);
        }

        // 노래의 자리를 부드럽게 따라간다. 재생 위치는 띄엄띄엄 바뀌므로 화면 시간으로 흐르게 하고 어긋난 만큼만 조금씩 고친다.
        private float Follow(float clock)
        {
            clock += Time.unscaledDeltaTime;
            if (!song.isPlaying) return clock;
            var heard = song.timeSamples / (float)song.clip.frequency - soundDelay;
            return Mathf.Abs(heard - clock) > 0.1f ? heard : Mathf.Lerp(clock, heard, 0.1f);
        }

        // 노트를 길 위의 자리(1 나타나는 곳, 0 키)에 놓는다. 지나치면 그대로 더 나아가며 흐려진다.
        private void Fly(int i, bool judged, float way)
        {
            var image = flying[i];
            image.gameObject.SetActive(!judged);
            if (judged) return;
            var lane = lanes[notes[i].lane];
            image.rectTransform.anchoredPosition = lane.slot.anchoredPosition + lane.from * way;
            image.color = new Color(1f, 1f, 1f, way > 0f ? Mathf.Clamp01((1f - way) * 5f) : Mathf.Clamp01(1f + way * flySeconds / close));
        }

        private void Show(int grade)
        {
            gradeText.text = Loc.Get(grades[grade].textKey);
            gradeText.color = grades[grade].color;
            gradeLeft = 1f;
        }

        private void Hit(int lane)
        {
            lanes[lane].key.color = badKey;
            hitLeft = 1f;
            hitSide = lane - 1f;
            voice.pitch = 1f;
            voice.PlayOneShot(hit);
        }

        // 카메라를 피하는 자리로 옮기고 맞은 흔들림을 더한다. 키와 판정 글도 제 모습으로 되돌린다.
        private void Step()
        {
            var dt = Time.unscaledDeltaTime;
            var k = 1f - Mathf.Exp(-(targetMove == Vector3.zero ? returnSpeed : moveSpeed) * dt);
            move = Vector3.Lerp(move, targetMove, k);
            tilt = Vector3.Lerp(tilt, targetTilt, k);
            hitLeft = Mathf.Max(0f, hitLeft - dt / hitSeconds);
            var shake = hitLeft * hitLeft;
            var bump = new Vector3(0f, 0f, -hitPush * shake);
            var roll = new Vector3(-3f * shake, 0f, hitSide * hitTilt * shake * Mathf.Cos((1f - hitLeft) * 14f));
            cam.transform.SetPositionAndRotation(home.position + home.rotation * (move + bump), home.rotation * Quaternion.Euler(tilt + roll));
            flash.color = new Color(flashColor.r, flashColor.g, flashColor.b, flashColor.a * shake);

            var back = 1f - Mathf.Exp(-keySpeed * dt);
            foreach (var lane in lanes)
            {
                lane.key.color = Color.Lerp(lane.key.color, restKey, back);
                lane.slot.localScale = Vector3.Lerp(lane.slot.localScale, Vector3.one, back);
            }
            gradeLeft = Mathf.Max(0f, gradeLeft - dt / gradeSeconds);
            gradeText.alpha = Mathf.Clamp01(gradeLeft * 2.5f);
            gradeText.rectTransform.localScale = Vector3.one * (1f + 0.25f * gradeLeft * gradeLeft);
        }
    }
}
