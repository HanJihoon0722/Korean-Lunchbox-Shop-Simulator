// 모포 위의 화투 한 장. 그림 칸을 고르고, 날아가고 뒤집히는 움직임을 맡는다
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
        [SerializeField] private Vector2 sheet = new Vector2(2048f, 2048f);
        [SerializeField] private Vector2 cell = new Vector2(292f, 450f);
        [SerializeField] private int columns = 7;

        private static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");
        private MaterialPropertyBlock block;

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

        // to까지 낮은 포물선으로 날아간다.
        public IEnumerator Fly(Vector3 to, Quaternion rotation, float seconds, float arc)
        {
            var from = transform.position;
            var start = transform.rotation;
            for (var t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                var s = 1f - (1f - t) * (1f - t);
                transform.SetPositionAndRotation(Vector3.Lerp(from, to, s) + Vector3.up * (Mathf.Sin(s * Mathf.PI) * arc), Quaternion.Slerp(start, rotation, s));
                yield return null;
            }
            transform.SetPositionAndRotation(to, rotation);
        }

        // 긴 변을 축으로 들어 올리며 뒤집는다.
        public IEnumerator Flip(float seconds, float lift)
        {
            var from = transform.position;
            var start = transform.rotation;
            for (var t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                var s = Mathf.SmoothStep(0f, 1f, t);
                transform.SetPositionAndRotation(from + Vector3.up * (Mathf.Sin(s * Mathf.PI) * lift), start * Quaternion.AngleAxis(180f * s, Vector3.forward));
                yield return null;
            }
            transform.SetPositionAndRotation(from, start * Quaternion.AngleAxis(180f, Vector3.forward));
        }
    }
}
