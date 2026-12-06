// 밥솥 내솥. 쌀(g)과 물을 담고, 양에 맞춰 쌀 면과 물 면의 높이를 바꾼다. 밥을 지으면 면이 부풀고 밥 재질로 바뀐다
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class RicePot : MonoBehaviour
    {
        [Tooltip("담을 수 있는 쌀(g). 쌀은 지으면 두 배가 되므로 3000이면 밥 6kg이다.")]
        [SerializeField] private int maxGrams = 3000;
        [Tooltip("쌀 면. 원점이 면 높이다.")]
        [SerializeField] private Transform riceSurface;
        [SerializeField] private Transform waterSurface;
        [Tooltip("내솥 안 바닥 높이(로컬 m).")]
        [SerializeField] private float floorY = 0.014f;
        [Tooltip("쌀 1kg당 올라가는 쌀 면 높이(m).")]
        [SerializeField] private float heightPerKg = 0.016f;
        [Tooltip("물이 다 차면 쌀 면 위로 올라오는 높이(m).")]
        [SerializeField] private float waterMargin = 0.015f;
        [Tooltip("물이 차기 시작하는 높이. 쌀 면에서 이만큼 아래(m)에서 출발해 쌀 틈으로 스며 오른다.")]
        [SerializeField] private float waterStartBelow = 0.003f;
        [Tooltip("지은 밥 면의 재질.")]
        [SerializeField] private Material cookedMaterial;
        [Tooltip("밥이 되면 쌀보다 몇 배 높이로 부푸는지.")]
        [SerializeField] private float cookedRise = 2.3f;

        // 넣은 쌀(g). 밥이 되어도 쌀 기준으로 센다(밥 무게는 두 배).
        public int Grams { get; private set; }
        // 받은 물(0~1). 1이면 쌀 위 waterMargin까지 찼다.
        public float Water { get; private set; }
        public bool Cooked { get; private set; }
        public int Room => maxGrams - Grams;
        // 물을 받기 시작하면 쌀을 더 넣지 못한다.
        public bool CanAddRice => Water <= 0f && !Cooked && Room > 0;
        // 쌀이 있고 아직 물을 받지 않았으면 물을 받는다.
        public bool CanTakeWater => Grams > 0 && Water <= 0f && !Cooked;
        public bool ReadyToCook => Water >= 1f && !Cooked;
        public Item Item { get; private set; }
        // 물줄기가 닿는 면의 높이(월드).
        public float SurfaceY => (Water > 0f ? waterSurface : riceSurface).position.y;

        private void Awake()
        {
            Item = GetComponent<Item>();
            Refresh();
        }

        public void Describe(InfoSheet sheet)
        {
            if (Grams <= 0)
            {
                sheet.Note = "비어 있음";
                return;
            }
            if (Cooked)
            {
                sheet.Note = $"밥 {Grams * 2:N0}g";
                return;
            }
            var water = Water >= 1f ? ", 물 받음" : Water > 0f ? ", 물 받는 중" : "";
            sheet.Note = $"쌀 {Grams:N0}g / {maxGrams:N0}g{water}";
        }

        public void AddRice(int grams)
        {
            Grams = Mathf.Min(maxGrams, Grams + grams);
            Refresh();
        }

        public void SetWater(float water)
        {
            Water = Mathf.Clamp01(water);
            Refresh();
        }

        // 물을 다 먹고 밥이 된다.
        public void Cook()
        {
            Cooked = true;
            Water = 0f;
            riceSurface.GetComponent<Renderer>().sharedMaterial = cookedMaterial;
            Refresh();
        }

        private void Refresh()
        {
            var riceY = floorY + Grams / 1000f * heightPerKg * (Cooked ? cookedRise : 1f);
            riceSurface.gameObject.SetActive(Grams > 0);
            riceSurface.localPosition = new Vector3(0f, riceY, 0f);
            waterSurface.gameObject.SetActive(Water > 0f);
            waterSurface.localPosition = new Vector3(0f, riceY - waterStartBelow + (waterMargin + waterStartBelow) * Water, 0f);
        }
    }
}
