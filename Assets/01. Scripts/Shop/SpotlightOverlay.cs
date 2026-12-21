// 화면을 어둡게 덮되 강조할 자리(RectTransform들)만 사각 구멍을 뚫어 원래 밝기로 남기는 UI 그림
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Shop
{
    public class SpotlightOverlay : Graphic
    {
        [Tooltip("구멍을 대상보다 넓힐 거리(캔버스 단위). 음수면 좁힌다.")]
        [SerializeField] private float holePadding = 4f;

        private readonly List<RectTransform> holes = new List<RectTransform>();
        private readonly List<Rect> rects = new List<Rect>();
        private readonly List<float> ys = new List<float>();
        private readonly List<Vector2> spans = new List<Vector2>();
        private readonly Vector3[] corners = new Vector3[4];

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
            foreach (var hole in holes)
            {
                if (hole == null || !hole.gameObject.activeInHierarchy) continue;
                hole.GetWorldCorners(corners);
                var min = (Vector2)rectTransform.InverseTransformPoint(corners[0]);
                var max = (Vector2)rectTransform.InverseTransformPoint(corners[2]);
                var r = Rect.MinMaxRect(Mathf.Min(min.x, max.x) - holePadding, Mathf.Min(min.y, max.y) - holePadding,
                    Mathf.Max(min.x, max.x) + holePadding, Mathf.Max(min.y, max.y) + holePadding);
                r = Rect.MinMaxRect(Mathf.Max(r.xMin, area.xMin), Mathf.Max(r.yMin, area.yMin), Mathf.Min(r.xMax, area.xMax), Mathf.Min(r.yMax, area.yMax));
                if (r.width > 0f && r.height > 0f) rects.Add(r);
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
        }

        private void Quad(VertexHelper vh, float x0, float y0, float x1, float y1)
        {
            var start = vh.currentVertCount;
            vh.AddVert(new Vector3(x0, y0), color, Vector2.zero);
            vh.AddVert(new Vector3(x0, y1), color, Vector2.zero);
            vh.AddVert(new Vector3(x1, y1), color, Vector2.zero);
            vh.AddVert(new Vector3(x1, y0), color, Vector2.zero);
            vh.AddTriangle(start, start + 1, start + 2);
            vh.AddTriangle(start + 2, start + 3, start);
        }
    }
}
