// 튀김기에 난 불. 소화기로 뿌리는 동안 약해져 꺼지고, 덜 끈 채 멈추면 다시 커진다
using System.Collections.Generic;
using Dosirak.Audio;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class FryerFire : MonoBehaviour
    {
        [Tooltip("불이 약해질수록 적게 나오는 파티클(불꽃, 연기).")]
        [SerializeField] private ParticleSystem[] flames;
        [Tooltip("불빛. 불의 세기에 맞춰 어두워지고 조금씩 흔들린다.")]
        [SerializeField] private Light glow;
        [SerializeField, Range(0f, 1f)] private float flicker = 0.25f;
        [Tooltip("소화기를 이만큼(초) 뿌리면 꺼진다.")]
        [SerializeField] private float douseSeconds = 3f;
        [Tooltip("뿌리다 멈추면 이만큼(초) 걸려 다시 다 커진다.")]
        [SerializeField] private float regrowSeconds = 8f;
        [Tooltip("소화기로 겨눌 불의 가운데 높이(m)와, 시선이 그 점에서 벗어나도 되는 거리(m).")]
        [SerializeField] private float aimHeight = 0.25f;
        [SerializeField] private float aimRadius = 0.6f;
        [Tooltip("꺼진 뒤 남은 연기가 사라질 때까지 두는 시간(초).")]
        [SerializeField] private float fadeSeconds = 3f;
        [Tooltip("타오르는 소리. 불이 약해지면 함께 작아진다.")]
        [SerializeField] private SoundLoop burnLoop;

        private static readonly List<FryerFire> All = new List<FryerFire>();
        private float[] rates;
        private float glowIntensity;
        // 1이면 다 타오르고 0이면 꺼진다.
        private float strength = 1f;
        private bool sprayed;

        public bool Burning => strength > 0f;

        // 지금 타고 있는 불 하나. 없으면 null이다.
        public static FryerFire Active => All.Find(f => f.Burning);

        private void Awake()
        {
            rates = System.Array.ConvertAll(flames, p => p.emission.rateOverTimeMultiplier);
            glowIntensity = glow.intensity;
        }

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        // 시선(ray)이 range 안에서 겨눈 불을 이번 프레임에 끄고 있는 것으로 친다.
        public static void Spray(Ray ray, float range)
        {
            foreach (var fire in All)
            {
                var toFire = fire.transform.position + Vector3.up * fire.aimHeight - ray.origin;
                var along = Vector3.Dot(toFire, ray.direction);
                if (along <= 0f || along > range) continue;
                if ((toFire - ray.direction * along).sqrMagnitude <= fire.aimRadius * fire.aimRadius) fire.sprayed = true;
            }
        }

        private void LateUpdate()
        {
            if (!Burning) return;
            var step = sprayed ? -1f / douseSeconds : 1f / regrowSeconds;
            sprayed = false;
            strength = Mathf.Clamp01(strength + step * Time.deltaTime);
            if (burnLoop != null) burnLoop.Amount = strength;
            for (var i = 0; i < flames.Length; i++)
            {
                var emission = flames[i].emission;
                emission.rateOverTimeMultiplier = rates[i] * strength;
            }
            glow.intensity = glowIntensity * strength * (1f - flicker * Mathf.PerlinNoise(Time.time * 7f, 0f));
            if (!Burning) Destroy(gameObject, fadeSeconds);
        }
    }
}
