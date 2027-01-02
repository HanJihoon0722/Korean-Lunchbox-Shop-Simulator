// 폐주방의 으스스한 분위기. 형광등이 가끔 깜빡이고, 드문드문 등 뒤에서 그릇이 달그락거린다. 접시를 깨면 누가 쿵쾅거리며 와서 문을 두들긴다
using System.Collections;
using Dosirak.Data;
using Dosirak.Player;
using UnityEngine;

namespace Dosirak.Dishes
{
    public class KitchenMood : MonoBehaviour
    {
        [Header("형광등")]
        [SerializeField] private Light lamp;
        [SerializeField] private Renderer tube;
        [ColorUsage(false, true)] [SerializeField] private Color tubeColor = new Color(2.2f, 2.5f, 2.1f);
        [Tooltip("깜빡임과 깜빡임 사이(초, 최소와 최대)와 한 번에 깜빡이는 횟수.")]
        [SerializeField] private Vector2 flickerGap = new Vector2(4f, 12f);
        [SerializeField] private Vector2Int flickerTimes = new Vector2Int(2, 6);
        [SerializeField] private Vector2 flickerSeconds = new Vector2(0.03f, 0.14f);
        [SerializeField] private SoundData flickerSound;

        [Header("어두움")]
        [Tooltip("방 안의 환경광. 바깥이 낮이든 밤이든 똑같이 어둡게 한다.")]
        [SerializeField] private Color ambient = new Color(0.05f, 0.06f, 0.055f);

        [Header("드문 일")]
        [Tooltip("달그락 소리가 나는 간격(초, 최소와 최대).")]
        [SerializeField] private Vector2 eventSeconds = new Vector2(18f, 40f);
        [Tooltip("달그락 소리가 날 수 있는 자리들. 그때 플레이어의 등 뒤에 가장 가까운 것을 고른다.")]
        [SerializeField] private Transform[] rattleSpots;
        [SerializeField] private SoundData rattleSound;

        [Header("접시를 깼을 때")]
        [SerializeField] private PlayerController player;
        [Tooltip("문밖에서 두들기는 사람이 서는 자리. 오른쪽(x)이 걸어오고 돌아가는 쪽이다.")]
        [SerializeField] private Transform outside;
        [Tooltip("왼발과 오른발. 번갈아 낸다.")]
        [SerializeField] private SoundData[] stompSounds;
        [Tooltip("먼저 살짝 똑똑똑 하는 소리와, 이어서 쾅 하고 한 번 내리치는 소리.")]
        [SerializeField] private SoundData knockSound;
        [SerializeField] private SoundData poundSound;
        [Tooltip("다가올 때와 돌아갈 때의 걸음 수와, 다가올 때 한 걸음 거리(m). 돌아갈 때는 온 만큼을 나눠 걷는다.")]
        [SerializeField] private int stomps = 8;
        [SerializeField] private float stompStride = 1.36f;
        [Tooltip("걸음 사이(초). 처음부터 끝까지 똑같다.")]
        [SerializeField] private float stompSeconds = 0.45f;
        [Tooltip("문 앞에 멈춰 서서 똑똑똑 하기까지(초).")]
        [SerializeField] private float knockDelay = 1.3f;
        [Tooltip("내리치기 전에 쉬는 시간들(초). 개수가 내리치는 횟수이고, 첫 값은 똑똑똑이 시작된 때부터 잰다.")]
        [SerializeField] private float[] poundGaps = { 2.1f, 0.34f, 0.25f, 0.42f, 0.27f };
        [Tooltip("내리치는 간격이 그때그때 달라지는 정도(0.15면 위아래 15%).")]
        [SerializeField, Range(0f, 0.5f)] private float unevenness = 0.15f;
        [Tooltip("다 두들기고 말없이 서 있는 시간(초).")]
        [SerializeField] private float stareSeconds = 1.3f;
        [Tooltip("경첩을 축으로 흔들리는 문짝. 내리칠 때 벌어지는 각도(도), 떠는 빠르기, 잦아드는 빠르기.")]
        [SerializeField] private Transform door;
        [SerializeField] private float doorAngle = 3f;
        [SerializeField] private float doorShake = 62f;
        [SerializeField] private float doorDecay = 8f;
        [Tooltip("발소리에 맞춰 화면이 내려앉는 깊이(m)와 기우는 각도(도). 문 바로 앞에서 디딜 때의 값이고 멀수록 작다.")]
        [SerializeField] private float stepDip = 0.006f;
        [SerializeField] private float stepTilt = 0.12f;
        [SerializeField] private float stepDecay = 14f;

        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        private MaterialPropertyBlock block;
        private float brightness;
        private Coroutine events;
        private Transform eye;
        private Quaternion doorRest;
        // 남은 흔들림. 1에서 시작해 0으로 잦아든다.
        private float doorHit;
        private float stepHit;
        private float stepSide = 1f;
        private float nextStep;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            brightness = lamp.intensity;
            doorRest = door.localRotation;
            eye = Camera.main.transform;
        }

