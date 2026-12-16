// 사각 도시락 용기. 밥이 든 주걱으로 담으면 하단 왼쪽 밥 칸에 밥이 차고, 반찬 낱개(샐러드, 김치 등)를 넣으면 그 반찬의 상단 칸이 차고, 튀김(돈까스, 가라아게)은 하단 오른쪽 메인 칸에 쌓인다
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

        [Header("메인 칸(하단 오른쪽)")]
        [Tooltip("메인 칸 바닥에 깔리는 튀김(돈까스). 넣으면 낱개는 숨기고 썬 모양(cutletShape)으로 보인다.")]
        [SerializeField] private ItemData cutletKind;
        [Tooltip("돈까스를 넣으면 켜지는 썬 돈까스 모양. 원점이 용기 원점(바닥 가운데)이다.")]
        [SerializeField] private Renderer cutletShape;
        [Tooltip("썬 돈까스 모양의 익힘 단계별 재질. 덜 익음, 잘 익음, 탐 순서다.")]
        [SerializeField] private Material[] cutletMaterials = new Material[3];
        [Tooltip("돈까스 위에 하나 얹히는 튀김(가라아게). 낱개 모양 그대로 보인다.")]
        [SerializeField] private ItemData toppingKind;
        [Tooltip("돈까스가 있을 때 가라아게가 놓이는 자리(용기 기준). 돈까스 위 오른쪽 아래다.")]
        [SerializeField] private Vector3 toppingOnCutlet;
        [Tooltip("돈까스가 없을 때 가라아게가 놓이는 자리(용기 기준). 메인 칸 바닥이다.")]
        [SerializeField] private Vector3 toppingAlone;
        [Tooltip("가라아게를 놓을 때 돌리는 방향(도, 용기 기준 y축).")]
        [SerializeField] private float toppingYaw;
        [Tooltip("메인 칸에 담긴 가라아게의 크기 배율. 낱개가 칸보다 커서 돈까스를 다 가리지 않게 줄인다.")]
        [SerializeField] private float toppingScale = 1f;
        private Item cutlet;
        private Item topping;

        private TrayNest nest;
        // 담긴 밥(쌀 기준 g). 밥 무게는 두 배다.
        private int riceGrams;

        public bool IsEmpty => riceGrams <= 0 && cutlet == null && topping == null && Array.TrueForAll(sides, s => s.item == null);
        // 다른 용기가 위에 겹친 용기에는 담지 않는다.
        private bool Covered => nest != null && nest.HasUpper;
        public bool CanAddRice => riceGrams <= 0 && !Covered;

        private void Awake()
        {
            nest = GetComponent<TrayNest>();
            rice.SetActive(false);
            foreach (var side in sides)
                if (side.shape != null) side.shape.SetActive(false);
            if (cutletShape != null) cutletShape.gameObject.SetActive(false);
        }

        public void AddRice(int grams)
        {
            riceGrams = grams;
            rice.SetActive(true);
        }

        // 그 반찬의 칸이 비어 있을 때 낱개 하나만 받는다. 메인 칸은 돈까스 하나와 가라아게 하나를 받는다. 넣은 것은 다시 빼지 않는다.
        public bool CanReceive(Item item) => item.IsPiece && !Covered && (EmptySlotFor(item) != null || MainTakes(item));

        private bool MainTakes(Item item) =>
            (cutletKind != null && item.Data == cutletKind && cutlet == null) || (toppingKind != null && item.Data == toppingKind && topping == null);

        public void Receive(Item item)
        {
            if (MainTakes(item))
            {
                ReceiveMain(item);
                return;
            }
            var side = EmptySlotFor(item);
            side.item = item;
            item.PutInto(transform, Vector3.zero);
            item.HideAll();
            side.shape.SetActive(true);
        }

        // 돈까스는 넣는 순간 썬 모양으로 바뀌어 바닥에 깔린다. 가라아게는 돈까스가 있으면 그 위에, 없으면 바닥에 놓이고, 나중에 돈까스가 들어오면 위로 올라간다.
        private void ReceiveMain(Item item)
        {
            if (item.Data == cutletKind)
            {
                cutlet = item;
                item.PutInto(transform, Vector3.zero);
                item.HideAll();
                var stage = (int)item.Doneness;
                if (stage >= 0 && stage < cutletMaterials.Length && cutletMaterials[stage] != null) cutletShape.sharedMaterial = cutletMaterials[stage];
                cutletShape.gameObject.SetActive(true);
            }
            else topping = item;
            if (topping == null) return;
            topping.PutInto(transform, cutlet != null ? toppingOnCutlet : toppingAlone);
            topping.transform.localRotation = Quaternion.Euler(0f, toppingYaw, 0f);
            topping.transform.localScale = Vector3.one * toppingScale;
        }

        private SideSlot EmptySlotFor(Item item) =>
            Array.Find(sides, s => s.kind != null && s.kind == item.Data && s.item == null);

        public void Describe(InfoSheet sheet)
        {
            if (riceGrams > 0) sheet.AddRow(riceIcon, Loc.Get("bowl.rice"), $"{riceGrams * 2:N0}g");
            if (cutlet != null) sheet.AddRow(cutlet.Data.Icon, cutlet.Data.DisplayName, Item.DonenessLabel(cutlet.Doneness));
            if (topping != null) sheet.AddRow(topping.Data.Icon, topping.Data.DisplayName, Item.DonenessLabel(topping.Doneness));
            foreach (var side in sides)
                if (side.item != null) sheet.AddRow(side.item.Data.Icon, side.item.Data.DisplayName);
        }
    }
}
