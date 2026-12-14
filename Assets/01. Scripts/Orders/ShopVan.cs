// 뒷마당에 세워 둔 사장 차량. 영업을 한 번 시작하고 블라인드를 내렸으면 퇴근(정산)할 수 있다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Orders
{
    public class ShopVan : MonoBehaviour, IInteractable
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private Settlement settlement;
        [Tooltip("다음 날 플레이어가 서 있는 자리. 앞 방향을 바라본다.")]
        [SerializeField] private Transform arrivePoint;

        public Transform ArrivePoint => arrivePoint;

        public string UseLabel => day.CanLeave && !settlement.Busy ? Loc.Get("hint.goHome") : "";

        public void Use()
        {
            if (day.CanLeave) settlement.Begin(this);
        }
    }
}
