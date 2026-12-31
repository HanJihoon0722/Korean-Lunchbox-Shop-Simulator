// 내려놓을 자리에 든 물건의 모양과 색을 그대로 복제해 반투명하게 미리 보여 주는 컴포넌트
using System.Collections.Generic;
using UnityEngine;
using Dosirak.Cooking;
using UnityEngine.Rendering;

namespace Dosirak.Player
{
    public class PlacementPreview : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float alpha = 0.35f;
        [Tooltip("작업대에 홈을 팔 자리의 진하기. 물건보다 진하게 해 어디에 맞춰졌는지 잘 보이게 한다.")]
        [SerializeField, Range(0f, 1f)] private float wellAlpha = 0.75f;
        // 놓을 수 없는 자리에서 미리보기에 입히는 색(알파 포함).
        [SerializeField] private Color blockedColor = new Color(1f, 0.15f, 0.1f, 0.45f);
        [Tooltip("깊이만 먼저 그리는 재질(Dosirak/DepthOnly). 미리보기에서 앞면에 가려진 안쪽(내솥 속 쌀 등)이 비쳐 보이지 않게 한다.")]
        [SerializeField] private Material depthMaterial;

        private Transform root;
        private Transform source;
        private int sourceRendererCount;
        // 봉투에 붙인 영수증을 보인 면(봉투 기준). 없으면 0이다.
        private Vector3 receiptSide;
        // 렌더러마다 복제한 모델. 비닐봉투처럼 든 채로 모델이 바뀌면(빈 봉투에 담기) 다시 만든다.
        private readonly List<Mesh> sourceMeshes = new List<Mesh>();
        private readonly List<MeshRenderer> renderers = new List<MeshRenderer>();
        // 렌더러마다 복제한 것(renderers와 같은 순서). 모델이 없어 복제하지 않은 자리는 null이다.
        private readonly List<Transform> ghosts = new List<Transform>();
        private readonly List<Material> materials = new List<Material>();
        // materials의 원래 색. 빨간색에서 되돌릴 때 쓴다.
        private readonly List<Color> colors = new List<Color>();
        private bool shownBlocked;
        // 깊이를 쓰지 않는 깊이 재질. 모델의 투명한 면 자리를 채운다.
        private Material noDepthMaterial;

        // 켜져 있으면 놓을 수 없는 자리에서 빨간 실루엣 대신 실루엣을 숨긴다(빨간 미리보기 이전 방식). LegacyNoRedPreviewMode가 켠다.
        public static bool HideBlocked;

        // target은 놓을 대상의 루트(물건 또는 기구)다. 자식으로 딸린 것까지 함께 보여 준다. blocked면 놓을 수 없는 자리라 빨갛게 보인다. well이면 작업대에 팔 홈이라 진하게 보인다.
        public void Show(Transform target, Pose pose, bool blocked = false, bool well = false)
        {
            // 옛 방식(LegacyNoRedPreviewMode가 있는 씬)은 놓을 수 없으면 빨갛게 보이지 않고 실루엣이 사라진다.
            if (blocked && HideBlocked)
            {
                Hide();
                return;
            }
            if (root == null) root = new GameObject("내려놓기 미리보기").transform;
            CollectVisibleRenderers(target);
            // 대상이 바뀌거나 봉지 안 내용물처럼 보이는 렌더러 수가 바뀌면 다시 만든다.
            // 봉투에 붙인 영수증은 놓을 자리에서 플레이어 쪽을 보는 면에 보인다. 그 면이 바뀌어도 다시 만든다.
            var side = target.TryGetComponent<TakeoutBag>(out var bag) && bag.Receipt != null ? TakeoutBag.SideToPlayer(pose) : Vector3.zero;
            var sideChanged = side != receiptSide;
            receiptSide = side;
            if (sideChanged || target != source || renderers.Count != sourceRendererCount || MeshesChanged(target)) Rebuild(target, well ? wellAlpha : alpha);
            // 상자 날개처럼 모델은 그대로고 자리만 움직이는 부품이 있어 매번 맞춘다.
            target.TryGetComponent<TakeoutBag>(out var heldBag);
            for (var i = 0; i < ghosts.Count; i++)
                if (ghosts[i] != null) MatchPart(ghosts[i], renderers[i], target, heldBag);
            if (blocked != shownBlocked) Tint(blocked);
            root.SetPositionAndRotation(pose.position, pose.rotation);
            root.gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (root != null) root.gameObject.SetActive(false);
        }

        // 숨겨 둔 가구(forceRenderingOff)도 복제한다. 꺼진 렌더러(봉지 안 내용물 등)만 뺀다.
        private void CollectVisibleRenderers(Transform target)
        {
            target.GetComponentsInChildren(false, renderers);
            renderers.RemoveAll(r => !r.enabled);
        }

        private bool MeshesChanged(Transform target)
        {
            target.TryGetComponent<TakeoutBag>(out var bag);
            for (var i = 0; i < renderers.Count; i++)
                if (MeshFor(renderers[i], bag) != sourceMeshes[i]) return true;
            return false;
        }

        // 손에 든 빈 비닐봉투는 세운 모양이라, 놓았을 때의 눕힌 모양으로 그린다.
        private static Mesh MeshFor(Renderer r, TakeoutBag bag)
        {
            var filter = r.GetComponent<MeshFilter>();
            if (filter == null) return null;
            return bag != null && bag.TryGetPlacedMesh(filter, out var placed) ? placed : filter.sharedMesh;
        }

