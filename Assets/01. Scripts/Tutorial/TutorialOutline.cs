// 튜토리얼에서 옮길 물건 여럿의 둘레에 벽을 뚫고 보이는 외곽선을 그리는 컴포넌트
using System.Collections.Generic;
using Dosirak.Cooking;
using UnityEngine;
using UnityEngine.Rendering;

namespace Dosirak.Tutorial
{
    // 물건 자리를 스텐실에 표시한 뒤, 같은 모양을 여덟 방향으로 몇 픽셀씩 밀어 표시 밖만 칠한다(MoveHighlight와 같은 방식).
    public class TutorialOutline : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [Tooltip("깊이를 보지 않는(ZTest Always) 표시 머티리얼과 외곽선 머티리얼.")]
        [SerializeField] private Material markMaterial;
        [SerializeField] private Material shellMaterial;
        [Tooltip("외곽선 두께(픽셀, 1080p 기준). 화면 높이에 비례해 바뀐다.")]
        [SerializeField] private float width = 4f;
        [Tooltip("눈에 띄어야 하는 대상의 외곽선이 width에서 이 두께까지 커졌다 작아진다(픽셀, 1080p 기준).")]
        [SerializeField] private float pulseWidth = 14f;
        [Tooltip("커졌다 작아지는 빠르기(초당 횟수).")]
        [SerializeField] private float pulseSpeed = 1f;

        private static readonly int OffsetId = Shader.PropertyToID("_Offset");
        private readonly Dictionary<GameObject, List<MeshFilter>> targets = new Dictionary<GameObject, List<MeshFilter>>();
        private bool pulsing;
        private readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[8];

        private void Awake()
        {
            for (var i = 0; i < blocks.Length; i++) blocks[i] = new MaterialPropertyBlock();
        }

        // 물건 자신의 메시만 모은다. 안에 담긴 물건(Item)은 뺀다.
        public void Add(GameObject target, bool pulse = false)
        {
            pulsing = pulse;
            var filters = new List<MeshFilter>(target.GetComponentsInChildren<MeshFilter>());
            var own = target.GetComponent<Item>();
            filters.RemoveAll(f => f.GetComponentInParent<Item>(true) != own);
            targets[target] = filters;
        }

        public void Remove(GameObject target) => targets.Remove(target);

        public void Clear() => targets.Clear();

        private void LateUpdate()
        {
            if (targets.Count == 0) return;
            var wave = pulsing ? 0.5f - 0.5f * Mathf.Cos(Time.unscaledTime * pulseSpeed * Mathf.PI * 2f) : 0f;
            var px = Mathf.Lerp(width, pulseWidth, wave) * Screen.height / 1080f;
            for (var i = 0; i < blocks.Length; i++)
            {
                var angle = i * Mathf.PI / 4f;
                blocks[i].SetVector(OffsetId, new Vector4(Mathf.Cos(angle) * px, Mathf.Sin(angle) * px, 0f, 0f));
            }
            var mark = new RenderParams(markMaterial) { camera = cam, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false };
            var shell = new RenderParams(shellMaterial) { camera = cam, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false };
            foreach (var filters in targets.Values)
            foreach (var f in filters)
            {
                if (f == null || f.sharedMesh == null) continue;
                var matrix = f.transform.localToWorldMatrix;
                for (var s = 0; s < f.sharedMesh.subMeshCount; s++)
                {
                    Graphics.RenderMesh(mark, f.sharedMesh, s, matrix);
                    foreach (var block in blocks)
                    {
                        shell.matProps = block;
                        Graphics.RenderMesh(shell, f.sharedMesh, s, matrix);
                    }
                }
            }
        }
    }
}
