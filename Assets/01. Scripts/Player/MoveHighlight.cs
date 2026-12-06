// 인테리어 모드에서 조준한 기구의 화면 윤곽 둘레에 외곽선을 그리는 컴포넌트
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Placement;
using UnityEngine;

namespace Dosirak.Player
{
    // 기구 자리를 스텐실에 표시한 뒤, 같은 모양을 여덟 방향으로 몇 픽셀씩 밀어 표시 밖만 칠한다.
    public class MoveHighlight : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private FixtureCarrier carrier;
        [SerializeField] private Camera cam;
        [SerializeField] private Material markMaterial;
        [SerializeField] private Material shellMaterial;
        [Tooltip("외곽선 두께(픽셀, 1080p 기준). 화면 높이에 비례해 바뀐다.")]
        [SerializeField] private float width = 3f;

        private static readonly int OffsetId = Shader.PropertyToID("_Offset");
        private readonly List<MeshFilter> filters = new List<MeshFilter>();
        private readonly List<MeshFilter> found = new List<MeshFilter>();
        private readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[8];
        private Movable shown;

        private void Awake()
        {
            for (var i = 0; i < blocks.Length; i++) blocks[i] = new MaterialPropertyBlock();
        }

        private void LateUpdate()
        {
            var target = interactor.InteriorMode && !carrier.IsCarrying ? interactor.Highlighted : null;
            if (target != shown) Collect(target);
            if (shown == null) return;

            var px = width * Screen.height / 1080f;
            for (var i = 0; i < blocks.Length; i++)
            {
                var angle = i * Mathf.PI / 4f;
                blocks[i].SetVector(OffsetId, new Vector4(Mathf.Cos(angle) * px, Mathf.Sin(angle) * px, 0f, 0f));
            }
            var mark = new RenderParams(markMaterial) { camera = cam, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            var shell = new RenderParams(shellMaterial) { camera = cam, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            foreach (var f in filters)
            {
                if (f == null || f.sharedMesh == null) continue;
                var mesh = f.sharedMesh;
                var matrix = f.transform.localToWorldMatrix;
                for (var s = 0; s < mesh.subMeshCount; s++)
                {
                    Graphics.RenderMesh(mark, mesh, s, matrix);
                    foreach (var block in blocks)
                    {
                        shell.matProps = block;
                        Graphics.RenderMesh(shell, mesh, s, matrix);
                    }
                }
            }
        }

        // 기구 자신의 메시만 모은다. 담긴 물건(Item)과 올려 둔 다른 기구, 꺼진 렌더러는 뺀다.
        private void Collect(Movable target)
        {
            shown = target;
            filters.Clear();
            if (target == null) return;
            target.GetComponentsInChildren(false, found);
            foreach (var f in found)
            {
                if (f.GetComponentInParent<Item>(true) != null || f.GetComponentInParent<Movable>(true) != target) continue;
                if (!f.TryGetComponent<MeshRenderer>(out var r) || !r.enabled) continue;
                filters.Add(f);
            }
        }
    }
}
