// 손에 들 수 있는 물건 하나의 상태(익힘 시간, 온도)와 위치 이동을 관리하고, 설명 패널에 이름과 온도, 담긴 것을 알려 주는 컴포넌트
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Placement;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(BoxCollider))]
    public class Item : MonoBehaviour, IInfoSource
    {
        [SerializeField] private ItemData data;
        [SerializeField] private Transform visual;
        [Tooltip("켜져 있으면 프리팹에 정한 충돌 상자를 그대로 쓴다. 꺼져 있으면 모델 크기로 맞춘다. 손잡이를 빼고 몸통만 잡는 튀김 바구니에 쓴다.")]
        [SerializeField] private bool keepBox;
        [Tooltip("손에 들 때 손 위치에서 더 옮기는 거리(m)와 돌리는 각도(도). 튀김 바구니는 손잡이가 몸 쪽으로 오게 180도 돌리고 앞으로 민다.")]
        [SerializeField] private Vector3 holdOffset;
        [SerializeField] private float holdYaw;
        [Tooltip("손에 들 때 앞뒤로 기울이는 각도(도). 양수면 앞쪽이 내려간다.")]
        [SerializeField] private float holdPitch;
        [Tooltip("용기가 아니어도 낱개처럼 여러 개 들지 않고 하나만 드는 물건(식용유 통, 쓰레기). 오른쪽 클릭으로도 들고 내려놓는다.")]
        [SerializeField] private bool single;
        [Header("얼어붙음. 다 식은 음식은 서리빛이 돌고 겉에 얼음 조각이 붙는다")]
        [SerializeField] private Color frostTint = new Color(0.86f, 0.94f, 1f);
        [Tooltip("원래 색에서 서리빛으로 섞는 정도(0~1).")]
        [SerializeField] private float frostAmount = 0.55f;
        [SerializeField] private float frostSmoothness = 0.8f;
        [Tooltip("서리빛이 스스로 내는 밝기. 높을수록 텍스처가 하얗게 덮인다.")]
        [SerializeField] private float frostGlow = 0.12f;
        [SerializeField] private Mesh iceMesh;
        [SerializeField] private Material iceMaterial;
        [Tooltip("섞어 붙이는 푸른 얼음 머티리얼과 그 비율(0~1).")]
        [SerializeField] private Material blueIceMaterial;
        [SerializeField] private float blueIceShare = 0.35f;
        [SerializeField] private int iceCount = 28;
        [Tooltip("얼음 조각 크기 배율의 최소, 최대.")]
        [SerializeField] private Vector2 iceScale = new Vector2(1f, 1.6f);

        private BoxCollider box;
        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
        private CookProfileData profile;
        private float hotTimer;
        // 지금 보이는 익힘 단계. 단계가 바뀌면 fromDoneness에서 섞기 시작한다 (blend 0에서 1).
        private Doneness shownDoneness;
        private Doneness fromDoneness;
        private float blend = 1f;
        private Material blendMaterial;
        private readonly System.Collections.Generic.List<Material> frostMaterials = new System.Collections.Generic.List<Material>();
        private readonly System.Collections.Generic.List<GameObject> iceShards = new System.Collections.Generic.List<GameObject>();
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        public ItemData Data => data;
        // 따뜻했다가 완전히 식은 음식. 되살릴 수 없어 튀김기와 워머에 넣지 못한다. 날재료는 처음부터 차가워도 얼지 않는다.
        public bool Frozen { get; private set; }
        public float CookSeconds { get; private set; }
        public float Temperature { get; private set; }
        // 튀긴 기름 상태에 따른 익힘 점수 배율. 깨끗한 기름이면 1이고, 더러운 기름에서 튀긴 적이 있으면 그중 가장 낮은 값이다.
        public float OilScore { get; private set; } = 1f;
        public bool IsCookable => profile != null;
        // 냉장고 안에 두어야 다음 날 남는 상태인지. 튀기는 재료는 익히기 전만, 썬 치킨처럼 익는 재료가 아닌 것은 늘 그렇다.
        public bool KeepsInFridge => data != null && data.NeedsFridge && (CookSeconds <= 0f || data.CookProfile == null) && !Sealed;
        // 상하지 않는 용기(햄 캔)에 든 채인지. 꺼내면 냉장 보관해야 한다.
        private bool Sealed => transform.parent != null && transform.parent.GetComponentInParent<PieceContainer>() is PieceContainer holder && holder.KeepsFresh;
        public Doneness Doneness => profile != null ? profile.Evaluate(CookSeconds) : Doneness.Good;
        // 보온 기구 안에 있는 동안 켜진다. 켜져 있으면 온도가 떨어지지 않는다.
        public bool KeepWarm { get; set; }
        // 원래 자리 (튀김기 칸의 바구니). 내용물을 전부 옮기면 이곳으로 돌아간다.
        public IItemReceiver Home { get; set; }
        // 다른 물건을 담는 용기(봉지, 바구니, 보울 등)나 하나만 드는 물건(식용유 통, 쓰레기)이 아니면 낱개다.
        public bool IsPiece => GetComponent<IItemReceiver>() == null && !single;
        // 하나만 드는 물건. 왼쪽 클릭과 오른쪽 클릭 모두 들고 내려놓는다.
        public bool Single => single;
        // 다른 물건으로 바뀌었으면 그 물건 (다 쓴 봉지가 쓰레기로). 손에 들고 있었으면 새 물건을 대신 든다.
        public Item ReplacedBy { get; private set; }

        private void Awake()
        {
            box = GetComponent<BoxCollider>();
            meshFilter = visual.GetComponent<MeshFilter>();
            meshRenderer = visual.GetComponent<MeshRenderer>();
            if (data != null) Init(data);
        }

        public void Init(ItemData itemData)
        {
            CookSeconds = 0f;
            hotTimer = 0f;
            Frozen = false;
            OilScore = 1f;
            Temperature = itemData.StartsHot ? 1f : 0f;
            profile = itemData.CookProfile;
            ApplyData(itemData);
        }

        // 슬라이스처럼 종류만 바뀔 때 쓴다. 익힘과 온도는 그대로 유지한다.
        public void ChangeData(ItemData itemData)
        {
            if (itemData.CookProfile != null) profile = itemData.CookProfile;
            ApplyData(itemData);
        }

        // 워머가 온도를 조금씩 올린다. 얼어붙은 음식은 데워지지 않는다.
        public void Warm(float amount)
        {
            if (Frozen || data == null || !data.UsesTemperature) return;
            Temperature = Mathf.Min(1f, Temperature + amount);
        }

        // 온도를 가득 채우고 식기 시작하는 시간도 처음부터 다시 센다. 튜토리얼이 워머에 넣기 전까지 튀김을 식지 않게 할 때 쓴다.
        public void KeepHot()
        {
            if (Frozen || data == null || !data.UsesTemperature) return;
            Temperature = 1f;
            hotTimer = 0f;
        }

        // 온도와 식기 시작한 뒤 흐른 시간을 정한다(팬에서 옮겨 담을 때, 냉장고에서 하룻밤 지났을 때).
        public void SetHeat(float temperature, float timer = 0f)
        {
            if (Frozen || data == null || !data.UsesTemperature) return;
            Temperature = temperature;
            hotTimer = timer;
        }

        // 같은 트레이에 담긴 다른 것과 온도와 식기까지 남은 시간을 똑같이 맞춘다(썬 치킨).
        public void MatchHeat(Item other)
        {
            Temperature = other.Temperature;
            hotTimer = other.hotTimer;
        }

        // 온도가 더 높거나, 같으면 식기 시작할 때까지 더 오래 남았는지.
        public bool HotterThan(Item other) => Temperature > other.Temperature || (Temperature == other.Temperature && hotTimer < other.hotTimer);

        // 켜져 있는 동안 모든 음식이 식지 않는다. 스토리 단체를 배달하는 날에 켠다(StoryGroup).
        public static bool CoolingPaused { get; set; }

        public void MarkOil(float factor) => OilScore = Mathf.Min(OilScore, factor);

        public void Cook(float deltaTime)
        {
            if (Frozen) return;
            CookSeconds += deltaTime;
            Temperature = 1f;
            hotTimer = 0f;
            var now = Doneness;
            if (now == shownDoneness) return;
            // 익힘 단계가 바뀌는 순간에만 겉모습을 바꾼다. 서서히 바꾸면 언제 익었는지 눈으로 알 수 없다.
            fromDoneness = shownDoneness;
            shownDoneness = now;
            blend = 0f;
            RefreshLook();
        }

        // 들기 직전에 놓여 있던 월드 방향(도). 통째로 든 물건은 이 방향 그대로 실루엣을 보이고 내려놓는다.
        public float PickedYaw { get; private set; }

        // 손에 들려 있는지. 놓거나 어디에 넣으면 꺼진다. 빈 비닐봉투는 들면 손잡이를 위로 세운 모양으로 바뀐다.
        public bool InHand { get; private set; }

        // keepYaw면 전에 기억한 방향을 그대로 둔다. 붓느라 기울었던 통이 손으로 돌아올 때 기운 각도를 방향으로 기억하지 않게 한다.
        public void Hold(Transform holdPoint, bool keepYaw = false)
        {
            if (!keepYaw) PickedYaw = transform.eulerAngles.y;
            InHand = true;
            // 위에 쌓인 것(누운 쌀 포대 위)은 충돌체가 켜져 있을 때 찾아 함께 든다.
            var stacked = TryGetComponent<StackTop>(out var stack);
            if (stacked) stack.Lift();
            transform.SetParent(holdPoint, false);
            // 위에 쌓인 것까지 함께 들면 기울이지 않고 눕혀 든다. 기울이면 쌓인 것이 화면을 가린다.
            stacked = stacked && stack.HasRiders;
            transform.localPosition = stacked ? stack.HoldOffset : holdOffset;
            transform.localRotation = stacked ? Quaternion.Euler(0f, holdYaw, 0f) : HoldRotation;
            box.enabled = false;
        }

        // 손에 들었을 때의 방향(손 기준).
        public Quaternion HoldRotation => Quaternion.Euler(holdPitch, holdYaw, 0f);

        // 루트 기준 충돌 상자. 내려놓을 자리를 계산할 때 쓴다.
        public Bounds LocalBox => new Bounds(box.center, box.size);

        // pose는 PlaceSurface.TryGetPose가 계산한 루트 위치와 회전이다.
        public void PlaceAt(Pose pose)
        {
            transform.SetParent(null, true);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            box.enabled = true;
            InHand = false;
            if (TryGetComponent<StackTop>(out var stack)) stack.Drop();
        }

        // hittable이면 넣은 뒤에도 시선에 맞아 다시 집을 수 있다 (튀김기 칸의 바구니, 워머 칸의 트레이).
        public void PutInto(Transform parent, Vector3 localPosition, bool hittable = false)
        {
            transform.SetParent(parent, false);
            transform.localPosition = localPosition;
            transform.localRotation = Quaternion.identity;
            box.enabled = hittable;
            InHand = false;
        }

        public void SetHittable(bool hittable) => box.enabled = hittable;

        // 같은 자리에 prefab 물건을 새로 두고 이 물건은 없앤다 (다 쓴 봉지가 쪼그라든 쓰레기로).
        public static string DonenessLabel(Doneness d) => Loc.Get(d == Doneness.Raw ? "doneness.raw" : d == Doneness.Good ? "doneness.good" : "doneness.burnt");

        // 용기는 담긴 것을, 낱개는 자기 온도와 익힘을 보인다.
        public void Describe(InfoSheet sheet)
        {
            if (data == null) return;
            sheet.Title = data.DisplayName;
            if (KeepsInFridge) sheet.Cold = true;
            // 겹친 더미(보울, 뚜껑, 트레이)는 이름 줄 오른쪽 끝에 모두 몇 개인지 보인다.
            if (TryGetComponent<TrayNest>(out var nest) && nest.InStack)
                sheet.Count = Loc.Get("stack.count", nest.StackCount, nest.MaxCount);
            // 비닐봉투 더미는 남은 장수를, 비닐봉투는 담긴 것을 보인다.
            if (TryGetComponent<BagStack>(out var bags)) sheet.Count = Loc.Get("stack.countSheet", bags.Count, bags.MaxCount);
            if (TryGetComponent<TakeoutBag>(out var takeout)) takeout.Describe(sheet);
            if (TryGetComponent<GroupBox>(out var group)) group.Describe(sheet);
            // 배달 영수증은 번호와 주문 메뉴를 보인다.
            if (TryGetComponent<DeliveryReceipt>(out var receipt)) receipt.Describe(sheet);
            if (TryGetComponent<PieceContainer>(out var contents))
            {
                // 겹친 트레이 더미는 맨 위 트레이에 담긴 것을 보인다.
                if (nest != null && nest.InStack) contents = nest.TopNest.GetComponent<PieceContainer>();
                contents.DescribeContents(sheet, true);
                return;
            }
            // 식용유 통은 담긴 기름 상태를 보인다.
            if (TryGetComponent<OilCan>(out var can)) can.DescribeOil(sheet);
            // 쌀 포대, 되박, 내솥은 담긴 쌀(과 물)을 보인다.
            if (TryGetComponent<RiceStock>(out var rice)) rice.Describe(sheet);
            if (TryGetComponent<RicePot>(out var pot)) pot.Describe(sheet);
            // 보울은 담긴 밥과 얹은 것을, 주걱은 뜬 밥을 보인다.
            if (TryGetComponent<RiceBowl>(out var bowl)) bowl.Describe(sheet);
            if (TryGetComponent<SquareLunchbox>(out var lunchbox)) lunchbox.Describe(sheet);
            // 양수 팬은 고기의 윗면과 아랫면 게이지를 보인다.
            if (TryGetComponent<FryPan>(out var pan)) pan.Describe(sheet);
            if (TryGetComponent<RicePaddle>(out var paddle)) paddle.Describe(sheet);
            if (IsCookable) sheet.Note = DonenessLabel(Doneness);
            if (data.UsesTemperature) sheet.SetThermometer(Temperature, Frozen);
        }

        public Item ReplaceWith(Item prefab)
        {
            var next = Instantiate(prefab, transform.parent, false);
            next.transform.SetPositionAndRotation(transform.position, transform.rotation);
            next.SetHittable(box.enabled);
            ReplacedBy = next;
            Destroy(gameObject);
            return next;
        }

        public void HideAll() => SetVisible(false);

        public void ShowAll() => SetVisible(true);

        private void SetVisible(bool visible)
        {
            foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = visible;
        }

        private void Update()
        {
            // 얼어붙으면 서리 머티리얼을 덮어쓰지 않게 익힘 색 바꾸기를 멈춘다.
            if (blend < 1f && !Frozen)
            {
                blend = profile.BlendSeconds > 0f ? Mathf.Min(1f, blend + Time.deltaTime / profile.BlendSeconds) : 1f;
                RefreshLook();
            }
            if (data == null || !data.UsesTemperature || Temperature <= 0f || CoolingPaused) return;
            if (KeepWarm)
            {
                hotTimer = 0f;
                return;
            }
            hotTimer += Time.deltaTime;
            if (hotTimer <= data.HoldSeconds) return;
            Temperature = Mathf.Max(0f, Temperature - data.CoolPerSecond * Time.deltaTime);
            if (Temperature <= 0f && !data.Reheatable) Freeze();
        }

        // 온도가 다 떨어져 얼어붙는다. 미완성 도시락은 가장 식은 튀김이 얼면 다른 튀김도 함께 얼린다.
        public void Freeze()
        {
            if (Frozen) return;
            Frozen = true;
            Temperature = 0f;
            ApplyFrost();
        }

        // 지금 머티리얼을 서리빛으로 바꾸고 겉면의 점 몇 곳에 얼음 조각을 붙인다.
        private void ApplyFrost()
        {
            ClearFrost();
            var mats = meshRenderer.sharedMaterials;
            for (var i = 0; i < mats.Length; i++)
            {
                if (mats[i] == null) continue;
                var m = new Material(mats[i]);
                if (m.HasProperty(BaseColorId)) m.SetColor(BaseColorId, Color.Lerp(m.GetColor(BaseColorId), frostTint, frostAmount));
                if (m.HasProperty(SmoothnessId)) m.SetFloat(SmoothnessId, frostSmoothness);
                // 텍스처 색이 그대로 비치지 않게 서리빛을 스스로 내게 해 하얗게 덮는다.
                if (m.HasProperty(EmissionId))
                {
                    m.EnableKeyword("_EMISSION");
                    m.SetColor(EmissionId, frostTint * frostGlow);
                }
                frostMaterials.Add(m);
                mats[i] = m;
            }
            meshRenderer.sharedMaterials = mats;
            if (iceMesh == null || iceMaterial == null) return;
            var mesh = meshFilter.sharedMesh;
            var verts = mesh.vertices;
            var normals = mesh.normals;
            if (verts.Length == 0) return;
            var rng = new System.Random(UnityEngine.Random.Range(0, int.MaxValue));
            var hidden = !meshRenderer.enabled;
            for (var i = 0; i < iceCount; i++)
            {
                var v = rng.Next(verts.Length);
                var shard = new GameObject("얼음");
                shard.transform.SetParent(visual, false);
                shard.transform.localPosition = verts[v];
                // 겉면 바깥을 향하게 세우고 제자리에서 무작위로 돌린다. 모델 배율과 상관없이 같은 크기로 보이게 한다.
                shard.transform.localRotation = Quaternion.FromToRotation(Vector3.up, normals.Length > v ? normals[v] : Vector3.up) * Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f);
                var s = Mathf.Lerp(iceScale.x, iceScale.y, (float)rng.NextDouble());
                var ls = visual.lossyScale;
                shard.transform.localScale = new Vector3(s / ls.x, s / ls.y, s / ls.z);
                shard.AddComponent<MeshFilter>().sharedMesh = iceMesh;
                var r = shard.AddComponent<MeshRenderer>();
                r.sharedMaterial = blueIceMaterial != null && rng.NextDouble() < blueIceShare ? blueIceMaterial : iceMaterial;
                r.enabled = !hidden;
                iceShards.Add(shard);
            }
        }

        private void ClearFrost()
        {
            foreach (var shard in iceShards) Destroy(shard);
            iceShards.Clear();
            foreach (var m in frostMaterials) Destroy(m);
            frostMaterials.Clear();
        }

        private void ApplyData(ItemData itemData)
        {
            data = itemData;
            name = itemData.DisplayName;
            var mesh = itemData.PickMesh();
            meshFilter.sharedMesh = mesh;
            visual.localScale = itemData.Scale;
            if (!keepBox)
            {
                var bounds = mesh.bounds;
                box.center = Vector3.Scale(bounds.center, itemData.Scale);
                box.size = Vector3.Scale(bounds.size, itemData.Scale);
            }
            shownDoneness = Doneness;
            blend = 1f;
            ClearFrost();
            RefreshLook();
            // 얼어붙은 치킨을 썰면 썬 모양에도 서리와 얼음이 다시 붙는다.
            if (Frozen) ApplyFrost();
        }

        // 조리하지 않는 물건은 데이터 머티리얼(없으면 데이터 색), 조리하는 물건은 익힘 단계의 머티리얼(없으면 색)로 보인다.
        // 단계가 바뀌는 동안만 임시 머티리얼로 두 단계를 섞고, 끝나면 공유 머티리얼로 돌아간다.
        private void RefreshLook()
        {
            if (profile == null)
            {
                if (data.Materials != null && data.Materials.Length > 0) meshRenderer.sharedMaterials = data.Materials;
                else meshRenderer.material.color = data.Color;
                return;
            }
            var to = profile.MaterialOf(shownDoneness);
            if (to == null)
            {
                meshRenderer.material.color = Color.Lerp(profile.ColorOf(fromDoneness), profile.ColorOf(shownDoneness), blend);
                return;
            }
            var from = profile.MaterialOf(fromDoneness);
            if (blend >= 1f || from == null)
            {
                if (blendMaterial != null) Destroy(blendMaterial);
                blendMaterial = null;
                SetCookedMaterial(to);
                return;
            }
            if (blendMaterial == null)
            {
                blendMaterial = new Material(to);
                SetCookedMaterial(blendMaterial);
            }
            blendMaterial.Lerp(from, to, blend);
        }

        // 익힘 머티리얼은 첫 서브메시(튀김옷)에만 쓴다. 썬 치킨의 속살 단면처럼 나머지 서브메시는 data.Materials를 그대로 쓴다.
        private void SetCookedMaterial(Material cooked)
        {
            var mats = data.Materials;
            if (mats == null || mats.Length < 2)
            {
                meshRenderer.sharedMaterial = cooked;
                return;
            }
            var result = (Material[])mats.Clone();
            result[0] = cooked;
            meshRenderer.sharedMaterials = result;
        }

        private void OnDestroy()
        {
            if (blendMaterial != null) Destroy(blendMaterial);
            foreach (var m in frostMaterials) Destroy(m);
        }
    }
}
