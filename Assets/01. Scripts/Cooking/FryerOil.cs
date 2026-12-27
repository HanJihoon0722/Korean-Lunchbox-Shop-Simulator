// 튀김기 기름통의 기름 양과 더러움과 전원. 식용유 통을 부어 채우고, 튀긴 만큼 더러워지며, 아래 칸에 빈 통이 있을 때 배유 밸브를 열어 뺀다. 전원이 켜져 있어야 튀긴다
using Dosirak.Audio;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine.Localization;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class FryerOil : MonoBehaviour, IInfoSource, IInteractable
    {
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.fryer");
        [Header("부품")]
        [Tooltip("기름 덩어리. 원점이 기름통 바닥이고 y 배율 1이 가득 찬 높이다.")]
        [SerializeField] private Transform oil;
        [SerializeField] private Renderer oilRenderer;
        [Tooltip("부을 때 식용유 통이 떠서 기우는 자리. 통 바닥 가운데가 이 점에 온다.")]
        [SerializeField] private Transform pourPoint;
        [Tooltip("배유 밸브 손잡이. 원점이 회전축이다.")]
        [SerializeField] private Transform valve;
        [Tooltip("밸브 아래 빈 통을 두는 칸. 빈 통이 있어야 밸브를 연다.")]
        [SerializeField] private OilCanSlot drainSlot;
        [Header("동작 값")]
        [SerializeField] private float pourSeconds = 3f;
        [Tooltip("부을 때 통을 기울이는 각도(도)와 축(pourPoint 기준). 통 입구 모서리가 아래로 가게 정한다.")]
        [SerializeField] private float pourTilt = 110f;
        [SerializeField] private Vector3 tiltAxis = new Vector3(1f, 0f, -1f);
        [Tooltip("붓는 시간 중 앞부분은 통을 기울이기만 하고 기름은 그 뒤부터 찬다(0~1).")]
        [SerializeField] private float tiltPortion = 0.15f;
        [Tooltip("가득 찬 기름을 배유 밸브로 다 빼는 데 걸리는 시간(초). 다 빼면 밸브가 저절로 닫힌다.")]
        [SerializeField] private float drainSeconds = 2f;
        [Tooltip("켜져 있으면 새 기름이 가득 찬 채로 시작한다.")]
        [SerializeField] private bool startsFull = true;
        [Tooltip("튀김 1개를 넣고 바구니를 내릴 때마다 더러워지는 양. 1이 되면 바구니를 내릴 수 없다. 봉지 하나(10개)에 2.7%다.")]
        [SerializeField] private float dirtPerPiece = 0.0027f;
        [Tooltip("이만큼(0~1) 쓸 때까지는 깨끗한 기름이다. 넘으면 튀긴 튀김의 익힘 점수가 깎인다.")]
        [SerializeField] private float cleanUntil = 0.8f;
        [Tooltip("다 쓴 기름(1)에서 튀겼을 때의 익힘 점수 배율. cleanUntil부터 여기까지 점점 줄어든다.")]
        [SerializeField] private float dirtiestScore = 0.5f;
        [Tooltip("기름 색. 알파가 낮으면 잠긴 튀김의 익는 색이 비쳐 보인다.")]
        [SerializeField] private Color cleanColor = new Color(1f, 0.86f, 0.42f, 0.2f);
        [SerializeField] private Color dirtyColor = new Color(0.22f, 0.11f, 0.04f, 0.9f);
        [Tooltip("배유 밸브를 열 때 돌리는 각도(도). 손잡이가 옆을 향하면 닫힘이고, 앞(손님 쪽)으로 돌아오면 열림이다.")]
        [SerializeField] private float valveOpenAngle = 90f;
        [Tooltip("배유 밸브 손잡이가 도는 축(밸브 로컬). 위(Y)로 두면 수평으로 돌아 아래 통에 닿지 않는다.")]
        [SerializeField] private Vector3 valveAxis = Vector3.up;
        [Tooltip("배유 밸브가 다 돌아가는 데 걸리는 시간(초). 천천히 출발해 빨라진다(Ease In).")]
        [SerializeField] private float valveSeconds = 0.3f;
        [Header("전원")]
        [SerializeField] private bool startsOn;
        [SerializeField] private SoundData powerSound;
        [Tooltip("배유 밸브가 열리고 닫힐 때 나는 소리.")]
        [SerializeField] private SoundData valveSound;
        [Tooltip("통에서 붓거나 배유 밸브로 빼는 동안 기름이 흐르는 소리.")]
        [SerializeField] private SoundLoop flowLoop;
        [Tooltip("설명 패널의 전원 상태 글씨 색. 켜짐은 연한 빨강, 꺼짐은 연한 파랑.")]
        [SerializeField] private Color onColor = new Color(0.94f, 0.5f, 0.5f);
        [SerializeField] private Color offColor = new Color(0.44f, 0.66f, 0.86f);
        [Tooltip("전원 표시등(빨간 부분)이 있는 렌더러와 그 재질 칸. 켜면 밝게 빛나고 끄면 어두워진다.")]
        [SerializeField] private MeshRenderer lampRenderer;
        [SerializeField] private int lampMaterialIndex = 2;
        [SerializeField] private Color lampOnBase = new Color(1f, 0.25f, 0.15f);
        [ColorUsage(false, true)]
        [SerializeField] private Color lampOnGlow = new Color(6f, 0.6f, 0.25f);
        [SerializeField] private Color lampOffBase = new Color(0.18f, 0.02f, 0.015f);
        [Header("열선")]
        [Tooltip("기름통 안 열선. 전원을 켜면 천천히 달궈지고 끄면 천천히 식는다. 비워 두면 바뀌지 않는다.")]
        [SerializeField] private Renderer heaterRenderer;
        [SerializeField] private Color heaterHotBase = new Color(0.3f, 0.075f, 0.045f);
        [ColorUsage(false, true)]
        [SerializeField] private Color heaterHotGlow = new Color(0.22f, 0.022f, 0.005f);
        [Tooltip("다 달궈지거나 다 식는 데 걸리는 시간(초).")]
        [SerializeField] private float heatSeconds = 3f;
        [Header("불")]
        [Tooltip("켜 둔 채 퇴근하면 다음 날 기름 위에 나는 불. 비워 두면 나지 않는다.")]
        [SerializeField] private FryerFire firePrefab;
        [Header("기름 표면")]
        [Tooltip("기름 표면 잔물결(노멀 맵)이 흘러가는 속도(UV/초). 아주 작게 두어 살짝만 움직이게 한다.")]
        [SerializeField] private Vector2 flowSpeed = new Vector2(0.012f, 0.005f);
        [Tooltip("흐르는 방향이 천천히 흔들리는 폭(UV)과 한 번 흔들리는 시간(초).")]
        [SerializeField] private float swayAmount = 0.02f;
        [SerializeField] private float swaySeconds = 6f;

        [Tooltip("전원을 켜고 끄라고 안내할 때 화살표가 가리킬 자리(앞판의 표시등).")]
        [SerializeField] private Transform powerSpot;

        private OilCan pouring;
        private FryerFire fire;
        private MaterialPropertyBlock block;
        // 밸브가 0(닫힘)에서 1(열림)로 일정하게 움직이는 값. 각도는 이 값을 이즈인으로 바꿔 정한다.
        private float valveTimer;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        // 이 튀김기만의 표시등 재질 사본. 같은 재질을 쓰는 다른 기구 표시등은 그대로 둔다.
        private Material lamp;
        // 이 튀김기만의 열선 재질 사본과 달궈진 정도(0~1).
        private Material heater;
        private Color heaterCold;
        private float heat;
        private static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");
        private Vector2 tiling = Vector2.one;
        private Vector2 flow;

        // 0이면 비었고 1이면 가득이다.
        public float Level { get; private set; }
        // 0이면 새 기름이고 1이면 더 튀길 수 없을 만큼 더럽다. 다 빼면 0으로 돌아간다.
        public float Dirt { get; private set; }
        public bool ValveOpen { get; private set; }
        public float PourSeconds => pourSeconds;
        // 기름 표면 높이(월드).
        public float SurfaceY => oilRenderer.bounds.max.y;
        public OilCanSlot DrainSlot => drainSlot;
        public Transform PowerSpot => powerSpot != null ? powerSpot : transform;
        // 켜져 있어야 내린 바구니가 튀겨진다. E나 왼쪽 클릭으로 켜고 끈다.
        public bool PowerOn { get; private set; }

        // 불타는 동안은 전원, 바구니, 기름을 모두 쓸 수 없다. 끄면 그대로 다시 쓴다.
        public bool Burning => fire != null && fire.Burning;

        public string UseLabel => Burning ? "" : Loc.Get(PowerOn ? "fryer.powerOff" : "fryer.powerOn");

        public void Use()
        {
            if (Burning) return;
            PowerOn = !PowerOn;
            if (powerSound != null) powerSound.Play(transform.position);
            RefreshLamp();
        }

        // 저장한 기름 양과 더러움, 불을 되돌린다. 전원은 늘 꺼진 채로 시작한다.
        public void Restore(float level, float dirt, bool burning)
        {
            Level = level;
            Dirt = dirt;
            RefreshOil();
            PowerOn = burning;
            BurnIfLeftOn();
            RefreshLamp();
        }

        // 켜 둔 채 퇴근했으면 불이 난다. 전원은 이때 끊긴다.
        public void BurnIfLeftOn()
        {
            if (!PowerOn || firePrefab == null) return;
            PowerOn = false;
            RefreshLamp();
            fire = Instantiate(firePrefab, transform);
            var place = transform.position;
            place.y = Level > 0f ? SurfaceY : oil.position.y;
            fire.transform.position = place;
        }

        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get(nameText);
            if (Burning)
            {
                sheet.Note = Loc.Get("fryer.burning");
                return;
            }
            var state = PowerOn ? Loc.Get("fryer.on") : Loc.Get("fryer.off");
            sheet.Note = Loc.Get("fryer.power", $"<color=#{ColorUtility.ToHtmlStringRGB(PowerOn ? onColor : offColor)}>{state}</color>");
            if (ValveOpen || !HasOil) sheet.AddRow(null, Loc.Get("oil.row"), ValveOpen ? Loc.Get("oil.draining") : Loc.Get("oil.none"));
            else DescribeGauge(sheet, Dirt, cleanUntil);
        }

        // 남은 깨끗함이 100%에서 줄어드는 기름 게이지. 앞쪽 (1 - cleanUntil) 구간은 어두운 색, 그 뒤는 깨끗한 색이다. %는 반올림한 정수다.
        public static void DescribeGauge(InfoSheet sheet, float dirt, float cleanUntil)
        {
            var left = 1f - dirt;
            var text = dirt >= 1f ? Loc.Get("oil.replace") : $"{Mathf.RoundToInt(left * 100f)}%";
            var mark = 1f - cleanUntil;
            sheet.AddGauge(Loc.Get("oil.gauge"), left, new Vector2(mark, mark), text, GaugeKind.Oil);
        }

        // 지금 기름으로 튀긴 튀김의 익힘 점수 배율. 깨끗한 구간은 1이다.
        public float ScoreFactor => Dirt <= cleanUntil ? 1f : Mathf.Lerp(1f, dirtiestScore, (Dirt - cleanUntil) / (1f - cleanUntil));
        public float CleanUntil => cleanUntil;
        // 가득 차 있으면 튀긴다. 바구니를 새로 내리려면 기름이 덜 더러워야 한다.
        public bool HasOil => Level >= 1f;
        public bool CanLower => !Burning && HasOil && Dirt < 1f;
        // 비어 있고 밸브가 닫혀 있어야 새 기름을 붓는다.
        public bool CanPour => !Burning && Level <= 0f && !ValveOpen;
        // 기름이 있고 아래 칸에 빈 통이 있을 때만 연다. 열린 동안은 다 빠질 때까지 닫지 않는다.
        public bool CanOpenValve => !Burning && !ValveOpen && HasOil && pouring == null && drainSlot != null && drainSlot.HasEmptyCan;
        public string ValveLabel => CanOpenValve ? Loc.Get("oil.openValve") : "";

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            var st = oilRenderer.sharedMaterial.GetVector(BaseMapSt);
            tiling = new Vector2(st.x, st.y);
            PowerOn = startsOn;
            if (lampRenderer != null)
            {
                var materials = lampRenderer.sharedMaterials;
                lamp = new Material(materials[lampMaterialIndex]) { name = materials[lampMaterialIndex].name + " (전원)" };
                lamp.EnableKeyword("_EMISSION");
                materials[lampMaterialIndex] = lamp;
                lampRenderer.sharedMaterials = materials;
            }
            RefreshLamp();
            if (heaterRenderer != null)
            {
                heater = new Material(heaterRenderer.sharedMaterial) { name = heaterRenderer.sharedMaterial.name + " (열선)" };
                heater.EnableKeyword("_EMISSION");
                heaterCold = heater.GetColor(BaseColor);
                heaterRenderer.sharedMaterial = heater;
                heat = PowerOn ? 1f : 0f;
                RefreshHeater();
            }
            if (startsFull) Level = 1f;
            RefreshOil();
        }

        private void OnDestroy()
        {
            if (lamp != null) Destroy(lamp);
            if (heater != null) Destroy(heater);
        }

        private void AnimateHeater()
        {
            var goal = PowerOn ? 1f : 0f;
            if (heater == null || heat == goal) return;
            heat = Mathf.MoveTowards(heat, goal, heatSeconds > 0f ? Time.deltaTime / heatSeconds : 1f);
            RefreshHeater();
        }

        private void RefreshHeater()
        {
            var eased = Mathf.SmoothStep(0f, 1f, heat);
            heater.SetColor(BaseColor, Color.Lerp(heaterCold, heaterHotBase, eased));
            heater.SetColor(EmissionColor, heaterHotGlow * eased);
        }

        // 켜져 있으면 표시등을 밝게 빛내고, 꺼져 있으면 빛을 끄고 어둡게 한다.
        private void RefreshLamp()
        {
            if (lamp == null) return;
            lamp.SetColor(BaseColor, PowerOn ? lampOnBase : lampOffBase);
            lamp.SetColor(EmissionColor, PowerOn ? lampOnGlow : Color.black);
        }

        private void Update()
        {
            AnimateValve();
            AnimateHeater();
            Flow();
            if (flowLoop != null) flowLoop.Amount = ValveOpen || (pouring != null && Level > 0f) ? 1f : 0f;
            if (!ValveOpen) return;
            Level = Mathf.Max(0f, Level - Time.deltaTime / drainSeconds);
            RefreshOil();
            if (Level > 0f) return;
            // 다 빠지면 아래 통에 지금 더러움 그대로 담기고 밸브가 닫힌다.
            drainSlot.FinishDrain(Dirt);
            Dirt = 0f;
            SetValve(false);
        }

        public void OpenValve()
        {
            if (!CanOpenValve) return;
            drainSlot.BeginDrain();
            SetValve(true);
        }

        private void SetValve(bool open)
        {
            ValveOpen = open;
            if (valveSound != null) valveSound.Play(valve.position);
        }

        // 열 때와 닫을 때 모두 천천히 출발해 빨라진다.
        private void AnimateValve()
        {
            var target = ValveOpen ? 1f : 0f;
            if (Mathf.Approximately(valveTimer, target)) return;
            var step = valveSeconds > 0f ? Time.deltaTime / valveSeconds : 1f;
            valveTimer = Mathf.MoveTowards(valveTimer, target, step);
            var eased = ValveOpen ? valveTimer * valveTimer : 1f - (1f - valveTimer) * (1f - valveTimer);
            valve.localRotation = Quaternion.AngleAxis(valveOpenAngle * eased, valveAxis);
        }

        // 잔물결 노멀 맵을 한 방향으로 아주 천천히 밀고, 그 방향을 살짝 흔들어 기름이 고여 있지 않고 일렁이게 한다.
        private void Flow()
        {
            if (Level <= 0f) return;
            flow += flowSpeed * Time.deltaTime;
            var sway = swaySeconds > 0f ? Mathf.Sin(Time.time * 2f * Mathf.PI / swaySeconds) * swayAmount : 0f;
            oilRenderer.GetPropertyBlock(block);
            block.SetVector(BaseMapSt, new Vector4(tiling.x, tiling.y, flow.x + sway, flow.y - sway * 0.5f));
            oilRenderer.SetPropertyBlock(block);
        }

        public void AddDirt(int pieces)
        {
            Dirt = Mathf.Min(1f, Dirt + pieces * dirtPerPiece);
            RefreshOil();
        }

        // 손에 든 통을 붓는 자리로 띄운다. 이후 progress(0~1)로 기울기와 기름 양을 정한다.
        public void BeginPour(OilCan can)
        {
            pouring = can;
            // 뺐던 기름을 다시 부으면 그 더러움 그대로 찬다. 새 통은 0이다.
            Dirt = can.Dirt;
            can.Item.PutInto(pourPoint, Vector3.zero);
        }

        public void SetPour(float progress)
        {
            var tilt = Mathf.Clamp01(progress / tiltPortion);
            pouring.transform.localRotation = Quaternion.AngleAxis(pourTilt * tilt, tiltAxis.normalized);
            Level = Mathf.Clamp01((progress - tiltPortion) / (1f - tiltPortion));
            RefreshOil();
            if (progress > tiltPortion) pouring.ShowStream(Level > 0f ? oilRenderer.bounds.max.y : oil.position.y);
            else pouring.HideStream();
        }

        // 끝까지 부으면 통에 담겨 있던 기름으로 가득 차고 통은 빈 통이 된다.
        public void FinishPour()
        {
            Level = 1f;
            RefreshOil();
            pouring.Empty();
            pouring = null;
        }

        // 다 붓기 전에 손을 떼면 붓지 않은 것으로 되돌린다.
        public void CancelPour()
        {
            Level = 0f;
            Dirt = 0f;
            RefreshOil();
            pouring.HideStream();
            pouring = null;
        }

        private void RefreshOil()
        {
            oil.gameObject.SetActive(Level > 0f);
            oil.localScale = new Vector3(1f, Mathf.Max(Level, 0.001f), 1f);
            oilRenderer.GetPropertyBlock(block);
            block.SetColor(BaseColor, Color.Lerp(cleanColor, dirtyColor, Dirt));
            oilRenderer.SetPropertyBlock(block);
        }
    }
}
