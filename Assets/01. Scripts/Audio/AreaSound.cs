// 듣는 사람이 정해 둔 구역(가게 안 등)에서 얼마나 떨어졌는지에 따라 소리 크기와 먹먹함을 바꾸는 컴포넌트. 음악과 야외 소리, 화투방 음악이 쓴다
using UnityEngine;

namespace Dosirak.Audio
{
    [RequireComponent(typeof(AudioSource), typeof(AudioLowPassFilter))]
    public class AreaSound : MonoBehaviour
    {
        [Tooltip("소리를 듣는 자리. AudioListener가 붙은 카메라다.")]
        [SerializeField] private Transform listener;
        [Tooltip("월드 좌표 구역. 가장 가까운 구역까지의 거리로 크기를 정한다. 구역 안은 거리 0이다.")]
        [SerializeField] private Bounds[] areas;
        [Tooltip("돌아앉은 방의 상자. 넣으면 areas 대신 이 상자까지의 거리를 쓰고, 들리기 시작할 때 처음부터 튼다.")]
        [SerializeField] private BoxCollider room;
        [Tooltip("이 소리가 들리는 만큼 제 소리를 줄인다. 전용 음악이 있는 방에 들어가면 바깥 소리가 사라지게 한다.")]
        [SerializeField] private AreaSound[] duckedBy;
        [Tooltip("구역까지의 거리(m)에 따른 소리 크기(0~1).")]
        [SerializeField] private AnimationCurve volume = AnimationCurve.Constant(0f, 1f, 1f);
        [Tooltip("구역까지의 거리(m)에 따라 남기는 높은 소리(Hz). 낮을수록 벽 너머처럼 먹먹하다.")]
        [SerializeField] private AnimationCurve cutoff = AnimationCurve.Constant(0f, 1f, 22000f);
        [Tooltip("구역까지의 거리(m)에 따라 소리가 나는 쪽을 느끼는 정도. 0이면 양쪽 귀에 똑같이, 1이면 이 물체 쪽에서 들린다.")]
        [SerializeField] private AnimationCurve direction = AnimationCurve.Constant(0f, 1f, 0f);
        [Tooltip("문을 드나들거나 순간 이동했을 때 소리가 바뀌는 데 걸리는 시간(초).")]
        [SerializeField] private float smoothSeconds = 0.3f;
        [Header("Esc로 게임을 멈춘 동안")]
        [Tooltip("원래 크기에 곱하는 값.")]
        [SerializeField, Range(0f, 1f)] private float pausedVolume = 0.65f;
        [Tooltip("이보다 높은 소리(Hz)를 깎아 살짝 흐릿하게 한다. 낮을수록 흐릿하다.")]
        [SerializeField] private float pausedCutoff = 5000f;

        private AudioSource source;
        private AudioLowPassFilter filter;
        private float distance;
        private float speed;
        // 멈춤을 빼고 본 크기.
        private float level;

        // 가장 크게 들릴 때를 1로 본 지금 크기.
        private float Share => source != null && source.isPlaying ? level / volume.Evaluate(0f) : 0f;

        // 화면이 검은 동안 먼 방으로 옮겼을 때 부른다. 소리가 천천히 바뀌며 옮겨 간 곳에서 바깥 소리가 잠깐 들리는 것을 막는다.
        // 서로 줄이는 사이라 모두 거리를 맞춘 뒤 두 번 적용한다.
        public static void Snap()
        {
            var sounds = FindObjectsByType<AreaSound>(FindObjectsSortMode.None);
            foreach (var sound in sounds)
            {
                sound.distance = sound.Distance();
                sound.speed = 0f;
            }
            for (var i = 0; i < 2; i++)
                foreach (var sound in sounds) sound.Apply();
        }

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            filter = GetComponent<AudioLowPassFilter>();
            // 음악과 환경음은 Esc로 게임을 멈춘 동안에도 이어진다.
            source.ignoreListenerPause = true;
            distance = Distance();
            Apply();
        }

        private void Update()
        {
            distance = Mathf.SmoothDamp(distance, Distance(), ref speed, smoothSeconds, Mathf.Infinity, Time.unscaledDeltaTime);
            Apply();
        }

        private float Distance()
        {
            if (room != null)
            {
                var local = room.transform.InverseTransformPoint(listener.position);
                return Mathf.Sqrt(new Bounds(room.center, room.size).SqrDistance(local));
            }
            var nearest = float.MaxValue;
            foreach (var area in areas) nearest = Mathf.Min(nearest, area.SqrDistance(listener.position));
            return Mathf.Sqrt(nearest);
        }

        private void Apply()
        {
            level = volume.Evaluate(distance);
            foreach (var other in duckedBy) level *= 1f - other.Share;
            source.volume = level * (AudioListener.pause ? pausedVolume : 1f);
            if (room != null && source.clip != null && source.isPlaying != source.volume > 0f)
            {
                if (source.isPlaying) source.Stop();
                else source.Play();
            }
            source.spatialBlend = direction.Evaluate(distance);
            filter.cutoffFrequency = Mathf.Min(cutoff.Evaluate(distance), AudioListener.pause ? pausedCutoff : 22000f);
        }
    }
}
