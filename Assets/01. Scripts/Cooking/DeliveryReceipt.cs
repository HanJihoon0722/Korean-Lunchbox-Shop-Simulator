// 포스기에서 배달 주문을 수락하면 나오는 영수증. 번호와 앱 이름을 겉면에 크게 쓰고, 조준하면 어떤 주문인지 설명 패널에 보인다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using TMPro;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class DeliveryReceipt : MonoBehaviour
    {
        [Tooltip("겉면에 크게 쓰는 영수증 번호 글자.")]
        [SerializeField] private TMP_Text numberText;
        [Tooltip("겉면 위쪽에 쓰는 배달 앱 이름 글자.")]
        [SerializeField] private TMP_Text appText;

        private readonly List<MenuData> menus = new List<MenuData>();

        // 배달 기사의 번호와 같다. 이 번호의 기사만 이 영수증을 붙인 봉투를 가져간다.
        public int Number { get; private set; }
        public string AppName { get; private set; } = "";
        public IReadOnlyList<MenuData> Menus => menus;
        public string Title => Loc.Get("receipt.title", Number);

        public void Fill(int number, string appName, IReadOnlyList<MenuData> orderMenus)
        {
            Number = number;
            AppName = appName;
            menus.Clear();
            menus.AddRange(orderMenus);
            if (numberText != null) numberText.text = number.ToString();
            if (appText != null) appText.text = appName;
        }

        // 이름 자리에 "영수증 3번", 줄마다 주문 메뉴, 메모에 앱 이름을 보인다.
        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Title;
            foreach (var menu in menus) sheet.AddRow(menu.Icon, menu.DisplayName);
            sheet.Note = AppName;
        }
    }
}
