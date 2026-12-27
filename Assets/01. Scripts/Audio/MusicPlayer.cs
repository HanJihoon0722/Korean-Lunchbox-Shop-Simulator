// 가게 배경음악 재생기. 곡 칸을 차례로 틀고, 곡이 끝나면 다음 곡으로 넘어간다. 빈 칸은 건너뛴다
using System;
using UnityEngine;

namespace Dosirak.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlayer : MonoBehaviour
    {
        [Serializable]
        public class Track
        {
            [Tooltip("UI 문자열 표의 곡 이름 키.")]
            public string titleKey;
            [Tooltip("UI 문자열 표의 곡 느낌 키.")]
            public string moodKey;
            [Tooltip("비우면 빈 칸이다.")]
            public AudioClip clip;
        }

        [Tooltip("워터멜론 앱에 보이는 순서대로의 곡 칸.")]
        [SerializeField] private Track[] tracks;
        [Tooltip("곡이 끝나고 다음 곡을 틀기까지의 쉬는 시간(초).")]
        [SerializeField] private float gap = 0.8f;

        private AudioSource source;
        private float silence;

        public Track[] Tracks => tracks;
        // 지금 고른 곡 칸. 아직 고르지 않았으면 -1이다.
        public int Current { get; private set; } = -1;
        public bool IsPlaying { get; private set; }
        // 지금 곡에서 흐른 시간(초).
        public float Elapsed => source.time;

        private void Awake() => source = GetComponent<AudioSource>();

        private void Update()
        {
            // 틀어 둔 곡이 스스로 조용해지면 끝난 것이다. 재생 위치는 건너뛴 자리로 돌아가기도 해서 보지 않는다.
            if (!IsPlaying || AudioListener.pause || source.isPlaying) silence = 0f;
            else silence += Time.unscaledDeltaTime;
            if (silence >= gap) Step(1);
        }

        public void Select(int index)
        {
            if (tracks[index].clip == null) return;
            Current = index;
            source.clip = tracks[index].clip;
            source.time = 0f;
            source.Play();
            silence = 0f;
            IsPlaying = true;
        }

        // 지금 곡의 seconds초로 옮긴다. 멈춰 두었으면 멈춘 채로 자리만 옮긴다.
        public void Seek(float seconds)
        {
            if (Current < 0) return;
            // 끝에 딱 맞추면 오디오가 자리를 받지 않는다.
            source.time = Mathf.Clamp(seconds, 0f, source.clip.length - 0.1f);
            silence = 0f;
            if (IsPlaying && !source.isPlaying) source.Play();
        }

        // 저장한 곡을 처음부터 다시 튼다. 멈춰 두었으면 고르기만 한다. 없어진 곡이면 고르지 않은 채로 둔다.
        public void Restore(string titleKey, bool playing)
        {
            var index = Array.FindIndex(tracks, t => t.titleKey == titleKey && t.clip != null);
            if (index < 0) return;
            Select(index);
            if (!playing) Toggle();
        }

        // 재생과 멈춤을 바꾼다. 아직 고른 곡이 없으면 첫 곡을 튼다.
        public void Toggle()
        {
            if (Current < 0)
            {
                Step(1);
                return;
            }
            IsPlaying = !IsPlaying;
            if (IsPlaying) source.Play();
            else source.Pause();
        }

        // 앞이나 뒤의 곡으로 넘긴다. 끝에서는 반대쪽 끝으로 돈다.
        public void Step(int direction)
        {
            var next = Current < 0 && direction < 0 ? 0 : Current;
            do next = (next + direction + tracks.Length) % tracks.Length;
            while (tracks[next].clip == null);
            Select(next);
        }
    }
}
