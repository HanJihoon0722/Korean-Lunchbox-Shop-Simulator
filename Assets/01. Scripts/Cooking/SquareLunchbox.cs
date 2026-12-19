// 사각 도시락 용기. 밥이 든 주걱으로 담으면 하단 왼쪽 밥 칸에 밥이 차고, 반찬 낱개(샐러드, 김치 등)를 넣으면 그 반찬의 상단 칸이 차고, 튀김(돈까스, 가라아게)은 하단 오른쪽 메인 칸에 쌓인다. 담긴 것이 메뉴와 맞으면 뚜껑을 덮고, 뚜껑 위에 소스를 얹으면 테이프가 붙는다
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
        [Tooltip("메인 칸 바닥에 깔리는 튀김(반달 돈까스). 통째로 비스듬히 놓인다.")]
        [SerializeField] private ItemData cutletKind;
        [Tooltip("돈까스가 놓이는 자리(용기 기준). 메인 칸 바닥 가운데다.")]
        [SerializeField] private Vector3 cutletPosition;
        [Tooltip("돈까스를 비스듬히 놓는 방향(도, 용기 기준 y축).")]
        [SerializeField] private float cutletYaw;
        [Tooltip("메인 칸에 담긴 돈까스의 크기 배율. 비스듬히 놓아도 칸 안에 들어가게 줄인다.")]
        [SerializeField] private float cutletScale = 1f;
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

        [Header("뚜껑과 소스. 담긴 것이 메뉴 중 하나와 맞아야 뚜껑을 덮는다")]
        [Tooltip("이 용기로 만드는 메뉴. 밥이 있고, 메뉴의 재료(steps)와 담긴 반찬, 튀김이 같아야 뚜껑을 덮는다.")]
        [SerializeField] private MenuData[] menus = new MenuData[0];
        [SerializeField] private ItemData lidKind;
        [Tooltip("덮은 뚜껑 원점(치마 아래 끝)의 자리(용기 로컬 m).")]
        [SerializeField] private Vector3 lidPosition;
        [Tooltip("소스 원점(아래 가운데)의 자리(용기 로컬 m)와 돌리는 각도(도).")]
        [SerializeField] private Vector3 saucePosition;
        [SerializeField] private float sauceYaw;
        [Tooltip("소스를 얹으면 켜지는 투명 테이프. 원점이 용기 바닥이고, 용기 앞뒤 옆면 중간 높이에서 올라와 소스 긴 쪽을 따라 가로지른다. 돌리지 않는다.")]
        [SerializeField] private GameObject sauceTape;
        private Item lid;
        private Item sauce;
        private Item lunchboxItem;
        // 완성 메뉴의 온도. 뚜껑을 덮는 순간 가득 차고, 메뉴 재료 중 온도가 있는 것의 가장 긴 유지 시간 동안 그대로 있다가 그 재료 속도로 식는다.
        private bool menuHot;
        private float menuHold;
        private float menuCool;
        private float menuTimer;

        private TrayNest nest;
        // 담긴 밥(쌀 기준 g). 밥 무게는 두 배다.
        private int riceGrams;

        public bool IsEmpty => riceGrams <= 0 && cutlet == null && topping == null && lid == null && Array.TrueForAll(sides, s => s.item == null);
        // 뚜껑을 덮어 완성한 메뉴. 덮기 전에는 없다.
        public MenuData Menu { get; private set; }
        public bool HasSauce => sauce != null;
        // 완성 메뉴의 온도(0~1). 온도가 있는 재료가 없는 메뉴이거나 아직 뚜껑을 덮지 않았으면 0이다.
        public float MenuTemperature { get; private set; }
        // 다른 용기가 위에 겹친 용기에는 담지 않는다.
        private bool Covered => nest != null && nest.HasUpper;
        public bool CanAddRice => riceGrams <= 0 && !Covered && lid == null;

        private void Awake()
        {
            nest = GetComponent<TrayNest>();
            lunchboxItem = GetComponent<Item>();
            rice.SetActive(false);
            if (sauceTape != null) sauceTape.SetActive(false);
            foreach (var side in sides)
                if (side.shape != null) side.shape.SetActive(false);
        }

        public void AddRice(int grams)
        {
            riceGrams = grams;
            rice.SetActive(true);
        }

        // 그 반찬의 칸이 비어 있을 때 낱개 하나만 받는다. 메인 칸은 돈까스 하나와 가라아게 하나를 받는다. 넣은 것은 다시 빼지 않는다.
        // 뚜껑을 덮은 뒤에는 메뉴의 소스만 받는다.
        public bool CanReceive(Item item)
        {
            if (Covered) return false;
            if (lid != null) return item.IsPiece && sauce == null && Menu.Sauce != null && item.Data == Menu.Sauce;
            if (lidKind != null && item.Data == lidKind) return !(item.TryGetComponent<TrayNest>(out var stack) && stack.HasUpper) && FindMenu() != null;
            return item.IsPiece && (EmptySlotFor(item) != null || MainTakes(item));
        }

        private bool MainTakes(Item item) =>
            (cutletKind != null && item.Data == cutletKind && cutlet == null) || (toppingKind != null && item.Data == toppingKind && topping == null);

        public void Receive(Item item)
        {
            if (lid != null)
            {
                sauce = item;
                item.PutInto(transform, saucePosition);
                item.transform.localRotation = Quaternion.Euler(0f, sauceYaw, 0f);
                sauceTape.SetActive(true);
                return;
            }
            if (item.Data == lidKind)
            {
                lid = item;
                Menu = FindMenu();
                StartMenuTemperature();
                item.PutInto(transform, lidPosition);
                return;
            }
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

        // 돈까스는 통째로 비스듬히 바닥에 깔린다. 가라아게는 돈까스가 있으면 그 위에, 없으면 바닥에 놓이고, 나중에 돈까스가 들어오면 위로 올라간다.
        private void ReceiveMain(Item item)
        {
            if (item.Data == cutletKind)
            {
                cutlet = item;
                item.PutInto(transform, cutletPosition);
                item.transform.localRotation = Quaternion.Euler(0f, cutletYaw, 0f);
                item.transform.localScale = Vector3.one * cutletScale;
            }
            else topping = item;
            if (topping == null) return;
            topping.PutInto(transform, cutlet != null ? toppingOnCutlet : toppingAlone);
            topping.transform.localRotation = Quaternion.Euler(0f, toppingYaw, 0f);
            topping.transform.localScale = Vector3.one * toppingScale;
        }

        private SideSlot EmptySlotFor(Item item) =>
            Array.Find(sides, s => s.kind != null && s.kind == item.Data && s.item == null);

        // 밥이 있고, 담긴 반찬과 튀김이 재료 목록과 똑같은 메뉴. 밥은 메뉴 재료에 넣지 않는다.
        private MenuData FindMenu()
        {
            if (riceGrams <= 0) return null;
            var filled = new System.Collections.Generic.List<ItemData>();
            foreach (var side in sides)
                if (side.item != null) filled.Add(side.item.Data);
            if (cutlet != null) filled.Add(cutlet.Data);
            if (topping != null) filled.Add(topping.Data);
            foreach (var menu in menus)
            {
                if (menu == null || menu.Steps.Count != filled.Count) continue;
                var match = true;
                foreach (var step in menu.Steps)
                    if (!filled.Contains(step)) match = false;
                if (match) return menu;
            }
            return null;
        }

        // 재료 온도를 이어받지 않고 새로 가득 채운다. 유지 시간은 메뉴 재료(steps) 중 온도가 있는 것의 가장 긴 유지 시간이다.
        private void StartMenuTemperature()
        {
            menuHot = false;
            menuHold = 0f;
            foreach (var step in Menu.Steps)
            {
                if (step == null || !step.UsesTemperature || (menuHot && step.HoldSeconds <= menuHold)) continue;
                menuHot = true;
                menuHold = step.HoldSeconds;
                menuCool = step.CoolPerSecond;
            }
            MenuTemperature = menuHot ? 1f : 0f;
            menuTimer = 0f;
        }

        private void Update()
        {
            if (!menuHot || MenuTemperature <= 0f) return;
            if (lunchboxItem.KeepWarm)
            {
                menuTimer = 0f;
                return;
            }
            menuTimer += Time.deltaTime;
            if (menuTimer <= menuHold) return;
            MenuTemperature = Mathf.Max(0f, MenuTemperature - menuCool * Time.deltaTime);
        }

        public void Describe(InfoSheet sheet)
        {
            // 뚜껑을 덮으면 메뉴 이름으로 보인다.
            if (Menu != null) sheet.Title = Menu.DisplayName;
            if (riceGrams > 0) sheet.AddRow(riceIcon, Loc.Get("bowl.rice"), $"{riceGrams * 2:N0}g");
            if (cutlet != null) sheet.AddRow(cutlet.Data.Icon, cutlet.Data.DisplayName, Item.DonenessLabel(cutlet.Doneness));
            if (topping != null) sheet.AddRow(topping.Data.Icon, topping.Data.DisplayName, Item.DonenessLabel(topping.Doneness));
            // 기본 반찬은 칸마다 줄을 두면 패널이 길어져 "기본 반찬 3/4" 한 줄로 묶는다. 빈 칸은 용기를 보면 안다.
            Texture2D sideIcon = null;
            var filled = 0;
            foreach (var side in sides)
            {
                if (side.item == null) continue;
                if (filled == 0) sideIcon = side.item.Data.Icon;
                filled++;
            }
            if (filled > 0) sheet.AddRow(sideIcon, Loc.Get("lunchbox.sides"), $"{filled}/{sides.Length}");
            if (sauce != null) sheet.AddRow(sauce.Data.Icon, sauce.Data.DisplayName);
            if (menuHot) sheet.SetThermometer(MenuTemperature, false);
        }
    }
}
