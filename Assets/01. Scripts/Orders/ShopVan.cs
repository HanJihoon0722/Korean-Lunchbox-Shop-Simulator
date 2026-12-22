// 뒷마당에 세워 둔 사장 차량. 영업을 한 번 시작하고 블라인드를 내렸으면 퇴근(정산)할 수 있고, 아니면 설명 패널에 이유를 보인다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.Localization;

namespace Dosirak.Orders
{
    public class ShopVan : MonoBehaviour, IInteractable, IInfoSource
    {
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.van");
        [SerializeField] private BusinessDay day;
        [SerializeField] private Settlement settlement;
        [Tooltip("다음 날 플레이어가 서 있는 자리. 앞 방향을 바라본다.")]
        [SerializeField] private Transform arrivePoint;

        public Transform ArrivePoint => arrivePoint;

        // 퇴근할 수 없을 때도 안내는 보이고, 패널이 흐려져 쓸 수 없다는 것을 알린다.
        public string UseLabel => settlement.Busy ? "" : Loc.Get("hint.goHome");

        public void Use()
        {
            if (day.CanLeave) settlement.Begin(this);
        }

        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get(nameText);
            if (day.CanLeave) return;
            sheet.Disabled = true;
            sheet.Note = Loc.Get(!day.Started ? "van.notOpened" : day.LeaveBlocked ? "van.locked" : "van.notClosed");
        }
    }
}
