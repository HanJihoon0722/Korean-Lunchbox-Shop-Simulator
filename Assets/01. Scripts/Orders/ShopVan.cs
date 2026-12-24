// 뒷마당에 세워 둔 사장 차량. 영업을 한 번 시작하고 블라인드를 내렸으면 퇴근(정산)할 수 있고, 아니면 설명 패널에 이유를 보인다. 스토리 단체를 배달하는 날에는 짐칸(VanCargo)에 봉투를 싣고 배달을 나간다
using Dosirak.Cooking;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.Localization;

namespace Dosirak.Orders
{
    public class ShopVan : MonoBehaviour, IInteractable, IInfoSource, IItemReceiver
    {
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.van");
        [SerializeField] private BusinessDay day;
        [SerializeField] private Settlement settlement;
        [Tooltip("스토리 단체 주문. 비우면(메인 씬) 퇴근만 한다.")]
        [SerializeField] private StoryGroup story;
        [Tooltip("배달날의 짐칸. 차 몸통을 눌러도 여기에 실린다.")]
        [SerializeField] private VanCargo cargo;
        [Tooltip("다음 날 플레이어가 서 있는 자리. 앞 방향을 바라본다.")]
        [SerializeField] private Transform arrivePoint;

        public Transform ArrivePoint => arrivePoint;
        private bool Delivering => story != null && story.IsDeliveryDay;

        // 퇴근할 수 없을 때도 안내는 보이고, 패널이 흐려져 쓸 수 없다는 것을 알린다.
        public string UseLabel => settlement.Busy ? "" : Loc.Get(Delivering ? "hint.depart" : "hint.goHome");

        public void Use()
        {
            if (Delivering) story.Depart(this);
            else if (day.CanLeave) settlement.Begin(this);
        }

        public bool CanReceive(Item item) => Delivering && cargo.CanReceive(item);

        public void Receive(Item item) => cargo.Receive(item);

        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get(nameText);
            if (Delivering)
            {
                var order = story.Active;
                sheet.AddRow(order.Menu.Icon, order.Menu.DisplayName, $"{story.Loaded}/{order.Count}");
                sheet.Note = story.Missing > 0 ? Loc.Get("van.missing", story.Missing) : Loc.Get(story.HandsFree ? "van.ready" : "van.handsFull");
                return;
            }
            if (day.CanLeave) return;
            sheet.Disabled = true;
            sheet.Note = Loc.Get(!day.Started ? "van.notOpened" : day.LeaveBlocked ? "van.locked" : "van.notClosed");
        }
    }
}
