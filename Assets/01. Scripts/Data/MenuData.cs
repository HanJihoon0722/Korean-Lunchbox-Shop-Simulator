// 메뉴 하나의 담는 순서, 뚜껑 위에 얹는 소스와 포장 구성(수저, 물티슈 개수)을 정의하는 데이터
using System;
using System.Collections.Generic;
using Dosirak.Texts;
using UnityEngine.Localization;
using UnityEngine;

namespace Dosirak.Data
{
    [Serializable]
    public struct ItemCount
    {
        [SerializeField] private ItemData item;
        [SerializeField] private int count;

        public ItemData Item => item;
        public int Count => count;
    }

    [CreateAssetMenu(menuName = "Dosirak/Menu")]
    public class MenuData : ScriptableObject
    {
        [SerializeField] private LocalizedString nameText;
        [SerializeField] private List<ItemData> steps = new List<ItemData>();
        [SerializeField] private List<ItemCount> packaging = new List<ItemCount>();
        [Tooltip("뚜껑을 덮은 뒤 뚜껑 위에 얹는 소스. 비워 두면 소스가 없는 메뉴다.")]
        [SerializeField] private ItemData sauce;

        public string DisplayName => Loc.Get(nameText);
        public LocalizedString NameText => nameText;
        public IReadOnlyList<ItemData> Steps => steps;
        public IReadOnlyList<ItemCount> Packaging => packaging;
        public ItemData Sauce => sauce;
    }
}
