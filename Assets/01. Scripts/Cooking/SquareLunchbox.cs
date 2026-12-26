// 사각 도시락 용기. 밥이 든 주걱으로 담으면 하단 왼쪽 밥 칸에 밥이 차고, 반찬 낱개(샐러드, 김치 등)를 넣으면 그 반찬의 상단 칸이 차고, 튀김(돈까스, 함박, 가라아게)은 하단 오른쪽 메인 칸의 정해진 자리에 놓인다. 담긴 것이 메뉴와 맞으면 뚜껑을 덮고, 뚜껑 위에 소스를 얹으면 테이프가 붙는다. 뚜껑을 덮기 전에는 가장 식은 튀김의 온도를 보이고, 그 튀김이 얼면 다른 튀김도 모두 언다
using System;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Placement;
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

        // 메인 칸(하단 오른쪽)의 자리 하나. 이 종류의 튀김을 넣으면 정해진 자리에 정해진 기울기로 놓인다.
        [Serializable]
        private class MainSlot
        {
            [Tooltip("이 자리에 넣을 수 있는 튀김 종류.")]
            public ItemData kind;
            [Tooltip("놓이는 자리(용기 기준 m).")]
            public Vector3 position;
            [Tooltip("놓이는 방향(도, 용기 기준). x를 돌리면 칸 벽에 기대어 세운 것처럼 기운다.")]
            public Vector3 rotation;
            [Tooltip("메인 칸에 담긴 튀김의 크기 배율. 칸보다 커서 줄여 보인다.")]
            public float scale = 1f;
            [Tooltip("놓인 튀김의 꼭대기 높이(용기 기준 m). 용기 테두리보다 높으면 위에 올린 도시락이 이 높이에 얹힌다.")]
            public float top;
            [NonSerialized] public Item item;
        }

        [Header("메인 칸(하단 오른쪽)")]
        [Tooltip("메인 칸의 자리들. 넣는 순서와 상관없이 종류마다 자리가 정해져 있다(돈까스와 함박은 대각선으로 세우고, 남은 자리에 가라아게).")]
        [SerializeField] private MainSlot[] mains = new MainSlot[0];

        [Header("뚜껑과 소스. 담긴 것이 메뉴 중 하나와 맞아야 뚜껑을 덮는다")]
        [Tooltip("이 용기로 만드는 메뉴. 밥이 있고, 메뉴의 재료(steps)와 담긴 반찬, 튀김이 같아야 뚜껑을 덮는다.")]
        [SerializeField] private MenuData[] menus = new MenuData[0];
        [SerializeField] private ItemData lidKind;
        [Tooltip("덮은 뚜껑 원점(치마 아래 끝)의 자리(용기 로컬 m).")]
        [SerializeField] private Vector3 lidPosition;
        [Tooltip("소스 원점(아래 가운데)의 자리(용기 로컬 m)와 돌리는 각도(도).")]
        [SerializeField] private Vector3 saucePosition;
        [SerializeField] private float sauceYaw;
        [Tooltip("소스와 테이프의 꼭대기 높이(용기 기준 m).")]
        [SerializeField] private float sauceTop;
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
        private StackTop stackTop;
        private BoxCollider box;
        // 담긴 밥(쌀 기준 g). 밥 무게는 두 배다.
        private int riceGrams;

        public bool IsEmpty => riceGrams <= 0 && lid == null && Array.TrueForAll(sides, s => s.item == null) && Array.TrueForAll(mains, m => m.item == null);
        // 밥이나 튀김이 담겼는지. 이런 도시락은 냉장고에 넣어도 다음 날 남지 않는다.
        public bool HasCooked => riceGrams > 0 || Array.Exists(mains, m => m.item != null);
        // 이 도시락에 담는 반찬이나 튀김, 소스인지. 지금 담을 수 있는지는 보지 않는다.
        public bool Uses(ItemData kind) => Array.Exists(sides, s => s.kind == kind) || Array.Exists(mains, m => m.kind == kind) || Array.Exists(menus, m => m != null && m.Sauce == kind);
        // 뚜껑을 덮어 완성한 메뉴. 덮기 전에는 없다.
        public MenuData Menu { get; private set; }
        public bool HasSauce => sauce != null;
        // 완성 메뉴의 온도(0~1). 온도가 있는 재료가 없는 메뉴이거나 아직 뚜껑을 덮지 않았으면 0이다.
        public float MenuTemperature { get; private set; }
        public bool HasMenuTemperature => menuHot;
        // 위에 다른 도시락이 얹혀 있는지.
        public bool Loaded => stackTop.Loaded;
        // 담긴 반찬의 종류. 저장할 때 읽는다(밥이나 튀김이 든 도시락은 다음 날 남지 않는다).
        public System.Collections.Generic.List<ItemData> SideKinds
        {
            get
            {
                var kinds = new System.Collections.Generic.List<ItemData>();
                foreach (var side in sides)
                    if (side.item != null) kinds.Add(side.item.Data);
                return kinds;
            }
        }
        // 다른 용기가 위에 겹치거나 얹힌 용기에는 담지 않는다.
        private bool Covered => (nest != null && nest.HasUpper) || Loaded;
        public bool CanAddRice => riceGrams <= 0 && !Covered && lid == null;

        private void Awake()
        {
            nest = GetComponent<TrayNest>();
            stackTop = GetComponent<StackTop>();
            box = GetComponent<BoxCollider>();
            lunchboxItem = GetComponent<Item>();
            rice.SetActive(false);
            if (sauceTape != null) sauceTape.SetActive(false);
            foreach (var side in sides)
                if (side.shape != null) side.shape.SetActive(false);
        }

        // 충돌 상자를 튀어나온 튀김, 뚜껑, 소스의 꼭대기까지 늘린다. 위에 올린 도시락이 파고들지 않고 그 위에 얹힌다.
        private void FitTop(float top)
        {
            var bounds = lunchboxItem.LocalBox;
            if (top <= bounds.max.y) return;
            bounds.max = new Vector3(bounds.max.x, top, bounds.max.z);
            box.center = bounds.center;
            box.size = bounds.size;
        }

        // 이 도시락이 사라지기 직전에, 위에 얹힌 것을 이 높이만큼 내린다.
        public void LowerRiders()
        {
            if (box.enabled) stackTop.LowerRiders(lunchboxItem.LocalBox.max.y);
        }

        public void AddRice(int grams)
        {
            riceGrams = grams;
            rice.SetActive(true);
        }

        // 그 반찬의 칸이 비어 있을 때 낱개 하나만 받는다. 메인 칸은 자리마다 그 종류의 튀김 하나를 받는다. 넣은 것은 다시 빼지 않는다.
        // 뚜껑을 덮은 뒤에는 메뉴의 소스만 받는다.
        public bool CanReceive(Item item)
        {
            if (Covered) return false;
            if (lid != null) return item.IsPiece && sauce == null && Menu.Sauce != null && item.Data == Menu.Sauce;
            if (lidKind != null && item.Data == lidKind) return !(item.TryGetComponent<TrayNest>(out var stack) && stack.HasUpper) && FindMenu() != null && (Coldest() == null || !Coldest().Frozen);
            return item.IsPiece && (EmptySlotFor(item) != null || EmptyMainFor(item) != null);
        }

        private MainSlot EmptyMainFor(Item item) =>
            Array.Find(mains, m => m.kind != null && m.kind == item.Data && m.item == null);

        public void Receive(Item item)
        {
            if (lid != null)
            {
                sauce = item;
                item.PutInto(transform, saucePosition);
                item.transform.localRotation = Quaternion.Euler(0f, sauceYaw, 0f);
                sauceTape.SetActive(true);
                FitTop(sauceTop);
                return;
            }
            if (item.Data == lidKind)
            {
                lid = item;
                Menu = FindMenu();
                StartMenuTemperature();
                item.PutInto(transform, lidPosition);
                FitTop(lidPosition.y + item.LocalBox.max.y);
                return;
            }
            var main = EmptyMainFor(item);
            if (main != null)
            {
                main.item = item;
                item.PutInto(transform, main.position);
                item.transform.localRotation = Quaternion.Euler(main.rotation);
                item.transform.localScale = Vector3.one * main.scale;
                FitTop(main.top);
                return;
            }
            var side = EmptySlotFor(item);
            side.item = item;
            item.PutInto(transform, Vector3.zero);
            item.HideAll();
            side.shape.SetActive(true);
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
            foreach (var main in mains)
                if (main.item != null) filled.Add(main.item.Data);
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

        // 메인 칸 튀김 중 온도가 있는 것에서 가장 식은 것. 없으면 null이다.
        private Item Coldest()
        {
            Item coldest = null;
            foreach (var main in mains)
                if (main.item != null && main.item.Data.UsesTemperature && (coldest == null || main.item.Temperature < coldest.Temperature))
                    coldest = main.item;
            return coldest;
        }

        // 뚜껑을 덮기 전 가장 식은 튀김의 온도를 이어받는다. 이미 식기 시작했으면 유지 시간 없이 바로 메뉴 속도로 식는다.
        // 유지 시간과 식는 속도는 메뉴 재료(steps) 중 온도가 있는 것의 가장 긴 유지 시간을 쓴다.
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
            var coldest = Coldest();
            MenuTemperature = !menuHot ? 0f : coldest != null ? coldest.Temperature : 1f;
            menuTimer = menuHot && MenuTemperature < 1f ? menuHold : 0f;
        }

        private void Update()
        {
            // 덮기 전에는 가장 식은 튀김이 얼면 나머지도 모두 언다(도시락 전체가 망한다).
            if (lid == null)
            {
                var coldest = Coldest();
                if (coldest != null && coldest.Frozen)
                    foreach (var main in mains)
                        if (main.item != null && main.item.Data.UsesTemperature) main.item.Freeze();
                return;
            }
            if (!menuHot || MenuTemperature <= 0f || Item.CoolingPaused) return;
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
            foreach (var main in mains)
                if (main.item != null) sheet.AddRow(main.item.Data.Icon, main.item.Data.DisplayName, Item.DonenessLabel(main.item.Doneness));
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
            else if (lid == null && Coldest() is Item coldest) sheet.SetThermometer(coldest.Temperature, coldest.Frozen);
        }
    }
}
