// 양수 팬. 고기 팩 하나를 통째로 받아 불에 닿은 아랫면만 굽고, 뒤집으면 두 면이 바뀌며, 두 면이 다 잘 익으면 재료 트레이에 전부 쏟는다
using Dosirak.Audio;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class FryPan : MonoBehaviour, IInteractable
    {
        [Tooltip("팩에 든 익히기 전 고기. 팬에는 이 고기가 든 팩만 올린다.")]
        [SerializeField] private ItemData rawKind;
        [Tooltip("두 면이 다 익은 뒤 트레이에 담기는 낱개의 종류와 프리팹.")]
        [SerializeField] private ItemData cookedKind;
        [SerializeField] private Item piecePrefab;
        [Tooltip("한 면의 익는 시간, 타는 시간, 게이지 길이와 단계별 머티리얼. 두 면을 따로 잰다.")]
        [SerializeField] private CookProfileData profile;
        [Header("고기 모양")]
        [Tooltip("뒤집을 때 도는 축. 고기 두께의 가운데에 둔다.")]
        [SerializeField] private Transform meat;
        [Tooltip("첫 서브메시가 처음의 윗면, 둘째 서브메시가 처음의 아랫면이다.")]
        [SerializeField] private MeshRenderer meatRenderer;
        [Tooltip("뒤집는 데 걸리는 시간(초)과 그동안 떠오르는 높이(m).")]
        [SerializeField] private float flipSeconds = 0.45f;
        [SerializeField] private float flipHeight = 0.16f;
        [Header("소리")]
        [SerializeField] private SoundLoop sizzleLoop;
        [SerializeField] private SoundData flipSound;

        // 처음의 윗면(0)과 아랫면(1)이 익은 시간(초).
        private readonly float[] sides = new float[2];
        private readonly Doneness[] shown = new Doneness[2];
        // 지금 불에 닿는 면.
        private int down = 1;
        private int servings;
        private float flipTimer;
        private Vector3 meatRest;
        private float temperature;
        private float hotTimer;
        private int cookedFrame = -1;

        public bool HasMeat => servings > 0;
        public bool AllGood => HasMeat && Of(0) == Doneness.Good && Of(1) == Doneness.Good;
        private bool Flipping => flipTimer > 0f;
        private Doneness Of(int side) => profile.Evaluate(sides[side]);

        // 화구에 올려 둔 팬만 뒤집는다.
        public string UseLabel => HasMeat && GetComponentInParent<StoveBurner>() != null ? Loc.Get("pan.flip") : "";

        private void Awake()
        {
            meatRest = meat.localPosition;
            Clear();
        }

        public void Use()
        {
            if (Flipping || UseLabel.Length == 0) return;
            down = 1 - down;
            flipTimer = flipSeconds;
            if (flipSound != null) flipSound.Play(transform.position);
        }

        // 팩은 나누지 않고 통째로 올린다.
        public bool CanAdd(PieceContainer pack) => !HasMeat && pack != null && pack.Count > 0 && pack.Kind == rawKind;

        public void Add(PieceContainer pack)
        {
            Clear();
            servings = pack.Count;
            while (pack.Count > 0) Destroy(pack.TakeOne(null).gameObject);
            meatRenderer.enabled = true;
        }

        // 빈 트레이에만 전부 쏟는다.
        public bool CanPourInto(PieceContainer tray) => AllGood && !Flipping && tray != null && tray.Count == 0 && tray.AcceptsKind(cookedKind);

        public void PourInto(PieceContainer tray)
        {
            for (var i = 0; i < servings; i++)
            {
                var piece = Instantiate(piecePrefab);
                piece.Init(cookedKind);
                piece.SetHeat(temperature, hotTimer);
                tray.Receive(piece);
            }
            Clear();
        }

        // 고기를 비운다(버리기, 다음 날 폐기).
        public void Clear()
        {
            servings = 0;
            sides[0] = sides[1] = 0f;
            down = 1;
            flipTimer = 0f;
            temperature = 0f;
            hotTimer = 0f;
            meat.localPosition = meatRest;
            meat.localRotation = Quaternion.identity;
            meatRenderer.enabled = false;
            RefreshLook();
        }

        // 켜진 화구가 매 프레임 부른다. 공중에서 뒤집히는 동안은 익지 않는다.
        public void Cook(float deltaTime)
        {
            if (!HasMeat || Flipping) return;
            cookedFrame = Time.frameCount;
            sides[down] += deltaTime;
            temperature = 1f;
            hotTimer = 0f;
            if (Of(down) != shown[down]) RefreshLook();
        }

        private void Update()
        {
            if (Flipping)
            {
                flipTimer = Mathf.Max(0f, flipTimer - Time.deltaTime);
                var t = 1f - flipTimer / flipSeconds;
                var from = down == 0 ? 0f : 180f;
                meat.localRotation = Quaternion.Euler(from + 180f * Mathf.SmoothStep(0f, 1f, t), 0f, 0f);
                meat.localPosition = meatRest + Vector3.up * (flipHeight * 4f * t * (1f - t));
            }
            // 불에서 내려놓은 고기는 트레이에 담은 것과 같은 빠르기로 식는다.
            if (!HasMeat || Time.frameCount - cookedFrame <= 1) return;
            hotTimer += Time.deltaTime;
            if (hotTimer > cookedKind.HoldSeconds) temperature = Mathf.Max(0f, temperature - cookedKind.CoolPerSecond * Time.deltaTime);
        }

        private void LateUpdate()
        {
            if (sizzleLoop != null) sizzleLoop.Amount = cookedFrame == Time.frameCount ? 1f : 0f;
        }

        // 앞면(처음의 윗면)과 뒷면을 게이지 두 줄로 보인다. 뒤집어도 줄은 자리를 바꾸지 않는다.
        public void Describe(InfoSheet sheet)
        {
            if (!HasMeat)
            {
                sheet.Note = Loc.Get("common.empty");
                return;
            }
            var kind = AllGood ? cookedKind : rawKind;
            sheet.AddRow(kind.Icon, kind.DisplayName, $"x{servings}");
            AddGauge(sheet, "pan.front", 0);
            AddGauge(sheet, "pan.back", 1);
            if (AllGood) sheet.SetThermometer(temperature, false);
        }

        private void AddGauge(InfoSheet sheet, string key, int side)
        {
            var progress = Mathf.Clamp01(sides[side] / profile.GaugeSeconds);
            sheet.AddGauge(Loc.Get(key), progress, new Vector2(profile.GoodFrom, profile.BurntFrom) / profile.GaugeSeconds, $"{Mathf.RoundToInt(progress * 100f)}%");
        }

        // 익는 면은 아래에 있어 바뀌는 순간이 보이지 않으므로 섞지 않고 바로 바꾼다.
        private void RefreshLook()
        {
            var mats = meatRenderer.sharedMaterials;
            for (var i = 0; i < 2; i++)
            {
                shown[i] = Of(i);
                mats[i] = profile.MaterialOf(shown[i]);
            }
            meatRenderer.sharedMaterials = mats;
        }
    }
}
