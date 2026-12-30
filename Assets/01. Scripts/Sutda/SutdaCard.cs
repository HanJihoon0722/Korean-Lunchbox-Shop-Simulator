// 화투 한 장. 그림 칸을 고르고, 모포와 손 사이를 날아가고 모서리부터 말려 뒤집히는 움직임을 맡는다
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
        [Tooltip("모서리를 말아 올릴 때 휘는 반지름(m, 모델 기준).")]
        [SerializeField] private float curlRadius = 0.014f;
        [Tooltip("끝까지 말았을 때 접히는 선이 모서리에서 들어간 거리(m, 모델 기준).")]
        [SerializeField] private float curlReach = 0.085f;

        private static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");
        private MaterialPropertyBlock block;
        private float fullSize;
        private Mesh mesh;
        private Vector3 size;
        private Vector3[] flat;
        private Vector3[] curled;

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

        private void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        // 뒷면이 보이게 든 패를 오른쪽 아래 모서리부터 보는 쪽으로 만다. 0이면 평평하고 1이면 가장 많이 말린다.
        public void Curl(float amount)
        {
            if (mesh == null)
            {
                mesh = body.GetComponent<MeshFilter>().mesh;
                flat = mesh.vertices;
                size = mesh.bounds.extents;
                curled = new Vector3[flat.Length];
            }
            if (amount <= 0f)
            {
                mesh.vertices = flat;
                mesh.RecalculateNormals();
                return;
            }
            var corner = new Vector3(size.x, 0f, size.z);
            var inward = new Vector3(-0.8f, 0f, -0.6f);
            var crease = amount * curlReach;
            for (var i = 0; i < flat.Length; i++)
            {
                var p = flat[i];
                var lifted = crease - Vector3.Dot(p - corner, inward);
                if (lifted > 0f)
                {
                    // 접히는 선을 넘은 만큼 원통에 감고, 반 바퀴를 넘으면 뒤집힌 채 곧게 편다.
                    var angle = Mathf.Min(lifted / curlRadius, Mathf.PI);
                    var shift = lifted - curlRadius * Mathf.Sin(angle) + Mathf.Max(0f, lifted - Mathf.PI * curlRadius);
                    var thickness = p.y;
                    p += inward * (shift - Mathf.Sin(angle) * thickness);
                    p.y = Mathf.Cos(angle) * thickness - curlRadius * (1f - Mathf.Cos(angle));
                }
                curled[i] = p;
            }
            mesh.vertices = curled;
            mesh.RecalculateNormals();
        }

        // 손에 든 채로 앞면이 보이게 세로 축으로 돌린다. 말린 모서리는 돌면서 펴진다.
        public IEnumerator Turn(float curl, float seconds)
        {
            var from = transform.localRotation;
            for (var t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                var s = Mathf.SmoothStep(0f, 1f, t);
                if (curl > 0f) Curl(curl * (1f - s));
                transform.localRotation = from * Quaternion.AngleAxis(180f * s, Vector3.forward);
                yield return null;
            }
            if (curl > 0f) Curl(0f);
            transform.localRotation = from * Quaternion.AngleAxis(180f, Vector3.forward);
        }

        // 위로 치켜들었다가 점점 빨라지며 자리에 내리친다.
        public IEnumerator Strike(Transform target, Pose offset, float raise, float raiseSeconds, float slapSeconds)
        {
            var from = new Pose(transform.position, transform.rotation);
            var fromSize = Size;
            var land = new Pose(target.position + target.rotation * offset.position, target.rotation * offset.rotation);
            var top = new Pose(Vector3.Lerp(from.position, land.position, 0.25f) + Vector3.up * raise, Quaternion.Slerp(from.rotation, land.rotation, 0.2f));
            transform.SetParent(target, true);
            for (var t = 0f; t < 1f; t += Time.deltaTime / raiseSeconds)
            {
                var s = Mathf.SmoothStep(0f, 1f, t);
                transform.SetPositionAndRotation(Vector3.Lerp(from.position, top.position, s), Quaternion.Slerp(from.rotation, top.rotation, s));
                yield return null;
            }
            for (var t = 0f; t < 1f; t += Time.deltaTime / slapSeconds)
            {
                var s = t * t;
                transform.SetPositionAndRotation(Vector3.Lerp(top.position, land.position, s), Quaternion.Slerp(top.rotation, land.rotation, s));
                Size = Mathf.Lerp(fromSize, 1f, s);
                yield return null;
            }
            transform.SetPositionAndRotation(land.position, land.rotation);
            Size = 1f;
        }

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
