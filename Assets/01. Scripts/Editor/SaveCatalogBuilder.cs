// 플레이와 빌드 직전에 저장 목록(SaveCatalog)을 모든 물건, 상품, 메뉴, 바닥재, 스토리 데이터로 다시 채우는 에디터 도우미. 새 데이터를 더해도 따로 할 일이 없다
using System.Collections.Generic;
using System.Linq;
using Dosirak.Cooking;
using Dosirak.Data;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Dosirak.EditorTools
{
    [InitializeOnLoad]
    public class SaveCatalogBuilder : IPreprocessBuildWithReport
    {
        static SaveCatalogBuilder() => EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.ExitingEditMode) Refresh();
        };

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) => Refresh();

        [MenuItem("Dosirak/저장 목록 다시 채우기")]
        public static void Refresh()
        {
            var guid = AssetDatabase.FindAssets("t:SaveCatalog").FirstOrDefault();
            if (guid == null) return;
            var catalog = AssetDatabase.LoadAssetAtPath<SaveCatalog>(AssetDatabase.GUIDToAssetPath(guid));
            var prefabs = Prefabs();
            var entries = new List<SaveCatalog.Entry>();
            foreach (var type in new[] { nameof(ItemData), nameof(ShopItemData), nameof(MenuData), nameof(FinishData), nameof(StoryOrderData) })
                foreach (var id in AssetDatabase.FindAssets($"t:{type}", new[] { "Assets/02. Data" }).Distinct().OrderBy(g => g))
                {
                    var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(id));
                    entries.Add(new SaveCatalog.Entry { id = id, asset = asset, prefab = asset is ItemData item && prefabs.TryGetValue(item, out var prefab) ? prefab : null });
                }
            if (entries.SequenceEqual(catalog.Entries)) return;
            catalog.Entries.Clear();
            catalog.Entries.AddRange(entries);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssetIfDirty(catalog);
        }

        // 물건 종류마다 다시 만들 프리팹. 상점에서 오는 것은 상품이 정한 프리팹, 나머지는 그 종류를 가진 프리팹이다.
        private static Dictionary<ItemData, Item> Prefabs()
        {
            var result = new Dictionary<ItemData, Item>();
            void Add(ItemData kind, Item prefab)
            {
                if (kind != null && prefab != null && !result.ContainsKey(kind)) result[kind] = prefab;
            }
            foreach (var id in AssetDatabase.FindAssets("t:ShopItemData"))
            {
                var product = AssetDatabase.LoadAssetAtPath<ShopItemData>(AssetDatabase.GUIDToAssetPath(id));
                Add(product.BagKind, product.BagPrefab);
                Add(product.FillKind, product.PiecePrefab);
                if (product.FillKind != null) Add(product.FillKind.SlicedResult, product.PiecePrefab);
            }
            foreach (var id in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/03. Prefabs" }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(id));
                if (!prefab.TryGetComponent<Item>(out var item)) continue;
                Add(item.Data, item);
                // 구운 고기는 상점에 없고 팬이 만든다.
                if (prefab.TryGetComponent<FryPan>(out var pan))
                {
                    var cooked = new SerializedObject(pan);
                    Add(cooked.FindProperty("cookedKind").objectReferenceValue as ItemData, cooked.FindProperty("piecePrefab").objectReferenceValue as Item);
                }
                // 식용유 통은 비우거나 뺀 기름을 담으면 종류만 바뀐다.
                if (!prefab.TryGetComponent<OilCan>(out var can)) continue;
                var fields = new SerializedObject(can);
                Add(fields.FindProperty("emptyKind").objectReferenceValue as ItemData, item);
                Add(fields.FindProperty("usedKind").objectReferenceValue as ItemData, item);
            }
            return result;
        }
    }
}
