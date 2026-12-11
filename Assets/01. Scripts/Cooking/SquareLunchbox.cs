// 사각 도시락 용기. 밥이 든 주걱으로 담으면 하단 왼쪽 밥 칸에 밥이 찬다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class SquareLunchbox : MonoBehaviour
    {
        [Tooltip("밥을 담으면 켜지는 밥 칸의 밥 모양. 원점이 용기 원점(바닥 가운데)이다.")]
        [SerializeField] private GameObject rice;

        private TrayNest nest;
        // 담긴 밥(쌀 기준 g). 밥 무게는 두 배다.
        private int riceGrams;

        public bool IsEmpty => riceGrams <= 0;
        // 다른 용기가 위에 겹친 용기에는 담지 않는다.
        public bool CanAddRice => riceGrams <= 0 && (nest == null || !nest.HasUpper);

        private void Awake()
        {
            nest = GetComponent<TrayNest>();
            rice.SetActive(false);
        }

        public void AddRice(int grams)
        {
            riceGrams = grams;
            rice.SetActive(true);
        }

        public void Describe(InfoSheet sheet)
        {
            if (IsEmpty) return;
            sheet.AddRow(null, Loc.Get("bowl.rice"), $"{riceGrams * 2:N0}g");
        }
    }
}
