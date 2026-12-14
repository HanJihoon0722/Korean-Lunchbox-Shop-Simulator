// 포장 비닐봉투. 수저 세트, 물티슈, 완성 음식을 담고 음식이 들면 부푼 모델로, 없으면 바닥에 깔린 모델로 바뀐다. 꺼낼 때는 음식이 먼저 나오고 수저와 물티슈는 마지막이다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class TakeoutBag : MonoBehaviour, IItemReceiver, IPieceSource
    {
        [Tooltip("음식 말고 담는 낱개 종류(수저 세트, 물티슈). 개수 제한 없이 담고 부피에 넣지 않는다.")]
        [SerializeField] private List<ItemData> extras = new List<ItemData>();
        [Tooltip("담을 수 있는 음식 부피. 메뉴가 정해진 보울 하나가 1이다.")]
        [SerializeField] private int volumeCapacity = 4;
        [Tooltip("음식이 없을 때 보이는 모델. 바닥에 납작하게 깔린 봉투다. 음식이 하나라도 들면 데이터 모델(음식이 들어 부푼 봉투)로 바꾼다.")]
        [SerializeField] private Mesh emptyMesh;
        [Tooltip("충돌 상자의 가장 작은 높이(m). 바닥에 깔린 빈 봉투는 아주 얇아서 이만큼은 두어야 조준된다.")]
        [SerializeField] private float minBoxHeight = 0.02f;

        private readonly List<Item> foods = new List<Item>();
        private readonly List<Item> others = new List<Item>();
        // 담을 때 켜져 있던 렌더러. 꺼낼 때 이것만 다시 켜서 보울 안에 숨긴 낱개는 숨긴 채 둔다.
        private readonly Dictionary<Item, List<Renderer>> shown = new Dictionary<Item, List<Renderer>>();

        private Item item;
        private MeshFilter filter;
        private BoxCollider box;
        // 음식이 든 봉투 모델. Item이 입힌 데이터 모델이다.
        private Mesh fullMesh;

        public bool IsEmpty => foods.Count == 0 && others.Count == 0;
        public IReadOnlyList<Item> Foods => foods;
        public IReadOnlyList<Item> Others => others;
        private Item Next => foods.Count > 0 ? foods[foods.Count - 1] : others.Count > 0 ? others[others.Count - 1] : null;
        public ItemData NextKind => Next != null ? Next.Data : null;

        // 내려놓으면 보일 봉투 모델. 빈 봉투는 바닥에 깔린 모양으로 미리 보인다.
        public bool TryGetPlacedMesh(MeshFilter source, out Mesh mesh)
        {
            mesh = foods.Count == 0 && emptyMesh != null ? emptyMesh : null;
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

        public bool AcceptsKind(ItemData kind) => kind != null && extras.Contains(kind);

        public bool CanReceive(Item item)
        {
            if (item.IsPiece) return AcceptsKind(item.Data);
            return foods.Count < volumeCapacity && item.TryGetComponent<RiceBowl>(out var bowl) && bowl.Menu != null
                && !(item.TryGetComponent<TrayNest>(out var nest) && nest.HasUpper);
        }

        public void Receive(Item item)
        {
            item.PutInto(transform, Vector3.zero);
            var list = new List<Renderer>();
            foreach (var r in item.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled) continue;
                r.enabled = false;
                list.Add(r);
            }
            shown[item] = list;
            (item.IsPiece ? others : foods).Add(item);
            RefreshShape();
        }

        public bool CanTake(Item tool) => Next != null;

        public Item TakeOne(Item tool)
        {
            var item = Next;
            if (item == null) return null;
            (foods.Count > 0 ? foods : others).RemoveAt((foods.Count > 0 ? foods : others).Count - 1);
            foreach (var r in shown[item]) r.enabled = true;
            shown.Remove(item);
            RefreshShape();
            return item;
        }

        public bool CanReturn(Item item) => CanReceive(item);

        public void Return(Item item) => Receive(item);

        // 담긴 것을 이름별로 모아 "치킨마요 x2"처럼 아이콘과 함께 줄로 보인다. 음식은 메뉴 이름과 메뉴 아이콘이다.
        public void Describe(InfoSheet sheet)
        {
            var counts = new Dictionary<string, int>();
            var icons = new Dictionary<string, Texture2D>();
            var order = new List<string>();
            foreach (var list in new[] { foods, others })
                foreach (var item in list)
                {
                    var menu = item.TryGetComponent<RiceBowl>(out var bowl) ? bowl.Menu : null;
                    var name = menu != null ? menu.DisplayName : item.Data.DisplayName;
                    if (!counts.ContainsKey(name))
                    {
                        order.Add(name);
                        icons[name] = menu != null && menu.Icon != null ? menu.Icon : item.Data.Icon;
                    }
                    counts[name] = counts.TryGetValue(name, out var n) ? n + 1 : 1;
                }
            foreach (var name in order) sheet.AddRow(icons[name], name, $"x{counts[name]}");
        }

        // 음식이 있으면 부푼 모델, 없으면 바닥에 깔린 모델을 그리고 충돌 상자를 그 모델에 맞춘다.
        private void RefreshShape()
        {
            if (filter.sharedMesh != emptyMesh) fullMesh = filter.sharedMesh;
            var mesh = foods.Count == 0 && emptyMesh != null ? emptyMesh : fullMesh;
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