        private void OnEnable()
        {
            SetLamp(1f);
            doorHit = stepHit = 0f;
            door.localRotation = doorRest;
            StartCoroutine(Flicker());
            events = StartCoroutine(Events());
        }

        // DaylightCycle이 매 프레임 바깥의 환경광을 넣으므로 그 뒤에 덮어쓴다. 방을 나가면 다음 프레임에 저절로 돌아온다.
        private void LateUpdate()
        {
            RenderSettings.ambientSkyColor = RenderSettings.ambientEquatorColor = RenderSettings.ambientGroundColor = ambient;
            if (Time.deltaTime <= 0f) return;
            doorHit = Fade(doorHit, doorDecay);
            door.localRotation = doorRest * Quaternion.Euler(0f, doorAngle * doorHit * Mathf.Abs(Mathf.Cos(Time.time * doorShake)), 0f);
            // 카메라 자리는 PlayerController가 매 프레임 다시 잡으므로, 그 위에 이번 프레임의 흔들림만 얹는다.
            stepHit = Fade(stepHit, stepDecay);
            if (stepHit <= 0f || !player.IsActive) return;
            eye.position += Vector3.down * (stepDip * stepHit);
            eye.Rotate(0f, 0f, stepTilt * stepHit * stepSide, Space.Self);
        }

        private static float Fade(float hit, float decay) => hit < 0.01f ? 0f : hit * Mathf.Exp(-decay * Time.deltaTime);

        // 쿵쾅거리며 다가와 문 앞에 멈추고, 살짝 두드린 뒤 세게 내리치고, 잠깐 서 있다가 돌아간다. 사람 모습은 보이지 않는다.
        // speak를 주면 돌아가기 전에 문밖에서 하는 말이다.
        public IEnumerator Scold(IEnumerator speak)
        {
            StopCoroutine(events);
            nextStep = Time.time;
            for (var i = stomps - 1; i >= 0; i--) yield return Stomp(i);
            yield return new WaitForSeconds(knockDelay);
            knockSound.Play(outside.position);
            foreach (var gap in poundGaps)
            {
                yield return new WaitForSeconds(Uneven(gap));
                poundSound.Play(outside.position);
                doorHit = 1f;
            }
            yield return new WaitForSeconds(stareSeconds);
            if (speak != null) yield return speak;
            nextStep = Time.time;
            for (var i = 1; i <= stomps; i++) yield return Stomp((stomps - 1f) * i / stomps);
            events = StartCoroutine(Events());
        }

        // 발소리는 한 걸음마다 그 사람이 있는 복도 자리에서 난다. 프레임마다 조금씩 늦는 것이 쌓이지 않게 다음 걸음의 시각을 정해 두고 기다린다.
        private IEnumerator Stomp(float steps)
        {
            stepSide = -stepSide;
            stompSounds[stepSide > 0f ? 0 : 1].Play(outside.position + outside.right * (steps * stompStride));
            stepHit = 1f - steps / stomps;
            nextStep += stompSeconds;
            while (Time.time < nextStep) yield return null;
        }

        private float Uneven(float seconds) => seconds * Random.Range(1f - unevenness, 1f + unevenness);

        private IEnumerator Flicker()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(flickerGap.x, flickerGap.y));
                flickerSound.Play(lamp.transform.position);
                for (var i = Random.Range(flickerTimes.x, flickerTimes.y + 1); i > 0; i--)
                {
                    SetLamp(Random.Range(0.12f, 0.5f));
                    yield return new WaitForSeconds(Random.Range(flickerSeconds.x, flickerSeconds.y));
                    SetLamp(1f);
                    yield return new WaitForSeconds(Random.Range(flickerSeconds.x, flickerSeconds.y));
                }
            }
        }

        private IEnumerator Events()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(eventSeconds.x, eventSeconds.y));
                rattleSound.Play(Behind());
            }
        }

        private Vector3 Behind()
        {
            var best = rattleSpots[0].position;
            var least = float.MaxValue;
            foreach (var spot in rattleSpots)
            {
                var facing = Vector3.Dot((spot.position - eye.position).normalized, eye.forward);
                if (facing >= least) continue;
                least = facing;
                best = spot.position;
            }
            return best;
        }

        private void SetLamp(float amount)
        {
            lamp.intensity = brightness * amount;
            block.Clear();
            block.SetColor(EmissionId, tubeColor * amount);
            tube.SetPropertyBlock(block);
        }
    }
}
