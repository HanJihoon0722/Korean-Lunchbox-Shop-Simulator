// 게임 시각에 맞춰 해를 움직이고 해 색, 주변광, 하늘 밝기, 반사 세기를 바꿔 낮, 노을, 밤을 만드는 조명 관리자
using UnityEngine;

namespace Dosirak.Orders
{
    public class DaylightCycle : MonoBehaviour
    {
        [SerializeField] private BusinessDay day;
        [Tooltip("움직일 해(방향 조명).")]
        [SerializeField] private Light sun;

        [Header("해 위치 (가로는 시각, 시)")]
        [Tooltip("시각마다 해 높이(도). 0 아래면 진 것이다.")]
        [SerializeField] private AnimationCurve elevation = new AnimationCurve(
            new Keyframe(9f, 35f), new Keyframe(12.5f, 60f), new Keyframe(16f, 38f), new Keyframe(18f, 14f),
            new Keyframe(19.5f, 3f), new Keyframe(20.5f, -6f), new Keyframe(21f, -12f));
        [Tooltip("시각마다 해 방위(도, y축). 동쪽에서 서쪽으로 돈다.")]
        [SerializeField] private AnimationCurve azimuth = new AnimationCurve(new Keyframe(9f, 110f), new Keyframe(21f, 230f));

        [Header("해 빛")]
        [Tooltip("시각마다 해 세기.")]
        [SerializeField] private AnimationCurve sunIntensity = new AnimationCurve(
            new Keyframe(9f, 1.0f), new Keyframe(12.5f, 1.15f), new Keyframe(16f, 1.0f), new Keyframe(18f, 0.75f),
            new Keyframe(19.5f, 0.4f), new Keyframe(20.2f, 0.05f), new Keyframe(20.5f, 0f));
        [Tooltip("해 색. 왼쪽 끝이 gradientFromHour, 오른쪽 끝이 gradientToHour다.")]
        [SerializeField] private Gradient sunColor = Make(
            (9f, new Color(1f, 0.96f, 0.9f)), (16.5f, new Color(1f, 0.95f, 0.88f)), (18f, new Color(1f, 0.7f, 0.45f)),
            (19f, new Color(1f, 0.5f, 0.3f)), (20f, new Color(0.85f, 0.35f, 0.3f)));

        [Header("달빛")]
        [Tooltip("시각마다 달빛 세기. 해 세기가 0인 동안 해 조명을 달 자리로 옮겨 비춘다. 0이면 달이 없다.")]
        [SerializeField] private AnimationCurve moonIntensity = new AnimationCurve(new Keyframe(9f, 0f));
        [SerializeField] private Color moonColor = new Color(0.62f, 0.74f, 1f);
        [Tooltip("달 높이(x)와 방위(y), 도.")]
        [SerializeField] private Vector2 moonAngles = new Vector2(50f, 20f);

