// 화투 한 장. 그림 칸을 고르고, 모포와 손 사이를 날아가는 움직임을 맡는다
using System.Collections;
using UnityEngine;

namespace Dosirak.Sutda
{
    public class SutdaCard : MonoBehaviour
    {
        [SerializeField] private Renderer body;
        [Tooltip("앞면 재질이 든 칸 번호.")]
        [SerializeField] private int faceSlot = 2;
        [Tooltip("화투 그림 한 장의 크기와 한 칸의 크기(픽셀).")]
        [SerializeField] private Vector2 sheet = new Vector2(4096f, 4096f);
        [SerializeField] private Vector2 cell = new Vector2(584f, 960f);
        [SerializeField] private int columns = 7;

        private static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");
        private MaterialPropertyBlock block;
        private float fullSize;

        public int Value { get; private set; }

        public void Set(int value)
        {
            Value = value;
            if (block == null) block = new MaterialPropertyBlock();
            var uv = CellRect(value, sheet, cell, columns);
            block.SetVector(BaseMapSt, new Vector4(uv.width, uv.height, uv.x, uv.y));
            body.SetPropertyBlock(block, faceSlot);
        }

        public static Rect CellRect(int index, Vector2 sheet, Vector2 cell, int columns)
        {
            var x = index % columns * cell.x;
            var y = index / columns * cell.y;
            return new Rect(x / sheet.x, 1f - (y + cell.y) / sheet.y, cell.x / sheet.x, cell.y / sheet.y);
        }

        // 모포에서의 크기에 곱할 값. 손에 들면 작아진다.
        private float Size
        {
            get => transform.lossyScale.x / fullSize;
            set => transform.localScale = Vector3.one * (fullSize * value / (transform.parent != null ? transform.parent.lossyScale.x : 1f));
        }

        private void Awake() => fullSize = transform.lossyScale.x;

        // 움직이는 자리(손)까지 낮은 포물선으로 날아가 그 자리에 붙는다. offset은 그 자리에서 본 위치와 방향이다.
        public IEnumerator Fly(Transform target, Pose offset, float size, float seconds, float arc)
        {
            var from = transform.position;
            var start = transform.rotation;
            var fromSize = Size;
            transform.SetParent(target, true);
            for (var t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                var s = 1f - (1f - t) * (1f - t);
                var to = target.position + target.rotation * offset.position;
                transform.SetPositionAndRotation(Vector3.Lerp(from, to, s) + Vector3.up * (Mathf.Sin(s * Mathf.PI) * arc), Quaternion.Slerp(start, target.rotation * offset.rotation, s));
                Size = Mathf.Lerp(fromSize, size, s);
                yield return null;
            }
            transform.SetPositionAndRotation(target.position + target.rotation * offset.position, target.rotation * offset.rotation);
            Size = size;
        }
    }
}