        private void Rebuild(Transform target, float opacity)
        {
            Clear();
            sourceMeshes.Clear();
            target.TryGetComponent<TakeoutBag>(out var bag);
            foreach (var r in renderers)
            {
                var mesh = MeshFor(r, bag);
                sourceMeshes.Add(mesh);
                if (mesh == null)
                {
                    ghosts.Add(null);
                    continue;
                }

                var go = new GameObject(r.name);
                go.transform.SetParent(root, false);
                ghosts.Add(go.transform);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var ghost = go.AddComponent<MeshRenderer>();
                ghost.shadowCastingMode = ShadowCastingMode.Off;
                ghost.receiveShadows = false;
                var sourceMaterials = r.sharedMaterials;
                var ghostMaterials = new Material[sourceMaterials.Length];
                for (var i = 0; i < sourceMaterials.Length; i++)
                {
                    ghostMaterials[i] = MakeTransparent(sourceMaterials[i], opacity);
                    materials.Add(ghostMaterials[i]);
                    colors.Add(ghostMaterials[i].GetColor("_BaseColor"));
                }
                ghost.sharedMaterials = ghostMaterials;
                if (depthMaterial != null) AddDepthPrime(go.transform, mesh, sourceMaterials);
            }
            source = target;
            sourceRendererCount = renderers.Count;
            shownBlocked = false;
        }

        // 복제한 부품을 대상 기준의 지금 자리, 방향, 크기에 맞춘다.
        private void MatchPart(Transform t, Renderer r, Transform target, TakeoutBag bag)
        {
            var toItem = Quaternion.Inverse(target.rotation);
            // 미리보기 루트는 크기 배율이 1이다. 대상 루트에 배율이 걸린 상자(냉장고 임시 상자 등)도 실제 크기로 보이도록
            // 위치는 배율 없이 회전만 되돌리고, 크기는 렌더러의 실제 크기(lossyScale)를 그대로 쓴다.
            t.localPosition = toItem * (r.transform.position - target.position);
            t.localRotation = toItem * r.transform.rotation;
            t.localScale = r.transform.lossyScale;
            if (receiptSide == Vector3.zero || !r.transform.IsChildOf(bag.Receipt.transform)) return;
            var receipt = bag.Receipt.transform;
            var at = bag.ReceiptPose(receiptSide);
            var back = Quaternion.Inverse(receipt.rotation);
            t.localPosition = at.position + at.rotation * (back * (r.transform.position - receipt.position));
            t.localRotation = at.rotation * (back * r.transform.rotation);
        }

        private static bool IsTransparent(Material m) => m != null && m.HasProperty("_Surface") && m.GetFloat("_Surface") > 0.5f;

        // 그림 모양대로 오려 그리는 재질(택배 상자의 취급주의 인쇄). 깊이를 쓰면 오려 낸 자리까지 뒤의 종이를 가린다.
        private static bool IsCutout(Material m) => m != null && m.HasProperty("_AlphaClip") && m.GetFloat("_AlphaClip") > 0.5f;

        // 같은 메시를 깊이만 먼저 그려, 반투명 면은 맨 앞 면만 보이게 한다.
        // 원래 투명한 면(봉지 필름, 워머 유리)은 깊이를 쓰지 않는다. 쓰면 안에 든 것이 가려진다. 한 모델에 섞여 있으면 그 면만 뺀다.
        private void AddDepthPrime(Transform ghost, Mesh mesh, Material[] sourceMaterials)
        {
            if (System.Array.TrueForAll(sourceMaterials, IsTransparent)) return;
            if (noDepthMaterial == null)
            {
                noDepthMaterial = new Material(depthMaterial);
                noDepthMaterial.SetFloat("_ZWrite", 0f);
            }
            var go = new GameObject("깊이");
            go.transform.SetParent(ghost, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            var depth = new Material[sourceMaterials.Length];
            for (var i = 0; i < depth.Length; i++) depth[i] = IsTransparent(sourceMaterials[i]) || IsCutout(sourceMaterials[i]) ? noDepthMaterial : depthMaterial;
            r.sharedMaterials = depth;
        }

        private void Tint(bool blocked)
        {
            for (var i = 0; i < materials.Count; i++) materials[i].SetColor("_BaseColor", blocked ? blockedColor : colors[i]);
            shownBlocked = blocked;
        }

        // URP Lit 재질을 복제해 투명(알파 블렌드)으로 바꾸고 알파만 낮춘다. 색과 텍스처는 그대로다.
        // 바닥재와 벽지 미리보기(FinishPainter)도 쓴다.
        public static Material MakeTransparent(Material original, float alpha)
        {
            var m = new Material(original);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            // 오려 그리는 재질은 알파를 낮추면 통째로 오려져 사라지므로, 오리지 않고 텍스처의 투명도대로 섞는다.
            m.SetFloat("_AlphaClip", 0f);
            m.SetFloat("_AlphaToMask", 0f);
            m.DisableKeyword("_ALPHATEST_ON");
            // 투명 재질에서는 텍스처 알파가 투명도라 매끄러움으로 읽지 않는다(URP의 규칙과 같다).
            m.DisableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetShaderPassEnabled("DepthOnly", false);
            m.SetShaderPassEnabled("ShadowCaster", false);
            var color = m.GetColor("_BaseColor");
            color.a = alpha;
            m.SetColor("_BaseColor", color);
            return m;
        }

        private void Clear()
        {
            if (root != null)
                for (var i = root.childCount - 1; i >= 0; i--) Destroy(root.GetChild(i).gameObject);
            foreach (var m in materials) Destroy(m);
            materials.Clear();
            colors.Clear();
            ghosts.Clear();
            source = null;
        }

        private void OnDestroy()
        {
            Clear();
            if (noDepthMaterial != null) Destroy(noDepthMaterial);
            if (root != null) Destroy(root.gameObject);
        }
    }
}
