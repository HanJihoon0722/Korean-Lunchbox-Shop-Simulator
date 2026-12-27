// 일회용 보울. 주걱으로 밥을 담거나 보울을 들고 밥솥에 대어 바로 담고, 밥이 있으면 썬 치킨(이나 튀긴 햄)과 계란지단을 순서 없이 하나씩 얹는다. 지단은 밥 윗면을 덮는 층으로 보인다. 담긴 것이 메뉴와 맞을 때만 뚜껑을 덮고, 덮으면 그 메뉴가 되며 뚜껑 위에 소스를 얹으면 테이프로 붙인다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class RiceBowl : MonoBehaviour, IItemReceiver
    {
        [Tooltip("밥을 담으면 켜지는 밥 모양. 원점이 보울 바닥이다.")]
        [SerializeField] private GameObject rice;
        [Tooltip("설명 패널 밥 줄의 아이콘.")]
        [SerializeField] private Texture2D riceIcon;
        [SerializeField] private ItemData chickenKind;
        [Tooltip("썬 치킨 대신 얹는 튀긴 햄(햄마요). 치킨과 햄은 하나만 얹는다.")]
        [SerializeField] private ItemData hamKind;
        [Tooltip("햄 한 조각의 밑면 높이(보울 로컬 m. 지단이 있으면 jidanLift만큼 더 올라간다)와 기울기(도), 원래 크기에 대한 배율. 썰지 않고 통째로 한 장을 얹는다.")]
        [SerializeField] private float hamBaseY = 0.043f;
        [SerializeField] private float hamTilt = 6f;
        [SerializeField] private float hamScale = 1f;
        [Tooltip("썬 치킨 대신 얹는 제육볶음(제육덮밥)과 보울에 얹었을 때의 모양. 원점이 보울 바닥이고, 지단이 있으면 jidanLift만큼 더 올라간다.")]
        [SerializeField] private ItemData jeyukKind;
        [SerializeField] private Mesh jeyukMesh;
        [SerializeField] private float jeyukBaseY = 0.043f;
        [SerializeField] private float jeyukScale = 1f;
        [SerializeField] private ItemData jidanKind;
        [Header("썬 치킨. 물건 대신 낱개 조각을 가운데를 둘러 비스듬히 눕혀 원을 그린다")]
        [Tooltip("원 가운데(보울 로컬 m). y는 쓰지 않는다.")]
        [SerializeField] private Vector3 chickenPosition;
        [Tooltip("가운데 조각 메시와 양 끝 조각 메시. 7조각 중 2개가 끝 조각이다.")]
        [SerializeField] private Mesh[] chickenPieceMeshes;
        [SerializeField] private Mesh[] chickenEndMeshes;
        [SerializeField] private int chickenPieces = 7;
        [Tooltip("조각 크기 배율. 원이 보울 벽 안에 들어오게 줄인다.")]
        [SerializeField] private float chickenScale = 0.85f;
        [Tooltip("조각 가운데가 놓이는 원 반지름(m)의 최소, 최대.")]
        [SerializeField] private Vector2 chickenRadius = new Vector2(0.025f, 0.027f);
        [Tooltip("조각 긴 쪽이 가운데 방향에서 돌아간 각도(도)의 최소, 최대. 클수록 바람개비처럼 원을 따라 눕는다.")]
        [SerializeField] private Vector2 chickenSkew = new Vector2(25f, 35f);
        [Tooltip("안쪽 끝이 들리는 기울기(도)의 최소, 최대. 0이면 납작하게 눕는다.")]
        [SerializeField] private Vector2 chickenTilt = new Vector2(2f, 6f);
        [Tooltip("긴 축을 따라 옆으로 기우는 각도(도)의 최소, 최대. 한쪽 옆이 옆 조각 위에 얹히게 같은 방향으로 기운다.")]
        [SerializeField] private Vector2 chickenRoll = new Vector2(6f, 12f);
        [Tooltip("조각이 놓이는 바닥 높이(보울 로컬 m). 밥 면 높이다.")]
        [SerializeField] private float chickenBaseY = 0.04f;
        [Tooltip("조각마다 차례로 더 올리는 높이(m). 뒤 조각이 앞 조각 위에 겹친다.")]
        [SerializeField] private float chickenStack = 0.0008f;
        [Header("계란지단. 물건은 숨기고 밥 윗면을 벽까지 덮는 지단 층을 켠다")]
        [Tooltip("지단을 얹으면 켜지는 지단 층. 원점이 보울 바닥이다.")]
        [SerializeField] private GameObject jidanLayer;
        [Tooltip("지단 층이 있으면 치킨을 이만큼(m) 더 올린다.")]
        [SerializeField] private float jidanLift = 0.003f;
        [Header("뚜껑과 소스. 담긴 것이 메뉴 중 하나와 맞아야 뚜껑을 덮는다")]
        [Tooltip("이 보울로 만드는 메뉴. 메뉴의 재료(steps)와 담긴 것이 같아야 뚜껑을 덮는다.")]
        [SerializeField] private MenuData[] menus = new MenuData[0];
        [SerializeField] private ItemData lidKind;
        [Tooltip("덮은 뚜껑 원점(테두리 아래 끝)의 자리(보울 로컬 m).")]
        [SerializeField] private Vector3 lidPosition = new Vector3(0f, 0.0598f, 0f);
        [Tooltip("소스 원점(아래 가운데)의 자리(보울 로컬 m)와 돌리는 각도(도).")]
        [SerializeField] private Vector3 saucePosition = new Vector3(0f, 0.0843f, 0f);
        [SerializeField] private float sauceYaw = 8f;
        [Tooltip("소스를 얹으면 켜지는 투명 테이프. 원점이 보울 바닥이고, 보울 옆면 중간 높이에서 올라와 소스 긴 쪽을 따라 가로지른다. 소스와 같은 각도로 돌린다.")]
        [SerializeField] private GameObject sauceTape;
        [Tooltip("소스가 없는 메뉴(제육덮밥)의 뚜껑을 덮으면 켜지는 투명 테이프. 뚜껑 윗면에 붙는다.")]
        [SerializeField] private GameObject lidTape;

        [Tooltip("보울을 들고 밥솥(내솥)에 대면 바로 담기는 양(쌀 기준 g). 밥은 두 배라 100이면 밥 200g이다.")]
        [SerializeField] private int scoopGrams = 100;

        [Tooltip("씬 시작 때 미리 담아 둘 밥(쌀 기준 g). 0이면 빈 보울이다. 완성 메뉴를 미리 놓아 둘 때 쓴다.")]
        [SerializeField] private int startRiceGrams;
        [Tooltip("씬 시작 때 이 순서대로 얹는 것(썬 치킨, 계란지단, 뚜껑, 소스). 밥이 있어야 얹는다.")]
        [SerializeField] private Item[] startItems = new Item[0];

        private TrayNest nest;
        private Item bowlItem;
        // 완성 메뉴의 온도. 뚜껑을 덮는 순간 가득 차고, 메뉴 재료 중 온도가 있는 것의 가장 긴 유지 시간 동안 그대로 있다가 그 재료 속도로 식는다.
        private bool menuHot;
        private float menuHold;
        private float menuCool;
        private float menuTimer;
        // 얹은 고기(썬 치킨이나 튀긴 햄, 제육볶음).
        private Item chicken;
        private Item jidan;
        private Item lid;
        private Item sauce;
        // 담긴 밥(쌀 기준 g). 밥 무게는 두 배다.
        private int riceGrams;
        // 보울마다 조각 모양이 다르도록 정한 씨앗. 다시 놓아도 같은 모양이다.
        private int seed;
        private readonly List<MeshRenderer> chickenShown = new List<MeshRenderer>();

        public bool IsEmpty => riceGrams <= 0 && chicken == null && jidan == null && lid == null;
        public bool HasRice => riceGrams > 0;
        public bool HasChicken => chicken != null;
        public bool HasJidan => jidan != null;
        // 뚜껑을 덮어 완성한 메뉴. 덮기 전에는 없다.
        public MenuData Menu { get; private set; }
        public bool HasSauce => sauce != null;
        // 완성 메뉴의 온도(0~1). 온도가 있는 재료가 없는 메뉴이거나 아직 뚜껑을 덮지 않았으면 0이다.
        public float MenuTemperature { get; private set; }
        // 완성 메뉴가 체온계를 가지는지(메뉴 재료 중 온도가 있는 것이 있는지).
        public bool HasMenuTemperature => menuHot;
        // 다른 보울이 위에 겹친 보울에는 담지 않는다.
        public bool CanAddRice => riceGrams <= 0 && (nest == null || !nest.HasUpper);

        private void Awake()
        {
            nest = GetComponent<TrayNest>();
            bowlItem = GetComponent<Item>();
            seed = Random.Range(0, int.MaxValue - 1);
            rice.SetActive(false);
            jidanLayer.SetActive(false);
            sauceTape.SetActive(false);
            lidTape.SetActive(false);
        }

        private void Start()
        {
            if (startRiceGrams <= 0) return;
            AddRice(startRiceGrams);
            foreach (var item in startItems)
                if (item != null && CanReceive(item)) Receive(item);
        }

        // 이 보울에 얹는 재료나 소스인지. 지금 얹을 수 있는지는 보지 않는다.
        public bool Uses(ItemData kind) => kind == chickenKind || kind == jidanKind || (hamKind != null && kind == hamKind) || (jeyukKind != null && kind == jeyukKind) || System.Array.Exists(menus, m => m != null && m.Sauce == kind);

        public bool CanScoopFrom(RicePot pot) => CanAddRice && pot.Cooked && pot.Grams > 0;

        // 들고 있는 보울로 내솥에서 밥을 바로 한 번 담는다.
        public void ScoopFrom(RicePot pot) => AddRice(pot.TakeCooked(scoopGrams));

        public void AddRice(int grams)
        {
            riceGrams = grams;
            rice.SetActive(true);
        }

        // 뚜껑을 덮기 전에는 재료를, 덮은 뒤에는 메뉴의 소스만 받는다. 한 번 얹은 것은 다시 빼지 않는다.
        public bool CanReceive(Item item)
        {
            if (riceGrams <= 0) return false;
            if (lid != null) return item.IsPiece && sauce == null && Menu.Sauce != null && item.Data == Menu.Sauce;
            if (item.Data == lidKind) return !(item.TryGetComponent<TrayNest>(out var stack) && stack.HasUpper) && FindMenu() != null;
            if (!item.IsPiece) return false;
            if (item.Data == jidanKind) return jidan == null;
            if (chicken != null) return false;
            // 다 식은 제육은 워머에서 데워야 얹는다.
            if (jeyukKind != null && item.Data == jeyukKind) return item.Temperature > 0f;
            // 햄은 슬라이서를 거치지 않으므로 잘 튀겨졌는지 여기서 본다.
            return item.Data == chickenKind || (hamKind != null && item.Data == hamKind && item.Doneness == Doneness.Good && !item.Frozen);
        }

        public void Receive(Item item)
        {
            if (lid != null)
            {
                sauce = item;
                item.PutInto(transform, saucePosition);
                item.transform.localRotation = Quaternion.Euler(0f, sauceYaw, 0f);
                // 소스가 떨어지지 않게 테이프로 붙인다.
                sauceTape.transform.localRotation = Quaternion.Euler(0f, sauceYaw, 0f);
                sauceTape.SetActive(true);
                return;
            }
            if (item.Data == lidKind)
            {
                lid = item;
                Menu = FindMenu();
                StartMenuTemperature();
                item.PutInto(transform, lidPosition);
                // 소스가 없는 메뉴는 뚜껑을 덮으면 완성이라 바로 테이프로 붙인다.
                if (Menu.Sauce == null) lidTape.SetActive(true);
                return;
            }
            if (item.Data != jidanKind) chicken = item;
            else
            {
                jidan = item;
                jidanLayer.SetActive(true);
            }
            item.PutInto(transform, chickenPosition);
            item.HideAll();
            // 지단 층이 생기면 치킨이 그 위로 올라가므로 무엇을 얹든 다시 놓는다.
            ShowChicken();
        }

        // 담긴 재료(썬 치킨, 계란지단)가 재료 목록과 똑같은 메뉴. 밥은 늘 담겨 있으므로 따로 보지 않는다.
        private MenuData FindMenu()
        {
            foreach (var menu in menus)
            {
                if (menu == null) continue;
                var steps = menu.Steps;
                var count = (chicken != null ? 1 : 0) + (jidan != null ? 1 : 0);
                if (steps.Count != count) continue;
                var match = true;
                foreach (var step in steps)
                    if (!(chicken != null && step == chicken.Data) && !(jidan != null && step == jidan.Data)) match = false;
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
            if (!menuHot || MenuTemperature <= 0f || Item.CoolingPaused) return;
            if (bowlItem.KeepWarm)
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
            if (IsEmpty) return;
            // 뚜껑을 덮으면 메뉴 이름으로 보인다.
            if (Menu != null) sheet.Title = Menu.DisplayName;
            sheet.AddRow(riceIcon, Loc.Get("bowl.rice"), $"{riceGrams * 2:N0}g");
            if (jidan != null) sheet.AddRow(jidan.Data.Icon, jidan.Data.DisplayName);
            if (chicken != null) sheet.AddRow(chicken.Data.Icon, chicken.Data.DisplayName);
            if (sauce != null) sheet.AddRow(sauce.Data.Icon, sauce.Data.DisplayName);
            if (menuHot) sheet.SetThermometer(MenuTemperature, false);
            // 뚜껑을 덮기 전에는 얹은 치킨의 온도를 보인다.
            else if (lid == null && chicken != null && chicken.Data.UsesTemperature) sheet.SetThermometer(chicken.Temperature, chicken.Frozen);
        }

        // 조각마다 가운데를 둘러싼 원에 놓고, 긴 쪽을 원을 따라 비스듬히 눕힌다. 한쪽 옆을 들어 옆 조각과 기와처럼 겹친다.
        private void ShowChicken()
        {
            foreach (var shown in chickenShown) Destroy(shown.gameObject);
            chickenShown.Clear();
            if (chicken == null) return;
            var rng = new System.Random(seed);
            if (chicken.Data == hamKind)
            {
                var hamY = hamBaseY + (jidan != null ? jidanLift : 0f);
                AddTopping("햄", chicken.Data.Mesh, chicken.GetComponentInChildren<MeshRenderer>(true).sharedMaterials,
                    new Vector3(chickenPosition.x, hamY, chickenPosition.z), Quaternion.Euler(hamTilt, Next(rng, 0f, 360f), 0f), hamScale);
                return;
            }
            if (chicken.Data == jeyukKind)
            {
                var jeyukY = jeyukBaseY + (jidan != null ? jidanLift : 0f);
                AddTopping("제육", jeyukMesh != null ? jeyukMesh : chicken.Data.Mesh, chicken.GetComponentInChildren<MeshRenderer>(true).sharedMaterials,
                    new Vector3(chickenPosition.x, jeyukY, chickenPosition.z), Quaternion.Euler(0f, Next(rng, 0f, 360f), 0f), jeyukScale);
                return;
            }
            var start = Next(rng, 0f, 360f);
            var baseY = chickenBaseY + (jidan != null ? jidanLift : 0f);
            var mats = chicken.GetComponentInChildren<MeshRenderer>(true).sharedMaterials;
            for (var i = 0; i < chickenPieces; i++)
            {
                var isEnd = (i == 0 || i == chickenPieces - 1) && chickenEndMeshes.Length > 0;
                var meshes = isEnd ? chickenEndMeshes : chickenPieceMeshes;
                var mesh = meshes[rng.Next(meshes.Length)];
                var yaw = start + i * 360f / chickenPieces + Next(rng, -8f, 8f);
                var tilt = Next(rng, chickenTilt.x, chickenTilt.y) * Mathf.Deg2Rad;
                var roll = Next(rng, chickenRoll.x, chickenRoll.y);
                var outward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                // 조각의 긴 축(로컬 X)은 가운데 쪽에서 비껴 돌고 안쪽 끝이 조금 들린다. 단면(로컬 Y)은 위를 본다.
                var inward = Quaternion.Euler(0f, Next(rng, chickenSkew.x, chickenSkew.y), 0f) * -outward;
                var axis = inward * Mathf.Cos(tilt) + Vector3.up * Mathf.Sin(tilt);
                var side = Vector3.Cross(Vector3.up, inward).normalized;
                var normal = Quaternion.AngleAxis(roll, axis) * Vector3.Cross(axis, side);
                // 끝 조각은 단면이 아래(-Y)에만 있으므로 뒤집어 단면이 위를 보게 한다.
                if (isEnd) normal = -normal;
                var rotation = Quaternion.LookRotation(Vector3.Cross(axis, normal), normal);
                var ext = mesh.bounds.extents * chickenScale;
                // 조각 원점은 단면 아래쪽이다. 뒤집은 끝 조각은 두께만큼 아래로 내려가므로 그만큼 올린다.
                var lift = ext.x * Mathf.Sin(tilt) + ext.z * Mathf.Sin(roll * Mathf.Deg2Rad) + (isEnd ? ext.y * 2f : 0f) + i * chickenStack;
                var center = new Vector3(chickenPosition.x, baseY + lift, chickenPosition.z)
                    + outward * Next(rng, chickenRadius.x, chickenRadius.y);
                AddTopping("치킨 조각", mesh, mats, center, rotation, chickenScale);
            }
        }

        private void AddTopping(string label, Mesh mesh, Material[] mats, Vector3 position, Quaternion rotation, float scale)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            go.transform.SetLocalPositionAndRotation(position, rotation);
            go.transform.localScale = Vector3.one * scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = mats;
            chickenShown.Add(r);
        }

        // 보울에 든 채 식어 얼어붙으면 치킨 조각도 서리빛으로 바꾼다.
        private void LateUpdate()
        {
            if (chicken == null || chickenShown.Count == 0) return;
            var mats = chicken.GetComponentInChildren<MeshRenderer>(true).sharedMaterials;
            if (mats.Length == 0 || chickenShown[0].sharedMaterial == mats[0]) return;
            foreach (var r in chickenShown) r.sharedMaterials = mats;
        }

        private static float Next(System.Random rng, float min, float max) => Mathf.Lerp(min, max, (float)rng.NextDouble());
    }
}
