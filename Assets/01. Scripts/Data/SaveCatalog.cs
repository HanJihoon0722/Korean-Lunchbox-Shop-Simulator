// 저장 파일에 적는 이름(에셋 GUID)과 실제 에셋을 잇는 목록. 물건 종류마다 다시 만들 프리팹도 함께 둔다. 플레이와 빌드 직전에 SaveCatalogBuilder가 저절로 채운다
using System;
using System.Collections.Generic;
using Dosirak.Cooking;
using UnityEngine;

namespace Dosirak.Data
{
    [CreateAssetMenu(menuName = "Dosirak/Save Catalog")]
    public class SaveCatalog : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public string id;
            public ScriptableObject asset;
            [Tooltip("물건 종류(ItemData)만. 이 종류를 다시 만들 때 쓰는 프리팹이다.")]
            public Item prefab;
        }

        [SerializeField] private List<Entry> entries = new List<Entry>();

        private Dictionary<string, Entry> byId;
        private Dictionary<ScriptableObject, string> ids;

        public List<Entry> Entries => entries;

        // 목록에 없으면 null이다.
        public string IdOf(ScriptableObject asset)
        {
            Index();
            return asset != null && ids.TryGetValue(asset, out var id) ? id : null;
        }

        public T Find<T>(string id) where T : ScriptableObject
        {
            Index();
            return !string.IsNullOrEmpty(id) && byId.TryGetValue(id, out var entry) ? entry.asset as T : null;
        }

        public Item PrefabOf(string id)
        {
            Index();
            return !string.IsNullOrEmpty(id) && byId.TryGetValue(id, out var entry) ? entry.prefab : null;
        }

        public IEnumerable<T> All<T>() where T : ScriptableObject
        {
            foreach (var entry in entries)
                if (entry.asset is T asset) yield return asset;
        }

        private void OnEnable() => byId = null;

        private void Index()
        {
            if (byId != null) return;
            byId = new Dictionary<string, Entry>();
            ids = new Dictionary<ScriptableObject, string>();
            foreach (var entry in entries)
            {
                if (entry.asset == null) continue;
                byId[entry.id] = entry;
                ids[entry.asset] = entry.id;
            }
        }
    }
}
