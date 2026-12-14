// 그날 판 메뉴와 개수, 번 돈, 쓴 돈을 모으고 다음 날이 되면 비우는 하루 장부
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Shop;
using UnityEngine;

namespace Dosirak.Orders
{
    public class DayLedger : MonoBehaviour
    {
        [SerializeField] private Wallet wallet;
        [SerializeField] private BusinessDay day;

        // 처음 팔린 순서대로의 메뉴와 개수.
        private readonly List<MenuData> menus = new List<MenuData>();
        private readonly Dictionary<MenuData, int> counts = new Dictionary<MenuData, int>();

        public IReadOnlyList<MenuData> Menus => menus;
        public int Earned { get; private set; }
        public int Spent { get; private set; }
        public int Profit => Earned - Spent;

        public int CountOf(MenuData menu) => counts.TryGetValue(menu, out var count) ? count : 0;

        private void OnEnable()
        {
            wallet.Earned += OnEarned;
            wallet.Spent += OnSpent;
            day.DayStarted += Clear;
        }

        private void OnDisable()
        {
            wallet.Earned -= OnEarned;
            wallet.Spent -= OnSpent;
            day.DayStarted -= Clear;
        }

        // 손님이 메뉴 하나를 받았다. 값을 받고 판매 개수를 센다.
        public void RecordSale(MenuData menu)
        {
            if (!counts.ContainsKey(menu))
            {
                menus.Add(menu);
                counts[menu] = 0;
            }
            counts[menu]++;
            wallet.Earn(menu.Price);
        }

        private void OnEarned(int amount) => Earned += amount;
        private void OnSpent(int amount) => Spent += amount;

        private void Clear()
        {
            menus.Clear();
            counts.Clear();
            Earned = 0;
            Spent = 0;
        }
    }
}
