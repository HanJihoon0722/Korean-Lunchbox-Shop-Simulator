// 폐주방의 으스스한 분위기. 형광등이 가끔 깜빡이고, 드문드문 등 뒤에서 그릇이 달그락거리거나 문 유리 너머로 그림자가 지나간다
using System.Collections;
using Dosirak.Data;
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
        [Tooltip("달그락 소리나 그림자가 나오는 간격(초, 최소와 최대).")]
        [SerializeField] private Vector2 eventSeconds = new Vector2(18f, 40f);
        [Tooltip("달그락 소리가 날 수 있는 자리들. 그때 플레이어의 등 뒤에 가장 가까운 것을 고른다.")]
        [SerializeField] private Transform[] rattleSpots;
        [SerializeField] private SoundData rattleSound;
        [SerializeField] private SoundData stepSound;
        [Tooltip("문 유리 위의 그림자. 그림을 옆으로 밀어 지나가게 한다.")]
        [SerializeField] private Renderer shadow;
        [SerializeField] private float shadowSeconds = 3.2f;
        [Tooltip("발소리가 나기 시작하고 그림자가 보이기까지(초). 발소리가 가장 가까울 때 그림자가 유리 가운데를 지난다.")]
        [SerializeField] private float stepLead = 1.6f;

        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        private static readonly int MapId = Shader.PropertyToID("_BaseMap_ST");
        private MaterialPropertyBlock block;
        private float brightness;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            brightness = lamp.intensity;
        }

        private void OnEnable()
        {
            SetLamp(1f);
            shadow.enabled = false;
            StartCoroutine(Flicker());
            StartCoroutine(Events());
        }

        // DaylightCycle이 매 프레임 바깥의 환경광을 넣으므로 그 뒤에 덮어쓴다. 방을 나가면 다음 프레임에 저절로 돌아온다.
        private void LateUpdate() => RenderSettings.ambientSkyColor = RenderSettings.ambientEquatorColor = RenderSettings.ambientGroundColor = ambient;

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
            var shade = false;
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(eventSeconds.x, eventSeconds.y));
                if (shade) yield return PassBy();
                else rattleSound.Play(Behind());
                shade = !shade;
            }
        }

        private Vector3 Behind()
        {
            var eye = Camera.main.transform;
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

        // 그림의 가장자리는 비어 있어, 유리 밖으로 밀면 보이지 않는다.
        private IEnumerator PassBy()
        {
            stepSound.Play(shadow.transform.position);
            yield return new WaitForSeconds(stepLead);
            shadow.enabled = true;
            var way = Random.value < 0.5f ? 1f : -1f;
            for (var t = 0f; t < 1f; t += Time.deltaTime / shadowSeconds)
            {
                block.SetVector(MapId, new Vector4(1f, 1f, Mathf.Lerp(-1f, 1f, t) * way, 0.02f * Mathf.Abs(Mathf.Sin(t * 14f))));
                shadow.SetPropertyBlock(block);
                yield return null;
            }
            shadow.enabled = false;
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
