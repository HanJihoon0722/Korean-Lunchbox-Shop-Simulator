// 빌드하기 전에, 실행 중에만 생기는 재질(내려놓기 미리보기의 반투명, 언 음식의 서리빛)과 같은 셰이더 종류의 재질을 저장해 빌드에서 빠지지 않게 하는 빌드 전처리
using System.Collections.Generic;
using System.Linq;
using Dosirak.Player;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Dosirak.EditorTools
{
    public class RuntimeVariantKeeper : IPreprocessBuildWithReport
    {
        // Resources 안에 있으면 씬이 쓰지 않아도 빌드에 들어간다.
        private const string Folder = "Assets/07. Materials/Resources/RuntimeVariants";
        private const string LitShader = "Universal Render Pipeline/Lit";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) => Refresh();

        // 빌드 씬이 쓰는 Lit 재질마다 반투명과 서리빛으로 바꾼 것을 만들어 보고, 없는 키워드 조합만 저장한다. 새로 저장한 개수를 돌려준다.
        public static int Refresh()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var materials = AssetDatabase.GetDependencies(scenes, true)
                .Where(p => p.EndsWith(".mat"))
                .Select(AssetDatabase.LoadAssetAtPath<Material>)
                .Where(m => m != null && m.shader.name == LitShader)
                .ToList();
            var kept = new HashSet<string>(materials.Select(KeyOf));
            System.IO.Directory.CreateDirectory(Folder);
            foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { Folder }))
                kept.Add(KeyOf(AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid))));

            var added = 0;
            foreach (var source in materials)
            {
                added += Keep(PlacementPreview.MakeTransparent(source, 1f), kept);
                var frost = new Material(source);
                frost.EnableKeyword("_EMISSION");
                added += Keep(frost, kept);
            }
            if (added > 0) AssetDatabase.SaveAssets();
            return added;
        }

        private static int Keep(Material material, HashSet<string> kept)
        {
            var key = KeyOf(material);
            if (!kept.Add(key))
            {
                Object.DestroyImmediate(material);
                return 0;
            }
            // 저장할 때 URP가 이 값들을 보고 키워드를 다시 정한다. 맞춰 두지 않으면 켠 키워드가 되돌아간다.
            material.SetFloat("_BlendModePreserveSpecular", material.IsKeywordEnabled("_ALPHAPREMULTIPLY_ON") ? 1f : 0f);
            if (material.IsKeywordEnabled("_EMISSION"))
            {
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                material.SetColor("_EmissionColor", Color.white);
            }
            AssetDatabase.CreateAsset(material, AssetDatabase.GenerateUniqueAssetPath($"{Folder}/M_Variant{key}.mat"));
            return 1;
        }

        private static string KeyOf(Material material) => string.Concat(material.shaderKeywords.OrderBy(k => k, System.StringComparer.Ordinal));
    }
}
