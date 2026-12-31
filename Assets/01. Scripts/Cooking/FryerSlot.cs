// 튀김기의 바구니 칸 하나. 바구니를 받아 두고, 내리면 안의 재료를 튀긴다. 설명 패널에 담긴 튀김과 튀김 정도 게이지를 보인다
using Dosirak.Audio;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine.Localization;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class FryerSlot : MonoBehaviour, IMachineInput, IInteractable, IInfoSource
    {
        [SerializeField] private ItemData basketKind;
        [SerializeField] private Transform socket;
        [SerializeField] private Item startingBasket;
        [SerializeField] private float lowerDepth = 0.2f;
        [Tooltip("바구니를 끝까지 내리거나 올리는 데 걸리는 시간(초). 내릴 때는 천천히 출발해 점점 빨라진다(Ease In).")]
        [SerializeField] private float lowerSeconds = 0.8f;
        [Tooltip("이 칸이 걸린 기름통. 비워 두면 기름 없이 튀긴다 (PoC 씬).")]
        [SerializeField] private FryerOil oil;
        [Tooltip("튀기는 동안 기름 표면에 띄우는 기포와 튀는 기름 방울 프리팹. 비워 두면 없다.")]
        [SerializeField] private ParticleSystem fryFxPrefab;
        [Tooltip("이만큼 담으면 파티클이 가장 많이 나온다. 적게 담으면 줄어들고, 1개만 담아도 fryFxLeast 비율은 나온다.")]
        [SerializeField] private int fryFxFullCount = 10;
        [SerializeField] private float fryFxLeast = 0.35f;
        [Tooltip("지글거리는 소리. 파티클처럼 담은 개수가 많을수록 커진다.")]
        [SerializeField] private SoundLoop fryLoop;
        [SerializeField] private SoundData lowerSound;
        [SerializeField] private SoundData raiseSound;
        [Tooltip("덜 익은 것이 하나도 남지 않게 된 순간에 한 번 울린다.")]
        [SerializeField] private SoundData readySound;
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.fryerBasketSlot");

        private Item basket;
        private PieceContainer contents;
        private Vector3 raisedPosition;
        // 0이면 다 올라갔고 1이면 다 내려갔다.
        private float lowered;
        private bool wasBurning;
        private ParticleSystem[] fryFx;
        private float[] fryRates;
        // 튀기는 동안 덜 익은 것이 있었는지.
        private bool hadRaw;

        public bool IsLowered { get; private set; }
        public PieceContainer Contents => contents;
        // 걸려 있는 바구니. 없으면 null.
        public Item Basket => basket;
        // 기름이 없거나 너무 더러우면 내릴 수 없다. 얼어붙은 튀김이 들어 있어도 다시 튀길 수 없다.
        public string UseLabel => basket == null || Burning ? "" : IsLowered ? Loc.Get("fryer.raise") : !CanLower ? "" : Loc.Get("fryer.lower");
        // 걸린 바구니를 조준해도 칸이 설명한다.
        public bool CoversHeldItems => true;

        // 게이지는 담긴 것의 평균 익힌 시간을 조리 프로필의 gaugeSeconds로 나눈 값이다. 두 선 사이에서 건지면 잘 익는다.
        public void Describe(InfoSheet sheet)
        {
            if (Burning)
            {
                oil.Describe(sheet);
                return;
            }
            sheet.Title = Loc.Get(nameText);
            if (basket == null)
            {
                sheet.Note = Loc.Get("fryer.noBasket");
                return;
            }
            contents.DescribeContents(sheet, false);
            // 바구니를 올려 두면 튀김이 트레이에서처럼 식는다. 얼마나 식었는지 체온계로 보인다.
            if (!IsLowered) contents.DescribeHeat(sheet);
            var profile = contents.Count > 0 ? contents.Last.Data.CookProfile : null;
            if (profile == null) return;
            var seconds = 0f;
            foreach (var p in contents.Pieces) seconds += p.CookSeconds;
            var progress = Mathf.Clamp01(seconds / contents.Count / profile.GaugeSeconds);
            var marks = new Vector2(profile.GoodFrom, profile.BurntFrom) / profile.GaugeSeconds;
            sheet.AddGauge(Loc.Get("fryer.gauge"), progress, marks, $"{Mathf.RoundToInt(progress * 100f)}%");
        }

        private bool Burning => oil != null && oil.Burning;
        private bool CanLower => (oil == null || oil.CanLower) && !contents.HasFrozen;

        // Item.Awake가 끝난 뒤에 넣어야 해서 Start에서 처리한다.
        private void Start()
        {
            raisedPosition = socket.localPosition;
            if (startingBasket == null) return;
            // 택배 상자에서 나오자마자 들린 튀김기는 충돌체가 꺼져 있다. 켜면 제 바구니에 걸려 그 자리에 놓지 못하므로 그대로 둔다. 내려놓으면 FixtureCarrier가 켠다.
            var hittable = startingBasket.GetComponent<Collider>().enabled;
            Receive(startingBasket);
            startingBasket.SetHittable(hittable);
        }

        private void Update()
        {
            if (basket != null && basket.transform.parent != socket) Release();
            // 불타는 동안은 걸린 바구니도 집을 수 없다.
            if (Burning != wasBurning)
            {
                wasBurning = Burning;
                if (basket != null) basket.SetHittable(!wasBurning && !IsLowered);
            }
            // 내린 정도를 일정한 빠르기로 옮기고 제곱으로 깊이를 정한다. 내릴 때는 천천히 출발하고, 올릴 때는 빠르게 출발해 위에서 멈춘다.
            var goal = IsLowered ? 1f : 0f;
            if (lowered != goal)
            {
                lowered = Mathf.MoveTowards(lowered, goal, lowerSeconds > 0f ? Time.deltaTime / lowerSeconds : 1f);
                socket.localPosition = raisedPosition + Vector3.down * (lowerDepth * lowered * lowered);
            }
            // 내린 뒤에 기름을 빼면 더 익지 않는다.
            // 끝까지 내려가 기름에 잠긴 뒤부터 익는다.
            var frying = IsLowered && lowered >= 1f && (oil == null || (oil.HasOil && oil.PowerOn));
            ShowFryFx(frying && contents.Count > 0);
            if (fryLoop != null) fryLoop.Amount = frying && contents.Count > 0 ? FryAmount : 0f;
            if (!frying)
            {
                hadRaw = false;
                return;
            }
            contents.Cook(Time.deltaTime);
            var raw = false;
            foreach (var piece in contents.Pieces) raw |= piece.Doneness == Doneness.Raw;
            if (hadRaw && !raw && contents.Count > 0 && readySound != null) readySound.Play(transform.position);
            hadRaw = raw;
            // 많이 쓴 기름에서 튀기면 익힘 점수가 깎인다.
            if (oil != null)
                foreach (var piece in contents.Pieces) piece.MarkOil(oil.ScoreFactor);
        }

        private float FryAmount => Mathf.Lerp(fryFxLeast, 1f, (float)contents.Count / fryFxFullCount);

        // 튀기는 동안 기름 표면에 기포와 기름 방울을 낸다. 담은 개수가 많을수록 많이 나온다.
        private void ShowFryFx(bool show)
        {
            if (fryFxPrefab == null || oil == null || (!show && fryFx == null)) return;
            if (fryFx == null)
            {
                fryFx = Instantiate(fryFxPrefab, transform).GetComponentsInChildren<ParticleSystem>();
                fryRates = System.Array.ConvertAll(fryFx, p => p.emission.rateOverTimeMultiplier);
            }
            if (!show)
            {
                if (fryFx[0].isEmitting) fryFx[0].Stop(true, ParticleSystemStopBehavior.StopEmitting);
                return;
            }
            var place = transform.position;
            place.y = oil.SurfaceY;
            fryFx[0].transform.position = place;
            var amount = FryAmount;
            for (var i = 0; i < fryFx.Length; i++)
            {
                var emission = fryFx[i].emission;
                emission.rateOverTimeMultiplier = fryRates[i] * amount;
            }
            if (!fryFx[0].isEmitting) fryFx[0].Play(true);
        }

        // 방금 꺼낸 자기 바구니는 Update 전이라도 다시 받는다.
        public bool CanReceive(Item item) => !Burning && (basket == null || (basket == item && item.transform.parent != socket)) && item.Data == basketKind;

        public void Receive(Item item)
        {
            if (basket != null) Release();
            basket = item;
            contents = item.GetComponent<PieceContainer>();
            item.Home = this;
            item.PutInto(socket, Vector3.zero, true);
        }

        // 바구니가 걸릴 자리에 반투명 미리보기를 띄운다.
        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            pose = new Pose(socket.position, socket.rotation);
            return true;
        }

        // 걸린 바구니는 직접 집으므로 따로 꺼내지 않는다.
        public bool CanUnload => false;

        public Item Docked => basket != null && basket.transform.parent == socket ? basket : null;

        public Item Unload() => null;

        public void Use()
        {
            if (basket == null || Burning || (!IsLowered && !CanLower)) return;
            IsLowered = !IsLowered;
            // 빈 바구니나 꺼진 기름에서는 지글거리지 않는다.
            var sizzle = IsLowered ? lowerSound : raiseSound;
            if (sizzle != null && contents.Count > 0 && oil != null && oil.HasOil && oil.PowerOn) sizzle.Play(transform.position);
            // 넣은 튀김 개수만큼 기름이 더러워진다.
            if (IsLowered && oil != null) oil.AddDirt(contents.Count);
            // 기름에 잠긴 동안은 바구니를 집을 수 없다.
            basket.SetHittable(!IsLowered);
        }

        private void Release()
        {
            basket = null;
            contents = null;
            IsLowered = false;
            lowered = 0f;
            socket.localPosition = raisedPosition;
        }
    }
}