        [Header("주변광과 하늘")]
        [SerializeField] private Gradient ambientSky = Make(
            (9f, new Color(0.52f, 0.52f, 0.52f)), (17f, new Color(0.5f, 0.48f, 0.46f)), (18.5f, new Color(0.46f, 0.34f, 0.3f)),
            (19.5f, new Color(0.26f, 0.18f, 0.2f)), (20.3f, new Color(0.05f, 0.05f, 0.08f)));
        [SerializeField] private Gradient ambientEquator = Make(
            (9f, new Color(0.47f, 0.45f, 0.42f)), (17f, new Color(0.47f, 0.43f, 0.39f)), (18.5f, new Color(0.5f, 0.33f, 0.24f)),
            (19.5f, new Color(0.3f, 0.17f, 0.14f)), (20.3f, new Color(0.05f, 0.045f, 0.06f)));
        [SerializeField] private Gradient ambientGround = Make(
            (9f, new Color(0.4f, 0.37f, 0.33f)), (17f, new Color(0.38f, 0.34f, 0.3f)), (18.5f, new Color(0.34f, 0.25f, 0.2f)),
            (19.5f, new Color(0.18f, 0.12f, 0.1f)), (20.3f, new Color(0.04f, 0.035f, 0.04f)));
        [Tooltip("머리 위 하늘 색.")]
        [SerializeField] private Gradient skyTop = Make(
            (9f, new Color(0.256f, 0.328f, 0.45f)), (17f, new Color(0.256f, 0.328f, 0.45f)), (18f, new Color(0.27f, 0.32f, 0.47f)),
            (18.8f, new Color(0.24f, 0.27f, 0.42f)), (19.5f, new Color(0.14f, 0.16f, 0.29f)), (20f, new Color(0.08f, 0.1f, 0.19f)),
            (20.5f, new Color(0.07f, 0.09f, 0.17f)));
        [Tooltip("머리 위와 지평선 사이 하늘 색.")]
        [SerializeField] private Gradient skyMid = Make(
            (9f, new Color(0.44f, 0.557f, 0.71f)), (17f, new Color(0.44f, 0.557f, 0.71f)), (18f, new Color(0.58f, 0.55f, 0.62f)),
            (18.8f, new Color(0.6f, 0.45f, 0.52f)), (19.5f, new Color(0.38f, 0.28f, 0.38f)), (20f, new Color(0.17f, 0.16f, 0.27f)),
            (20.5f, new Color(0.12f, 0.15f, 0.25f)));
        [Tooltip("지평선 하늘 색.")]
        [SerializeField] private Gradient skyHorizon = Make(
            (9f, new Color(0.81f, 0.91f, 0.945f)), (17f, new Color(0.81f, 0.91f, 0.945f)), (18f, new Color(0.95f, 0.77f, 0.6f)),
            (18.8f, new Color(0.98f, 0.62f, 0.38f)), (19.5f, new Color(0.8f, 0.4f, 0.28f)), (20f, new Color(0.36f, 0.23f, 0.28f)),
            (20.5f, new Color(0.18f, 0.22f, 0.33f)));
        [Tooltip("해나 달 둘레로 번지는 빛 색.")]
        [SerializeField] private Gradient skyGlow = Make(
            (9f, new Color(0.25f, 0.29f, 0.35f)), (17f, new Color(0.3f, 0.3f, 0.32f)), (18f, new Color(0.7f, 0.45f, 0.28f)),
            (18.8f, new Color(0.85f, 0.42f, 0.2f)), (19.5f, new Color(0.65f, 0.25f, 0.13f)), (20f, new Color(0.15f, 0.08f, 0.08f)),
            (20.5f, new Color(0.08f, 0.1f, 0.15f)));
        [Tooltip("하늘에 뜬 해의 밝기.")]
        [SerializeField] private float sunDisk = 8f;
        [Tooltip("하늘에 뜬 달의 밝기.")]
        [SerializeField] private float moonDisk = 1.6f;
        [Tooltip("하늘이 비치는 반사 세기. 밤에 스텐이 하늘빛을 비추지 않게 줄인다.")]
        [SerializeField] private AnimationCurve reflection = new AnimationCurve(
            new Keyframe(9f, 1f), new Keyframe(18f, 0.9f), new Keyframe(20.3f, 0.35f));

        [Header("가로등")]
        [Tooltip("밤에 켜지는 가로등 조명들. 비워 두면 아무것도 하지 않는다.")]
        [SerializeField] private Light[] streetLamps = new Light[0];
        [Tooltip("시각마다 가로등 세기. 0이면 끈다.")]
        [SerializeField] private AnimationCurve lampIntensity = new AnimationCurve(
            new Keyframe(18.5f, 0f), new Keyframe(19.5f, 130f));

        [Header("색 그라디언트 범위")]
        [Tooltip("그라디언트 왼쪽 끝 시각(시).")]
        [SerializeField] private float gradientFromHour = 9f;
        [Tooltip("그라디언트 오른쪽 끝 시각(시).")]
        [SerializeField] private float gradientToHour = 21f;

