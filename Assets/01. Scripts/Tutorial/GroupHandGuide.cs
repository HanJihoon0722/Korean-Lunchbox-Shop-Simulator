// 처음 온 일반 단체 손님의 몸에 테두리를 두르고 화살표 패널을 띄워, 봉투를 들고 직접 건넨다는 것을 알려 주는 컴포넌트. 봉투 하나를 건네면 다시 나오지 않는다
using Dosirak.Orders;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class GroupHandGuide : MonoBehaviour
    {
        [SerializeField] private CustomerSpawner spawner;
        [SerializeField] private TutorialMarker marker;
        [SerializeField] private TutorialOutline outline;
        [Tooltip("PC 화면을 보는 동안은 안내를 숨긴다.")]
        [SerializeField] private PcDesktop desktop;
        [Tooltip("불 끄는 안내가 떠 있는 동안은 기다린다. 같은 화살표를 쓴다.")]
        [SerializeField] private FireGuide fire;
        [Tooltip("손님 발밑에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float markHeight = 1.3f;

        private OrderCustomer guest;
        private int ordered;
        private bool showing;
        private bool taught;

        // 직접 건네는 법을 이미 알려 줬는지. 저장하고 되돌린다.
        public bool Taught { get => taught; set => taught = value; }

        private void OnEnable() => spawner.Spawned += OnSpawned;
        private void OnDisable() => spawner.Spawned -= OnSpawned;

        private void OnSpawned(OrderCustomer customer)
        {
            if (taught || !customer.IsGroup) return;
            guest = customer;
            ordered = customer.Order.Count;
        }

        private void Update()
        {
            if (!fire.Showing && guest != null && guest.IsWaiting && guest.Order.Count == ordered)
            {
                if (!showing)
                {
                    marker.Show(guest.transform, Loc.Get("group.handOver"), markHeight);
                    outline.Add(guest.gameObject, true);
                    showing = true;
                }
                marker.SetVisible(!desktop.IsOn);
                outline.enabled = !desktop.IsOn;
                return;
            }
            if (!showing) return;
            showing = false;
            marker.Hide();
            outline.Clear();
            // 시간이 다 되어 떠났으면 다음 단체 손님 때 다시 알려 준다.
            taught = guest != null && guest.Order.Count != ordered;
        }
    }
}
