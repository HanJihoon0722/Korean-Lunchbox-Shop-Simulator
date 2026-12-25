// 포장 비닐봉투. 완성 음식(보울, 사각 도시락)을 담고 음식이 들면 부푼 모델로, 비면 바닥에 깔린 모델로 바뀐다. 음식이 든 봉투에는 배달 영수증을 플레이어 쪽 면 위쪽에 붙이고 다시 뗄 수 있다. 들거나 내려놓을 때마다 플레이어 쪽 면으로 옮긴다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class TakeoutBag : MonoBehaviour, IItemReceiver, IPieceSource
    {
        [Tooltip("담을 수 있는 음식 부피. 메뉴가 정해진 보울 하나가 1이다.")]
        [SerializeField] private int volumeCapacity = 3;
        [Tooltip("비었을 때 보이는 모델. 바닥에 납작하게 깔린 봉투다. 음식이 들면 데이터 모델(부푼 봉투)로 바꾼다.")]
        [SerializeField] private Mesh emptyMesh;
        [Tooltip("충돌 상자의 가장 작은 높이(m). 바닥에 깔린 빈 봉투는 아주 얇아서 이만큼은 두어야 조준된다.")]
        [SerializeField] private float minBoxHeight = 0.02f;
        [Tooltip("배달 영수증 가운데 높이(봉투 바닥 기준 m). 붙일 때 플레이어와 가장 가까운 봉투 면의 이 높이 겉면에 붙는다.")]
        [SerializeField] private float receiptHeight = 0.195f;
        [Tooltip("영수증이 세로에서 봉투 안쪽으로 눕는 각도(도). 위가 봉투 쪽으로 기울어 내려다보면 잘 보인다.")]
        [SerializeField] private float receiptTilt = 15f;
        [Tooltip("겉면에서 영수증을 띄우는 거리(m).")]
        [SerializeField] private float receiptGap = 0.002f;
        [Tooltip("봉투가 비어 떨어진 영수증을 봉투 옆면에서 띄우는 거리(m).")]
        [SerializeField] private float receiptDropGap = 0.03f;

        private readonly List<Item> foods = new List<Item>();
        // 담을 때 켜져 있던 렌더러. 꺼낼 때 이것만 다시 켜서 보울 안에 숨긴 낱개는 숨긴 채 둔다.
        private readonly Dictionary<Item, List<Renderer>> shown = new Dictionary<Item, List<Renderer>>();

        private Item item;
        private bool wasInHand;
        private MeshFilter filter;
        private BoxCollider box;
        // 음식이 든 봉투 모델. Item이 입힌 데이터 모델이다.
        private Mesh fullMesh;

        public bool IsEmpty => foods.Count == 0;
        // 붙인 배달 영수증. 맨손으로 영수증을 보고 왼쪽 클릭하면 뗀다.
        public DeliveryReceipt Receipt { get; private set; }
        // 켜져 있으면 담긴 음식이 식지 않는다. 배달 칸 상판에 올라가 있는 동안 켜서 그때 온도를 그대로 둔다.
        public bool KeepFoodsWarm
        {
            get => keepFoodsWarm;
            set
            {
                keepFoodsWarm = value;
                foreach (var food in foods) if (food != null) food.KeepWarm = value;
            }
        }
        private bool keepFoodsWarm;
        public IReadOnlyList<Item> Foods => foods;
        private Item Next => foods.Count > 0 ? foods[foods.Count - 1] : null;
        public ItemData NextKind => Next != null ? Next.Data : null;

        // 내려놓으면 보일 봉투 모델. 빈 봉투는 바닥에 깔린 모양으로 미리 보인다.
        public bool TryGetPlacedMesh(MeshFilter source, out Mesh mesh)
        {
            mesh = IsEmpty && emptyMesh != null ? emptyMesh : null;
            return source == filter && mesh != null;
        }

        private void Awake()
        {
            item = GetComponent<Item>();
            filter = GetComponentInChildren<MeshFilter>();
            box = GetComponent<BoxCollider>();
        }

        // Item.Awake가 데이터 모델을 입힌 뒤에 빈 봉투 모델로 바꾸고 충돌 상자를 맞춘다.
        private void Start() => RefreshShape();

        // 비어 있어도 음식이 든 것처럼 부푼 모델로 둔다(개발자 패널의 스토리 배달 스킵).
        public void Puff()
        {
            emptyMesh = null;
            RefreshShape();
        }

        public bool CanReceive(Item item)
        {
            if (item.TryGetComponent<DeliveryReceipt>(out _)) return Receipt == null && foods.Count > 0;
            return foods.Count < volumeCapacity && TryGetMenu(item, out _, out _, out _)
                && !(item.TryGetComponent<TrayNest>(out var nest) && nest.HasUpper)
                && !(item.TryGetComponent<SquareLunchbox>(out var lunchbox) && lunchbox.Loaded);
        }

        // 뚜껑을 덮어 메뉴가 정해진 완성 음식(보울, 사각 도시락)의 메뉴와 온도. hot이 거짓이면 식는 메뉴가 아니다.
        public static bool TryGetMenu(Item food, out MenuData menu, out float temperature, out bool hot)
        {
            menu = null;
            temperature = 0f;
            hot = false;
            if (food == null) return false;
            if (food.TryGetComponent<RiceBowl>(out var bowl) && bowl.Menu != null)
            {
                menu = bowl.Menu;
                temperature = bowl.MenuTemperature;
                hot = bowl.HasMenuTemperature;
                return true;
            }
            if (food.TryGetComponent<SquareLunchbox>(out var box) && box.Menu != null)
            {
                menu = box.Menu;
                temperature = box.MenuTemperature;
                hot = box.HasMenuTemperature;
                return true;
            }
            return false;
        }

        // 맨손 시선(ray)이 붙인 영수증에 닿는지. 영수증은 봉투 충돌 상자 안쪽에 붙어 있어 따로 잰다.
        public bool ReceiptHit(Ray ray, float distance) => Receipt != null && Receipt.TryGetComponent<BoxCollider>(out var c) && c.Raycast(ray, out _, distance);

        // 붙인 영수증을 떼어 돌려준다. 손에 드는 것은 부르는 쪽이 한다.
        public Item DetachReceipt()
        {
            if (Receipt == null) return null;
            var receiptItem = Receipt.GetComponent<Item>();
            Receipt = null;
            receiptItem.transform.SetParent(null, true);
            return receiptItem;
        }

        // 들거나 내려놓으면 영수증을 플레이어 쪽 면으로 옮겨 붙인다. 든 봉투에 붙은 영수증은 시선에 맞지 않게 한다(내 손의 영수증을 조준하지 않게).
        private void Update()
        {
            var moved = item.InHand != wasInHand;
            wasInHand = item.InHand;
            if (Receipt == null) return;
            if (moved) AttachReceipt();
            Receipt.GetComponent<Item>().SetHittable(!item.InHand);
        }

        public void Receive(Item item)
        {
            // 영수증은 안에 넣지 않고 겉면에 보이게 붙인다.
            if (item.TryGetComponent<DeliveryReceipt>(out var receipt))
            {
                Receipt = receipt;
                AttachReceipt();
                return;
            }
            item.PutInto(transform, Vector3.zero);
            item.KeepWarm = keepFoodsWarm;
            var list = new List<Renderer>();
            foreach (var r in item.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled) continue;
                r.enabled = false;
                list.Add(r);
            }
            shown[item] = list;
            foods.Add(item);
            RefreshShape();
        }

        public bool CanTake(Item tool) => Next != null;

        public Item TakeOne(Item tool)
        {
            var item = Next;
            if (item == null) return null;
            foods.RemoveAt(foods.Count - 1);
            if (keepFoodsWarm) item.KeepWarm = false;
            foreach (var r in shown[item]) r.enabled = true;
            shown.Remove(item);
            var width = box.size;
            RefreshShape();
            if (IsEmpty) DropReceipt(Mathf.Max(width.x, width.z) * 0.5f);
            return item;
        }

        // 봉투가 비어 납작해지면 붙어 있던 영수증이 플레이어가 볼 때 오른쪽 바닥에 떨어진다. 오른쪽에 면이 없으면 왼쪽, 앞, 뒤 순으로 찾는다.
        private void DropReceipt(float half)
        {
            if (Receipt == null) return;
            var cam = Camera.main;
            var right = cam != null ? Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized : transform.right;
            var forward = Vector3.Cross(right, Vector3.up);
            var receiptItem = DetachReceipt();
            var size = receiptItem.LocalBox;
            var spot = transform.position;
            var rotation = Quaternion.LookRotation(-forward, Vector3.up);
            foreach (var side in new[] { right, -right, -forward, forward })
            {
                var from = transform.position + side * (half + receiptDropGap + Mathf.Max(size.extents.x, size.extents.z)) + Vector3.up * 0.05f;
                if (!Physics.Raycast(from, Vector3.down, out var hit, 0.1f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || hit.collider.GetComponentInParent<Item>() != null) continue;
                spot = hit.point;
                break;
            }
            receiptItem.PlaceAt(new Pose(spot - rotation * new Vector3(size.center.x, size.min.y, size.center.z), rotation));
        }

        public bool CanReturn(Item item) => CanReceive(item);

        public void Return(Item item) => Receive(item);

        // 담긴 것을 이름별로 모아 "치킨마요 x2"처럼 아이콘과 함께 줄로 보인다. 음식은 메뉴 이름과 메뉴 아이콘이다.
        public void Describe(InfoSheet sheet)
        {
            var counts = new Dictionary<string, int>();
            var icons = new Dictionary<string, Texture2D>();
            var order = new List<string>();
            foreach (var item in foods)
            {
                TryGetMenu(item, out var menu, out _, out _);
                var name = menu != null ? menu.DisplayName : item.Data.DisplayName;
                if (!counts.ContainsKey(name))
                {
                    order.Add(name);
                    icons[name] = menu != null && menu.Icon != null ? menu.Icon : item.Data.Icon;
                }
                counts[name] = counts.TryGetValue(name, out var n) ? n + 1 : 1;
            }
            // 체온계는 담긴 음식 중 가장 식은 것의 온도다.
            var coldest = float.MaxValue;
            foreach (var food in foods)
                if (TryGetMenu(food, out _, out var temperature, out var hot) && hot) coldest = Mathf.Min(coldest, temperature);
            if (coldest <= 1f) sheet.SetThermometer(coldest, false);
            foreach (var name in order) sheet.AddRow(icons[name], name, $"x{counts[name]}");
            if (Receipt != null) sheet.AddRow(Receipt.GetComponent<Item>().Data.Icon, Receipt.Title);
        }

        // 봉투가 pose에 있을 때 플레이어(주 카메라)와 가장 가까운 면(앞뒤 좌우 중 하나)의 방향(봉투 기준).
        public static Vector3 SideToPlayer(Pose pose)
        {
            var cam = Camera.main;
            if (cam == null) return Vector3.back;
            var toward = Quaternion.Inverse(pose.rotation) * (cam.transform.position - pose.position);
            return Mathf.Abs(toward.x) > Mathf.Abs(toward.z) ? new Vector3(Mathf.Sign(toward.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(toward.z));
        }

        // side 면의 receiptHeight 높이 겉면에, 위를 봉투 쪽으로 receiptTilt만큼 눕혀 붙인 영수증 자리(봉투 기준).
        // 영수증 모델은 윗면(+Y)이 글씨 면이고 글씨 위쪽이 -Z다.
        public Pose ReceiptPose(Vector3 side)
        {
            var tilt = receiptTilt * Mathf.Deg2Rad;
            var normal = side * Mathf.Cos(tilt) + Vector3.up * Mathf.Sin(tilt);
            var textUp = Vector3.up * Mathf.Cos(tilt) - side * Mathf.Sin(tilt);
            return new Pose(side * SurfaceDistance(side, receiptHeight) + Vector3.up * receiptHeight + normal * receiptGap, Quaternion.LookRotation(-textUp, normal));
        }

        private void AttachReceipt()
        {
            var pose = ReceiptPose(SideToPlayer(new Pose(transform.position, transform.rotation)));
            var receiptItem = Receipt.GetComponent<Item>();
            receiptItem.PutInto(transform, pose.position, true);
            receiptItem.transform.localRotation = pose.rotation;
        }

        // 부푼 봉투 모델에서 side 방향 겉면이 가운데에서 얼마나 떨어져 있는지(봉투 기준 m). 그 높이 근처 가운데 줄 꼭짓점 중 가장 바깥이다.
        private float SurfaceDistance(Vector3 side, float height)
        {
            var mesh = fullMesh != null ? fullMesh : filter.sharedMesh;
            var scale = filter.transform.localScale;
            var lateral = new Vector3(side.z, 0f, side.x);
            var best = 0f;
            foreach (var v in mesh.vertices)
            {
                var p = Vector3.Scale(v, scale) + filter.transform.localPosition;
                if (Mathf.Abs(p.y - height) > 0.012f || Mathf.Abs(Vector3.Dot(p, lateral)) > 0.05f) continue;
                best = Mathf.Max(best, Vector3.Dot(p, side));
            }
            return best;
        }

        // 음식이 들어 있으면 부푼 모델, 비었으면 바닥에 깔린 모델을 그리고 충돌 상자를 그 모델에 맞춘다.
        private void RefreshShape()
        {
            if (filter.sharedMesh != emptyMesh) fullMesh = filter.sharedMesh;
            var mesh = IsEmpty && emptyMesh != null ? emptyMesh : fullMesh;
            if (mesh == null) return;
            filter.sharedMesh = mesh;
            FitBox(mesh.bounds);
        }

        private void FitBox(Bounds bounds)
        {
            var scale = filter.transform.localScale;
            var size = Vector3.Scale(bounds.size, scale);
            var center = Vector3.Scale(bounds.center, scale);
            if (size.y < minBoxHeight)
            {
                center.y += (minBoxHeight - size.y) * 0.5f;
                size.y = minBoxHeight;
            }
            box.center = center;
            box.size = size;
        }
    }
}
