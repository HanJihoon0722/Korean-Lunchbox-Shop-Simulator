// 효과음 하나의 클립 목록, 크기, 높낮이, 들리는 거리를 담는 SO. 재생할 때마다 클립과 높낮이를 조금씩 바꾼다
using UnityEngine;
using UnityEngine.Audio;

namespace Dosirak.Data
{
    [CreateAssetMenu(menuName = "Dosirak/Sound")]
    public class SoundData : ScriptableObject
    {
        [Tooltip("재생할 때마다 이 가운데 하나를 무작위로 고른다.")]
        [SerializeField] private AudioClip[] clips;
        [SerializeField, Range(0f, 1f)] private float volume = 0.6f;
        [Tooltip("재생할 때마다 이 범위에서 높낮이를 고른다. 같은 소리가 기계처럼 되풀이되지 않게 한다.")]
        [SerializeField] private Vector2 pitch = new Vector2(0.95f, 1.05f);
        [Tooltip("한 번 나는 소리를 이만큼(초) 늦게 튼다. 움직임이 끝나는 때에 맞출 때 쓴다.")]
        [SerializeField] private float delay;
        [Tooltip("음량 슬라이더가 조절하는 믹서 그룹.")]
        [SerializeField] private AudioMixerGroup group;
        [Tooltip("이 거리(m)까지는 제 크기로 들리고, 먼 쪽 거리에서 들리지 않게 된다.")]
        [SerializeField] private Vector2 distance = new Vector2(1.5f, 14f);

        public float Volume => volume;
        // 클립을 아직 넣지 않은 소리는 아무 소리도 내지 않는다.
        public bool IsEmpty => clips.Length == 0;

        // position에서 한 번 재생하고 끝나면 사라지는 재생기를 만든다.
        public void Play(Vector3 position)
        {
            if (IsEmpty) return;
            var go = new GameObject(name);
            go.transform.position = position;
            var source = go.AddComponent<AudioSource>();
            Setup(source);
            source.volume = volume;
            source.PlayDelayed(delay);
            Destroy(go, delay + source.clip.length / source.pitch + 0.1f);
        }

        // 클립과 높낮이를 골라 재생기에 넣는다. 크기는 부르는 쪽이 정한다.
        public void Setup(AudioSource source)
        {
            source.playOnAwake = false;
            source.clip = clips[Random.Range(0, clips.Length)];
            source.pitch = Random.Range(pitch.x, pitch.y);
            source.outputAudioMixerGroup = group;
            source.spatialBlend = 1f;
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = distance.x;
            source.maxDistance = distance.y;
        }
    }
}
