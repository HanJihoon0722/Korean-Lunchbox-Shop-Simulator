// 사각 도시락 용기. 밥이 든 주걱으로 담으면 하단 왼쪽 밥 칸에 밥이 차고, 반찬 낱개(샐러드, 김치 등)를 넣으면 그 반찬의 상단 칸이 찬다
using System;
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
        // 상단 반찬 칸 하나. 이 종류의 낱개를 넣으면 칸 모양이 켜진다.
        [Serializable]
        private class SideSlot
        {
            [Tooltip("이 칸에 넣을 수 있는 낱개 종류.")]
            public ItemData kind;
            [Tooltip("넣으면 켜지는 칸 모양. 원점이 용기 원점(바닥 가운데)이다.")]
            public GameObject shape;
            // 넣은 낱개. 숨겨 두고 칸 모양으로 대신 보인다.
            [NonSerialized] public Item item;
        }

        [Tooltip("상단 반찬 칸들(샐러드 칸, 김치 칸 등).")]
        [SerializeField] private SideSlot[] sides = new SideSlot[0];

        private TrayNest nest;
        // 담긴 밥(쌀 기준 g). 밥 무게는 두 배다.
        private int riceGrams;

        public bool IsEmpty => riceGrams <= 0 && Array.TrueForAll(sides, s => s.item == null);
        // 다른 용기가 위에 겹친 용기에는 담지 않는다.
        private bool Covered => nest != null && nest.HasUpper;
        public bool CanAddRice => riceGrams <= 0 && !Covered;

        private void Awake()
        {
            nest = GetComponent<TrayNest>();
            rice.SetActive(false);
            foreach (var side in sides)
                if (side.shape != null) side.shape.SetActive(false);
        }

        public void AddRice(int grams)
        {
            riceGrams = grams;
            rice.SetActive(true);
        }

        // 그 반찬의 칸이 비어 있을 때 낱개 하나만 받는다. 넣은 것은 다시 빼지 않는다.
        public bool CanReceive(Item item) => item.IsPiece && !Covered && EmptySlotFor(item) != null;

        public void Receive(Item item)
        {
            var side = EmptySlotFor(item);
            side.item = item;
            item.PutInto(transform, Vector3.zero);
            item.HideAll();
            side.shape.SetActive(true);
        }

        private SideSlot EmptySlotFor(Item item) =>
            Array.Find(sides, s => s.kind != null && s.kind == item.Data && s.item == null);

        public void Describe(InfoSheet sheet)
        {
            if (riceGrams > 0) sheet.AddRow(riceIcon, Loc.Get("bowl.rice"), $"{riceGrams * 2:N0}g");
            foreach (var side in sides)
                if (side.item != null) sheet.AddRow(side.item.Data.Icon, side.item.Data.DisplayName);
        }
    }
}
