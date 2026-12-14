// 사각 도시락 용기. 밥이 든 주걱으로 담으면 하단 왼쪽 밥 칸에 밥이 차고, 샐러드 낱개를 넣으면 상단 오른쪽 샐러드 칸이 찬다
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class SquareLunchbox : MonoBehaviour, IItemReceiver
    {
        [Tooltip("밥을 담으면 켜지는 밥 칸의 밥 모양. 원점이 용기 원점(바닥 가운데)이다.")]
        [SerializeField] private GameObject rice;
        [Tooltip("설명 패널 밥 줄의 아이콘.")]
        [SerializeField] private Texture2D riceIcon;
        [Tooltip("샐러드 칸에 넣을 수 있는 낱개 종류.")]
        [SerializeField] private ItemData saladKind;
        [Tooltip("샐러드를 넣으면 켜지는 샐러드 칸의 샐러드 모양.")]
        [SerializeField] private GameObject salad;

        private TrayNest nest;
        // 담긴 밥(쌀 기준 g). 밥 무게는 두 배다.
        private int riceGrams;
        // 샐러드 칸에 넣은 낱개. 숨겨 두고 칸 모양으로 대신 보인다.
        private Item saladItem;

        public bool IsEmpty => riceGrams <= 0 && saladItem == null;
        // 다른 용기가 위에 겹친 용기에는 담지 않는다.
        private bool Covered => nest != null && nest.HasUpper;
        public bool CanAddRice => riceGrams <= 0 && !Covered;

        private void Awake()
        {
            nest = GetComponent<TrayNest>();
            rice.SetActive(false);
            if (salad != null) salad.SetActive(false);
        }

        public void AddRice(int grams)
        {
            riceGrams = grams;
            rice.SetActive(true);
        }

        // 샐러드 칸이 비어 있을 때 샐러드 낱개 하나만 받는다. 넣은 것은 다시 빼지 않는다.
        public bool CanReceive(Item item) =>
            saladKind != null && item.IsPiece && item.Data == saladKind && saladItem == null && !Covered;

        public void Receive(Item item)
        {
            saladItem = item;
            item.PutInto(transform, Vector3.zero);
            item.HideAll();
            salad.SetActive(true);
        }

        public void Describe(InfoSheet sheet)
        {
            if (riceGrams > 0) sheet.AddRow(riceIcon, Loc.Get("bowl.rice"), $"{riceGrams * 2:N0}g");
            if (saladItem != null) sheet.AddRow(saladItem.Data.Icon, saladItem.Data.DisplayName);
        }
    }
}
