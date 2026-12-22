// 메뉴 하나의 담는 순서, 뚜껑 위에 얹는 소스, 포장 구성(수저 개수)과 판매 가격을 정의하는 데이터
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
        [Tooltip("손님 머리 위 주문 패널에 보이는 메뉴 아이콘.")]
        [SerializeField] private Texture2D icon;
        [Tooltip("[PoC] 판매 가격(원). 손님이 봉투를 받을 때 이 메뉴 하나마다 낸다.")]
        [SerializeField] private int price = 5000;
        [Tooltip("가게가 이 레벨이 되면 손님이 시킨다. 0과 1은 처음부터 시킨다.")]
        [SerializeField] private int unlockLevel;

        public string DisplayName => Loc.Get(nameText);
        public LocalizedString NameText => nameText;
        public IReadOnlyList<ItemData> Steps => steps;
        public IReadOnlyList<ItemCount> Packaging => packaging;
        public ItemData Sauce => sauce;
        public Texture2D Icon => icon;
        public int Price => price;
        public int UnlockLevel => unlockLevel;
    }
}
