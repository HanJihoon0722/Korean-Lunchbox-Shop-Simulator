// 화면을 어둡게 덮되 강조할 자리(RectTransform들)만 둥근 사각 구멍을 뚫어 원래 밝기로 남기는 UI 그림
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Shop
{
    public class SpotlightOverlay : Graphic
    {
        [Tooltip("구멍을 대상보다 넓힐 거리(캔버스 단위). 음수면 좁힌다.")]
        [SerializeField] private float holePadding = 4f;
        [Tooltip("구멍 모서리 둥근 반지름(캔버스 단위). 강조 테두리 바깥 모서리에 맞춘다.")]
        [SerializeField] private float holeRadius = 22f;

        // 모서리 조각 그림. (1,1) 쪽 꼭짓점을 중심으로 한 반지름 1(UV)의 사분원 안은 투명하고 밖은 불투명하다.
        // 덮개의 나머지 사각형은 불투명한 (0,0) 근처 UV를 쓴다.
        private const int CornerSize = 64;
        private static Texture2D cornerTexture;
        private static readonly Vector2 SolidUv = new Vector2(0.02f, 0.02f);

        // 첫 구멍이 좁혀진 정도. 0이면 화면 전체라 어두운 곳이 없고, 1이면 대상 크기다. 튜토리얼이 0에서 1로 올려 대상 쪽으로 좁혀 들어가게 한다.
        public float Focus { get; set; } = 1f;

        private readonly List<RectTransform> holes = new List<RectTransform>();
        private readonly List<Rect> rects = new List<Rect>();
        private readonly List<float> ys = new List<float>();
        private readonly List<Vector2> spans = new List<Vector2>();
        private readonly Vector3[] corners = new Vector3[4];

        public override Texture mainTexture
        {
            get
            {
                if (cornerTexture == null) cornerTexture = MakeCorner();
                return cornerTexture;
            }
        }

        private static Texture2D MakeCorner()
        {
            var tex = new Texture2D(CornerSize, CornerSize, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            var pixels = new Color32[CornerSize * CornerSize];
            for (var y = 0; y < CornerSize; y++)
            for (var x = 0; x < CornerSize; x++)
            {
                var dx = CornerSize - (x + 0.5f);
                var dy = CornerSize - (y + 0.5f);
                var a = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) - CornerSize + 0.5f);
                pixels[y * CornerSize + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }

        public void SetHoles(IReadOnlyList<RectTransform> targets)
        {
            holes.Clear();
            holes.AddRange(targets);
            SetVerticesDirty();
        }

        // 구멍들의 위아래 끝으로 가로 띠를 나누고, 띠마다 구멍이 없는 가로 구간만 사각형으로 채운다.
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var area = rectTransform.rect;
            rects.Clear();
            var narrowing = -1;
            for (var h = 0; h < holes.Count; h++)
            {
                var hole = holes[h];
                if (hole == null || !hole.gameObject.activeInHierarchy) continue;
                hole.GetWorldCorners(corners);
                var min = (Vector2)rectTransform.InverseTransformPoint(corners[0]);
                var max = (Vector2)rectTransform.InverseTransformPoint(corners[2]);
                var r = Rect.MinMaxRect(Mathf.Min(min.x, max.x) - holePadding, Mathf.Min(min.y, max.y) - holePadding,
                    Mathf.Max(min.x, max.x) + holePadding, Mathf.Max(min.y, max.y) + holePadding);
                r = Rect.MinMaxRect(Mathf.Max(r.xMin, area.xMin), Mathf.Max(r.yMin, area.yMin), Mathf.Min(r.xMax, area.xMax), Mathf.Min(r.yMax, area.yMax));
                if (r.width <= 0f || r.height <= 0f) continue;
                if (h == 0 && Focus < 1f)
                {
                    r = Rect.MinMaxRect(Mathf.Lerp(area.xMin, r.xMin, Focus), Mathf.Lerp(area.yMin, r.yMin, Focus), Mathf.Lerp(area.xMax, r.xMax, Focus), Mathf.Lerp(area.yMax, r.yMax, Focus));
                    narrowing = rects.Count;
                }
                rects.Add(r);
            }

            ys.Clear();
            ys.Add(area.yMin);
            ys.Add(area.yMax);
            foreach (var r in rects)
            {
                ys.Add(r.yMin);
                ys.Add(r.yMax);
            }
            ys.Sort();

            for (var i = 0; i < ys.Count - 1; i++)
            {
                float y0 = ys[i], y1 = ys[i + 1];
                if (y1 - y0 <= 0f) continue;
                var mid = (y0 + y1) * 0.5f;
                spans.Clear();
                foreach (var r in rects)
                    if (r.yMin <= mid && mid <= r.yMax) spans.Add(new Vector2(r.xMin, r.xMax));
                spans.Sort((a, b) => a.x.CompareTo(b.x));
                var x = area.xMin;
                foreach (var s in spans)
                {
                    if (s.x > x) Quad(vh, x, y0, s.x, y1);
                    x = Mathf.Max(x, s.y);
                }
                if (x < area.xMax) Quad(vh, x, y0, area.xMax, y1);
            }

            // 구멍 네 모서리를 둥글게 메운다. 구멍 안쪽 모서리 칸에 사분원 밖만 칠한 조각을 붙인다.
            for (var i = 0; i < rects.Count; i++)
            {
                var r = rects[i];
                // 좁혀지는 동안에는 모서리를 크게 둥글려 둥근 창이 오므라들듯 보이게 한다.
                var radius = Mathf.Min(i == narrowing ? Mathf.Lerp(area.height * 0.3f, holeRadius, Focus) : holeRadius, r.width * 0.5f, r.height * 0.5f);
                if (radius <= 0f) continue;
                Corner(vh, i, r.xMin, r.yMin, r.xMin + radius, r.yMin + radius);
                Corner(vh, i, r.xMax, r.yMin, r.xMax - radius, r.yMin + radius);
                Corner(vh, i, r.xMin, r.yMax, r.xMin + radius, r.yMax - radius);
                Corner(vh, i, r.xMax, r.yMax, r.xMax - radius, r.yMax - radius);
            }
        }

        // (outerX, outerY)가 구멍 꼭짓점, (innerX, innerY)가 둥근 모서리 중심이다. UV (0,0)이 꼭짓점, (1,1)이 중심에 온다.
        // 다른 구멍 안에 드는 모서리는 메우지 않는다.
        private void Corner(VertexHelper vh, int index, float outerX, float outerY, float innerX, float innerY)
        {
            for (var i = 0; i < rects.Count; i++)
                if (i != index && rects[i].Contains(new Vector2(outerX, outerY))) return;
            var start = vh.currentVertCount;
            vh.AddVert(new Vector3(outerX, outerY), color, new Vector2(0f, 0f));
            vh.AddVert(new Vector3(outerX, innerY), color, new Vector2(0f, 1f));
            vh.AddVert(new Vector3(innerX, innerY), color, new Vector2(1f, 1f));
            vh.AddVert(new Vector3(innerX, outerY), color, new Vector2(1f, 0f));
            // UI 셰이더는 뒷면을 버리지 않아 감기는 방향을 맞추지 않는다.
            vh.AddTriangle(start, start + 1, start + 2);
            vh.AddTriangle(start + 2, start + 3, start);
        }

        private void Quad(VertexHelper vh, float x0, float y0, float x1, float y1)
        {
            var start = vh.currentVertCount;
            vh.AddVert(new Vector3(x0, y0), color, SolidUv);
            vh.AddVert(new Vector3(x0, y1), color, SolidUv);
            vh.AddVert(new Vector3(x1, y1), color, SolidUv);
            vh.AddVert(new Vector3(x1, y0), color, SolidUv);
            vh.AddTriangle(start, start + 1, start + 2);
            vh.AddTriangle(start + 2, start + 3, start);
        }
    }
}
