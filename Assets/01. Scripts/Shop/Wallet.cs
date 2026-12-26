// 가진 돈을 들고 벌고 쓰는 일을 맡는 컴포넌트. 씬에 하나 둔다
using System;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Shop
{
    public class Wallet : MonoBehaviour
    {
        [SerializeField] private int startMoney = 1000000;

        public int Money { get; private set; }
        public event Action Changed;
        // 벌거나 쓴 금액.
        public event Action<int> Earned;
        public event Action<int> Spent;

        private void Awake() => Money = startMoney;

        // 저장한 돈을 되돌린다. 번 돈으로 세지 않는다.
        public void Restore(int money)
        {
            Money = money;
            Changed?.Invoke();
        }

        public bool TrySpend(int amount)
        {
            if (amount > Money) return false;
            Money -= amount;
            Changed?.Invoke();
            Spent?.Invoke(amount);
            return true;
        }

        public void Earn(int amount)
        {
            if (amount <= 0) return;
            Money += amount;
            Changed?.Invoke();
            Earned?.Invoke(amount);
        }

        public static string Format(int won) => Loc.Get("money", won);
    }
}
