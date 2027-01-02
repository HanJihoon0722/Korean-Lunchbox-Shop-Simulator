// 접시 한 장. 묻은 때를 마스크로 들고 있다가 스펀지가 지나간 만큼 지우고, 얼마나 닦였는지 잰다
using UnityEngine;

namespace Dosirak.Dishes
{
    public class Dish : MonoBehaviour
    {
        private const int Size = 128;

        private static readonly int MaskId = Shader.PropertyToID("_DirtMask");
        private static readonly int CellId = Shader.PropertyToID("_DirtCell");
        private static readonly int ShineId = Shader.PropertyToID("_Shine");

        [SerializeField] private MeshRenderer body;
        [Tooltip("때 그림(2x2칸). 알파로 자리마다 때의 양을 잰다. 읽기가 켜져 있어야 한다.")]
        [SerializeField] private Texture2D dirtMap;
        [Tooltip("접시 모델의 반지름(m). 그림 한 장이 접시 지름을 덮는다.")]
        [SerializeField] private float radius = 0.117f;

        private readonly float[] mask = new float[Size * Size];
        private readonly float[] weight = new float[Size * Size];
        private readonly byte[] bytes = new byte[Size * Size];
        private Texture2D texture;
        private MaterialPropertyBlock block;
        private float total;
        private float left;

        public float Radius => radius;
        public bool Clean { get; private set; }
        // 이만큼 닦으면 깨진다. 1보다 크면 깨지지 않고, 0이면 아직 정하지 않았다.
        public float BreakAt { get; set; }
        // 접시에 쓰는 재질 값. 깨진 조각이 이어 쓴다.
        public MaterialPropertyBlock Look => block;
        // 닦은 비율(0~1).
        public float Cleaned => total > 0f ? 1f - left / total : 1f;

        private void Awake()
        {
            texture = new Texture2D(Size, Size, TextureFormat.R8, false, true) { wrapMode = TextureWrapMode.Clamp };
            block = new MaterialPropertyBlock();
            var cell = new Vector2(Random.Range(0, 2), Random.Range(0, 2));
            for (var i = 0; i < mask.Length; i++)
            {
                var uv = (new Vector2(i % Size + 0.5f, i / Size + 0.5f) / Size + cell) * 0.5f;
                weight[i] = dirtMap.GetPixelBilinear(uv.x, uv.y).a;
                mask[i] = 1f;
                total += weight[i];
            }
            left = total;
            block.SetVector(CellId, cell);
            block.SetTexture(MaskId, texture);
            block.SetFloat(ShineId, 2f);
            Upload();
        }

        private void OnDestroy() => Destroy(texture);

        // 깨진 조각이 대신 보이게 접시만 감춘다. 때 마스크는 조각이 계속 쓴다.
        public void Hide() => body.enabled = false;

        // 접시 면의 from에서 to까지(접시 기준 m) 문지른다. 반지름 size(m) 안을 지우고, 문지른 거리 1m에 rate만큼 옅어진다.
        public void Wipe(Vector2 from, Vector2 to, float size, float rate)
        {
            var travel = (to - from).magnitude;
            if (travel <= 0f || Clean) return;
            var scale = Size / (radius * 2f);
            Vector2 a = (from + Vector2.one * radius) * scale, b = (to + Vector2.one * radius) * scale;
            var reach = size * scale;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - reach)), x1 = Mathf.Min(Size - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + reach));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - reach)), y1 = Mathf.Min(Size - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + reach));
            var along = b - a;
            // 한 점이 스펀지 밑에 있는 거리는 스펀지 지름을 넘지 않는다.
            var strength = Mathf.Min(travel, size * 2f) * rate;
            for (var y = y0; y <= y1; y++)
            for (var x = x0; x <= x1; x++)
            {
                var i = y * Size + x;
                if (mask[i] <= 0f) continue;
                var p = new Vector2(x + 0.5f, y + 0.5f);
                var distance = (p - a - along * Mathf.Clamp01(Vector2.Dot(p - a, along) / along.sqrMagnitude)).magnitude / reach;
                if (distance >= 1f) continue;
                var gone = Mathf.Min(mask[i], strength * Mathf.Clamp01((1f - distance) * 2.5f));
                mask[i] -= gone;
                left -= gone * weight[i];
            }
            Upload();
        }

        // 남은 때를 없앤다. amount가 1에서 0으로 가며 옅어진다.
        public void Finish(float amount)
        {
            Clean = true;
            for (var i = 0; i < mask.Length; i++) bytes[i] = (byte)(mask[i] * amount * 255f);
            texture.LoadRawTextureData(bytes);
            texture.Apply(false);
        }

        // 빛줄기의 자리. 1이 오른쪽 위, -1이 왼쪽 아래이고 2면 보이지 않는다.
        public void Shine(float at)
        {
            block.SetFloat(ShineId, at);
            body.SetPropertyBlock(block);
        }

        private void Upload()
        {
            for (var i = 0; i < mask.Length; i++) bytes[i] = (byte)(mask[i] * 255f);
            texture.LoadRawTextureData(bytes);
            texture.Apply(false);
            body.SetPropertyBlock(block);
        }
    }
}
