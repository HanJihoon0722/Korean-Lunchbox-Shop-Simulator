// 밥솥 내솥. 쌀(g)과 물을 담고, 양에 맞춰 쌀 면과 물 면의 높이를 바꾼다. 밥을 지으면 면이 부풀고 밥 재질로 바뀌며 김이 나고, 주걱으로 밥을 덜거나 되돌린다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class RicePot : MonoBehaviour
    {
        [Tooltip("담을 수 있는 쌀(g). 쌀은 지으면 두 배가 되므로 3000이면 밥 6kg이다.")]
        [SerializeField] private int maxGrams = 3000;
        [Tooltip("0보다 크면 이만큼(쌀 기준 g) 밥이 된 채로 시작한다.")]
        [SerializeField] private int startCookedGrams;
        [Tooltip("쌀 면. 원점이 면 높이다.")]
        [SerializeField] private Transform riceSurface;
        [SerializeField] private Transform waterSurface;
        [Tooltip("내솥 안 바닥 높이(로컬 m).")]
        [SerializeField] private float floorY = 0.014f;
        [Tooltip("쌀을 가득 넣었을 때의 높이를 kg으로 나눈 값(m).")]
        [SerializeField] private float heightPerKg = 0.016f;
        [Tooltip("양에 따라 높이가 오르는 곡선. 1이면 양에 비례하고, 작을수록 처음에 많이 오른다. 0.35면 3kg 중 1kg만 넣어도 가득 찬 높이의 68%까지 온다.")]
        [SerializeField, Range(0.3f, 1f)] private float heightCurve = 0.35f;
        [Tooltip("쌀을 부으면 면이 새 높이까지 올라가는 시간(초). 빠르게 출발해 천천히 멈춘다(Ease Out).")]
        [SerializeField] private float pourSeconds = 0.3f;
        [Tooltip("물이 다 차면 쌀 면 위로 올라오는 높이(m).")]
        [SerializeField] private float waterMargin = 0.015f;
        [Tooltip("쌀 사이 빈틈의 비율(0~1). 물은 바닥부터 이 빈틈을 채우며 오르고, 다 채운 뒤 쌀 면 위로 올라온다. 0.5면 쌀 3kg에서 물을 약 77% 받았을 때 쌀 위로 물이 보인다.")]
        [SerializeField, Range(0.05f, 1f)] private float porosity = 0.5f;
        [Tooltip("지은 밥 면의 재질.")]
        [SerializeField] private Material cookedMaterial;
        [Tooltip("밥이 되면 쌀보다 몇 배 높이로 부푸는지.")]
        [SerializeField] private float cookedRise = 2.3f;
        [Tooltip("다 된 밥 위로 계속 피어오르는 김. 밥 면을 따라 올라간다.")]
        [SerializeField] private ParticleSystem steam;
        [Tooltip("뚜껑을 열 때 한꺼번에 퍼져 나오는 김.")]
        [SerializeField] private ParticleSystem steamPuff;

        // 넣은 쌀(g). 밥이 되어도 쌀 기준으로 센다(밥 무게는 두 배).
        public int Grams { get; private set; }
        // 받은 물의 양(0~1). 1이면 쌀 위 waterMargin까지 찼다.
        public float Water { get; private set; }
        public bool Cooked { get; private set; }
        public int Room => maxGrams - Grams;
        // 물을 받기 시작하면 쌀을 더 넣지 못한다.
        public bool CanAddRice => Water <= 0f && !Cooked && Room > 0;
        // 쌀이 있고 아직 물을 받지 않았으면 물을 받는다.
        public bool CanTakeWater => Grams > 0 && Water <= 0f && !Cooked;
        public bool ReadyToCook => Water >= 1f && !Cooked;
        public Item Item { get; private set; }
        // 닫힌 밥솥 안에 있으면 김이 보이지 않는다. 밥솥이 정한다.
        public bool Covered { get; set; }
        // 개수대에서 물을 받는 중이면 집지 못한다. 개수대가 정한다.
        public bool Filling { get; set; }
        // 물줄기가 닿는 면의 높이(월드). 물이 쌀 속에 있으면 쌀 면이다.
        public float SurfaceY => (waterSurface.gameObject.activeSelf ? waterSurface : riceSurface).position.y;

        private Material rawMaterial;
        // 지금 보이는 쌀 높이(내솥 바닥부터 m)와, 부을 때 출발한 높이, 올라간 정도(0~1).
        private float shownHeight;
        private float pourFrom;
        private float pourTimer = 1f;

        private float RiceHeight => maxGrams / 1000f * heightPerKg * Mathf.Pow((float)Grams / maxGrams, heightCurve) * (Cooked ? cookedRise : 1f);

        private void Awake()
        {
            Item = GetComponent<Item>();
            rawMaterial = riceSurface.GetComponent<Renderer>().sharedMaterial;
            Grams = Mathf.Min(maxGrams, startCookedGrams);
            if (Grams > 0) Cook();
            else Refresh();
        }

        private void Update()
        {
            if (pourTimer < 1f)
            {
                pourTimer = pourSeconds > 0f ? Mathf.Min(1f, pourTimer + Time.deltaTime / pourSeconds) : 1f;
                ShowSurfaces();
            }
            var on = Cooked && !Covered;
            if (on && !steam.isEmitting) steam.Play();
            else if (!on && steam.isEmitting) steam.Stop();
        }

        // 뚜껑을 열 때 다 된 밥이면 김이 확 퍼진다.
        public void Puff()
        {
            if (Cooked) steamPuff.Play();
        }

        public void Describe(InfoSheet sheet)
        {
            if (Grams <= 0)
            {
                sheet.Note = Loc.Get("common.empty");
                return;
            }
            if (Cooked)
            {
                sheet.Note = Loc.Get("rice.cooked", Grams * 2);
                return;
            }
            // 물을 받는 동안은 받은 양이 0%에서 100%까지 오른다.
            if (Water > 0f && Water < 1f)
            {
                sheet.Note = Loc.Get("rice.water", Mathf.FloorToInt(Water * 100f));
                return;
            }
            sheet.Note = Loc.Get(Water >= 1f ? "rice.amountWatered" : "rice.amount", Grams, maxGrams);
        }

        public void AddRice(int grams)
        {
            Grams = Mathf.Min(maxGrams, Grams + grams);
            // 붓는 중에 또 부으면 지금 보이는 높이에서 이어 올라간다.
            pourFrom = shownHeight;
            pourTimer = 0f;
            ShowSurfaces();
        }

        public void SetWater(float water)
        {
            Water = Mathf.Clamp01(water);
            ShowSurfaces();
        }

        // 물을 다 먹고 밥이 된다.
        public void Cook()
        {
            Cooked = true;
            Water = 0f;
            riceSurface.GetComponent<Renderer>().sharedMaterial = cookedMaterial;
            Refresh();
        }

        // 밥을 grams만큼(남은 것이 적으면 남은 만큼) 덜어 내고 덜어 낸 양을 돌려준다. 다 비면 다시 쌀을 넣을 수 있는 빈 내솥이 된다.
        public int TakeCooked(int grams)
        {
            var taken = Mathf.Min(grams, Grams);
            Grams -= taken;
            if (Grams <= 0)
            {
                Cooked = false;
                riceSurface.GetComponent<Renderer>().sharedMaterial = rawMaterial;
            }
            Refresh();
            return taken;
        }

        // 저장한 생쌀과 물을 되돌린다. 지은 밥은 다음 날 남지 않으므로 저장되지 않는다.
        public void Restore(int grams, float water)
        {
            Spoil();
            Grams = grams;
            Water = water;
            Refresh();
        }

        // 다음 날 남은 밥을 버린다. 내솥은 빈 채로 남는다.
        public void Spoil() => TakeCooked(Grams);

        // 밥이 든 내솥이나 물 없는 빈 내솥에 자리가 있으면 밥을 되돌린다.
        public bool CanReturnCooked(int grams) => (Cooked || (Grams <= 0 && Water <= 0f)) && grams <= Room;

        public void ReturnCooked(int grams)
        {
            Grams += grams;
            if (!Cooked) Cook();
            else Refresh();
        }

        // 올라가던 것을 마치고 지금 양의 높이로 바로 보인다.
        private void Refresh()
        {
            pourTimer = 1f;
            ShowSurfaces();
        }

        private void ShowSurfaces()
        {
            shownHeight = Mathf.Lerp(pourFrom, RiceHeight, 1f - (1f - pourTimer) * (1f - pourTimer));
            var riceY = floorY + shownHeight;
            riceSurface.gameObject.SetActive(Grams > 0);
            riceSurface.localPosition = new Vector3(0f, riceY, 0f);
            steam.transform.localPosition = steamPuff.transform.localPosition = new Vector3(0f, riceY, 0f);
            // 물은 바닥부터 쌀 사이 빈틈을 채우며 오르다가, 빈틈이 다 차면 쌀 면 위로 올라온다.
            var riceHeight = riceY - floorY;
            var gaps = porosity * riceHeight;
            var volume = Water * (gaps + waterMargin);
            var waterY = floorY + (volume <= gaps ? volume / porosity : riceHeight + volume - gaps);
            // 쌀 면 메시의 가장 낮은 곳보다 아래 있는 물은 쌀에 가려 보이지 않으므로 끈다.
            var riceBottom = riceY + riceSurface.GetComponent<MeshFilter>().sharedMesh.bounds.min.y;
            waterSurface.gameObject.SetActive(Water > 0f && waterY > riceBottom);
            waterSurface.localPosition = new Vector3(0f, waterY, 0f);
        }
    }
}