        [Tooltip("가장 가까운 가로등 하나만 그림자(차, 사람)를 만든다. 가까운지 재는 기준은 이 카메라다. 비우면 그림자가 없다.")]
        [SerializeField] private Transform lampEye;

        private Material sky;

        private void Awake()
        {
            // 에셋을 직접 바꾸면 플레이를 끝내도 남으므로 복사본을 쓴다.
            if (RenderSettings.skybox != null)
            {
                sky = new Material(RenderSettings.skybox);
                RenderSettings.skybox = sky;
            }
        }

        private void OnDestroy()
        {
            if (sky != null) Destroy(sky);
        }

        private void Update() => Apply(day.Minutes / 60f);

        private void Apply(float hour)
        {
            var t = Mathf.InverseLerp(gradientFromHour, gradientToHour, hour);
            // 주광은 하나만 그림자를 만들 수 있어, 해가 진 뒤에는 같은 조명을 달로 쓴다.
            var sunlight = sunIntensity.Evaluate(hour);
            var moonlight = sunlight > 0f ? 0f : moonIntensity.Evaluate(hour);
            var moon = moonlight > 0f;
            if (sun != null)
            {
                sun.transform.rotation = moon
                    ? Quaternion.Euler(moonAngles.x, moonAngles.y, 0f)
                    : Quaternion.Euler(elevation.Evaluate(hour), azimuth.Evaluate(hour), 0f);
                // 해가 져도 끄지 않고 세기만 0으로 둔다. 주광이 꺼지면 투명한 재질이 하늘색으로 깨져 보인다.
                sun.intensity = Mathf.Max(0f, moon ? moonlight : sunlight);
                sun.color = moon ? moonColor : sunColor.Evaluate(t);
            }
            var lamp = lampIntensity.Evaluate(hour);
            var nearest = lamp > 0f ? NearestLamp() : null;
            foreach (var light in streetLamps)
            {
                light.enabled = lamp > 0f;
                light.intensity = lamp;
                light.shadows = light == nearest ? LightShadows.Soft : LightShadows.None;
            }
            RenderSettings.ambientSkyColor = ambientSky.Evaluate(t);
            RenderSettings.ambientEquatorColor = ambientEquator.Evaluate(t);
            RenderSettings.ambientGroundColor = ambientGround.Evaluate(t);
            RenderSettings.reflectionIntensity = Mathf.Clamp01(reflection.Evaluate(hour));
            if (sky != null)
            {
                sky.SetColor("_TopColor", skyTop.Evaluate(t));
                sky.SetColor("_MidColor", skyMid.Evaluate(t));
                sky.SetColor("_HorizonColor", skyHorizon.Evaluate(t));
                sky.SetColor("_GlowColor", skyGlow.Evaluate(t));
                if (sun != null)
                {
                    sky.SetVector("_DiskDirection", -sun.transform.forward);
                    sky.SetColor("_DiskColor", sun.color * (moon ? moonDisk : sunDisk * sun.intensity));
                }
            }
        }

        private Light NearestLamp()
        {
            if (lampEye == null) return null;
            Light nearest = null;
            var best = float.MaxValue;
            foreach (var light in streetLamps)
            {
                var distance = (light.transform.position - lampEye.position).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                nearest = light;
            }
            return nearest;
        }

        // (시각, 색) 키로 그라디언트를 만든다. 시각은 9시에서 21시 사이를 0에서 1로 바꿔 넣는다.
        private static Gradient Make(params (float hour, Color color)[] keys)
        {
            var colors = new GradientColorKey[keys.Length];
            for (var i = 0; i < keys.Length; i++)
                colors[i] = new GradientColorKey(keys[i].color, Mathf.InverseLerp(9f, 21f, keys[i].hour));
            var gradient = new Gradient();
            gradient.SetKeys(colors, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return gradient;
        }
    }
}
