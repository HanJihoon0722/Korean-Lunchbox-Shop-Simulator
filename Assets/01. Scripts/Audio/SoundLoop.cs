// 튀김, 슬라이서, 불처럼 이어지는 소리를 되풀이해 재생하고, 세기(Amount)에 맞춰 부드럽게 커지고 작아지게 하는 컴포넌트
using Dosirak.Data;
using UnityEngine;

namespace Dosirak.Audio
{
    public class SoundLoop : MonoBehaviour
    {
        [SerializeField] private SoundData sound;
        [Tooltip("0에서 끝까지 커지거나 작아지는 데 걸리는 시간(초).")]
        [SerializeField] private float fadeSeconds = 0.25f;
        [Tooltip("시작할 때의 세기. 냉장고 소음처럼 아무도 조절하지 않고 늘 나는 소리는 1로 둔다.")]
        [SerializeField, Range(0f, 1f)] private float startAmount;

        private AudioSource source;
        private float level;

        // 0이면 멈추고 1이면 SoundData의 크기로 들린다.
        public float Amount { get; set; }

        private void Awake()
        {
            if (sound.IsEmpty)
            {
                enabled = false;
                return;
            }
            source = gameObject.AddComponent<AudioSource>();
            sound.Setup(source);
            source.loop = true;
            if (startAmount > 0f) Amount = startAmount;
        }

        private void Update()
        {
            level = Mathf.MoveTowards(level, Amount, fadeSeconds > 0f ? Time.deltaTime / fadeSeconds : 1f);
            source.volume = sound.Volume * level;
            if (level > 0f == source.isPlaying) return;
            if (level <= 0f)
            {
                source.Stop();
                return;
            }
            // 두 칸이 함께 튀겨도 같은 소리가 겹쳐 울리지 않게 아무 데서나 시작한다.
            source.time = Random.Range(0f, source.clip.length * 0.9f);
            source.Play();
        }
    }
}
