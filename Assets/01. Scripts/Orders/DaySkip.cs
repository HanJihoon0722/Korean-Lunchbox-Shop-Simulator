// 개발자 패널의 하루 스킵. 그날 올 주문(방문, 배달, 단체 전화, 스토리 단체)을 모두 해낸 것으로 치고 돈, 별점, 경험치를 얻은 뒤 다음 날로 넘어간다. 재료는 쓰지 않는다
using Dosirak.Cooking;
using Dosirak.Shop;
using UnityEngine;

namespace Dosirak.Orders
{
    public class DaySkip : MonoBehaviour
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private CustomerSpawner spawner;
        [SerializeField] private PosTerminal pos;
        [SerializeField] private GroupPhone phone;
        [SerializeField] private StoryGroup story;
        [SerializeField] private DayLedger ledger;
        [SerializeField] private ShopReputation reputation;
        [SerializeField] private Settlement settlement;
        [SerializeField] private ShopVan van;

        public int Day => day.Day;
        public bool Ready => story.CanSkip && !phone.Busy;

        public void Skip()
        {
            if (!Ready) return;
            if (story.IsDeliveryDay) story.SkipDelivery();
            else
            {
                var call = phone.SkipCall();
                if (call.count > 0) Sell(call.menu, call.count, true);
                if (pos.Ringing)
                {
                    foreach (var menu in pos.Menus) ledger.RecordSale(menu);
                    reputation.RecordSuccess(false);
                }
                foreach (var order in spawner.TakeAllOrders())
                {
                    foreach (var menu in order.menus) ledger.RecordSale(menu);
                    reputation.RecordSuccess(order.group);
                }
            }
            // 켜 둔 튀김기와 화구 때문에 다음 날 불이 나지 않게 끈다.
            foreach (var fryer in FindObjectsByType<FryerOil>(FindObjectsInactive.Exclude))
                if (fryer.PowerOn) fryer.Use();
            foreach (var stove in FindObjectsByType<GasStove>(FindObjectsInactive.Exclude)) stove.TurnOff();
            if (day.BlindUp) day.ToggleBlind();
            settlement.LeaveNow(van);
        }

        private void Sell(Data.MenuData menu, int count, bool group)
        {
            for (var i = 0; i < count; i++) ledger.RecordSale(menu);
            reputation.RecordSuccess(group);
        }
    }
}
