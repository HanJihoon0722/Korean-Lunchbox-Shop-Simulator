// 포장 비닐봉투. 수저 세트, 물티슈, 완성 음식을 담고 담긴 음식 부피만큼 부푼다. 꺼낼 때는 음식이 먼저 나오고 수저와 물티슈는 마지막이다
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
        [Tooltip("봉투 모델에서 가득 찬 모양의 셰이프 키 이름.")]
        [SerializeField] private string fullShape = "Full";
        [Tooltip("음식이 하나 들었을 때 가득 찬 모양으로 섞는 비율. 음식이 늘수록 1까지 고르게 늘어난다. 비어 있으면 0(납작)이다.")]
        [SerializeField, Range(0f, 1f)] private float firstFoodFill = 0.6f;
        [Tooltip("음식이 없고 놓여 있을 때 보이는 모델. 바닥에 납작하게 깔린 봉투다. 음식이 들거나 손에 들면 데이터 모델(손잡이가 위로 선 봉투)로 바꿔 섞는다.")]
        [SerializeField] private Mesh emptyMesh;

        private readonly List<Item> foods = new List<Item>();
        private readonly List<Item> others = new List<Item>();
        // 담을 때 켜져 있던 렌더러. 꺼낼 때 이것만 다시 켜서 보울 안에 숨긴 낱개는 숨긴 채 둔다.
        private readonly Dictionary<Item, List<Renderer>> shown = new Dictionary<Item, List<Renderer>>();

        private Item item;
        private MeshFilter filter;
        private BoxCollider box;
        // 마지막으로 모양을 맞출 때 손에 들려 있었는지. 바뀌면 모양을 다시 맞춘다.
        private bool shapedInHand;
        private Mesh morph;
        private Vector3[] baseVertices, deltaVertices, baseNormals, deltaNormals, vertices, normals;

        public bool IsEmpty => foods.Count == 0 && others.Count == 0;
        public IReadOnlyList<Item> Foods => foods;
        public IReadOnlyList<Item> Others => others;
        private Item Next => foods.Count > 0 ? foods[foods.Count - 1] : others.Count > 0 ? others[others.Count - 1] : null;
        public ItemData NextKind => Next != null ? Next.Data : null;

        // 내려놓으면 보일 봉투 모델. 손에 든 빈 봉투는 세운 모양이지만 놓으면 바닥에 깔린 모양이므로, 미리보기는 이것으로 그린다.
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

        // 모델 크기는 가득 찬 셰이프 키까지 감싸므로, 빈 봉투의 충돌 상자를 납작한 모양에 맞춘다. Item.Awake가 모델을 입힌 뒤다.
        private void Start() => RefreshShape();

        private void LateUpdate()
        {
            if (item.InHand != shapedInHand) RefreshShape();
        }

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

        // 담긴 것을 이름별로 모아 "치킨마요 x2"처럼 줄로 보인다. 음식은 메뉴 이름이다.
        public void Describe(InfoSheet sheet)
        {
            var counts = new Dictionary<string, int>();
            var order = new List<string>();
            foreach (var list in new[] { foods, others })
                foreach (var item in list)
                {
                    var name = item.TryGetComponent<RiceBowl>(out var bowl) && bowl.Menu != null ? bowl.Menu.DisplayName : item.Data.DisplayName;
                    if (!counts.ContainsKey(name)) order.Add(name);
                    counts[name] = counts.TryGetValue(name, out var n) ? n + 1 : 1;
                }
            foreach (var name in order) sheet.AddRow(null, name, $"x{counts[name]}");
        }

        // 셰이프 키를 직접 섞어 봉투 모양을 바꾼다. Item이 MeshFilter로 그리므로 SkinnedMeshRenderer 대신 정점을 옮긴다.
        private void RefreshShape()
        {
            shapedInHand = item.InHand;
            if (!PrepareMorph()) return;
            if (foods.Count == 0 && emptyMesh != null && !shapedInHand)
            {
                filter.sharedMesh = emptyMesh;
                FitBox(emptyMesh.bounds);
                return;
            }
            filter.sharedMesh = morph;
            var w = foods.Count == 0 ? 0f
                : volumeCapacity > 1 ? Mathf.Lerp(firstFoodFill, 1f, Mathf.Clamp01((foods.Count - 1f) / (volumeCapacity - 1f))) : 1f;
            for (var i = 0; i < vertices.Length; i++)
            {
                vertices[i] = baseVertices[i] + deltaVertices[i] * w;
                normals[i] = (baseNormals[i] + deltaNormals[i] * w).normalized;
            }
            morph.vertices = vertices;
            morph.normals = normals;
            morph.RecalculateBounds();
            // 손에 든 빈 봉투는 모양만 세우고, 내려놓을 자리는 바닥에 깔린 모양으로 계산한다.
            FitBox(foods.Count == 0 && emptyMesh != null ? emptyMesh.bounds : morph.bounds);
        }

        private void FitBox(Bounds bounds)
        {
            var scale = filter.transform.localScale;
            box.center = Vector3.Scale(bounds.center, scale);
            box.size = Vector3.Scale(bounds.size, scale);
        }

        // Item이 모델을 바꿀 수 있으므로(Init) filter에 섞은 사본도 빈 모델도 아닌 모델이 들어 있으면 그 모델에서 사본을 새로 만든다.
        private bool PrepareMorph()
        {
            var current = filter.sharedMesh;
            if (morph != null && (current == morph || current == emptyMesh)) return true;
            var source = current;
            var index = source.GetBlendShapeIndex(fullShape);
            if (index < 0) return false;
            if (morph != null) Destroy(morph);
            morph = Instantiate(source);
            baseVertices = source.vertices;
            baseNormals = source.normals;
            deltaVertices = new Vector3[baseVertices.Length];
            deltaNormals = new Vector3[baseVertices.Length];
            source.GetBlendShapeFrameVertices(index, source.GetBlendShapeFrameCount(index) - 1, deltaVertices, deltaNormals, null);
            morph.ClearBlendShapes();
            vertices = new Vector3[baseVertices.Length];
            normals = new Vector3[baseVertices.Length];
            filter.sharedMesh = morph;
            return true;
        }

        private void OnDestroy()
        {
            if (morph != null) Destroy(morph);
        }
    }
}
