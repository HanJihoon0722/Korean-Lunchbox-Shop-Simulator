// 튜토리얼 8단계(배달 주문)의 진행을 살핀다. 포스기에 치킨마요 하나짜리 배달 주문을 띄우고, 수락, 만들기, 영수증 붙이기, 픽업대에 올리기까지 다음 할 일을 정한다. 봉투를 올리면 기사가 바로 나타나고, 가져가면 끝난다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Orders;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialDeliver : TutorialTask
    {
        [Tooltip("주문할 메뉴를 정한 5단계와, 단계를 스킵할 때 봉투를 만들 7단계.")]
        [SerializeField] private TutorialOpen open;
        [SerializeField] private TutorialPack pack;
        [SerializeField] private PosTerminal pos;
        [SerializeField] private CustomerSpawner spawner;
        [Tooltip("배달 칸 줄. 봉투를 올릴 픽업대다.")]
        [SerializeField] private CounterLane pickup;
        [Tooltip("기사가 이 카메라에 보이지 않는 가장 가까운 길에서 나타난다.")]
        [SerializeField] private Camera eye;
        [Tooltip("앞 손님을 보낸 뒤, 또는 주문을 거절한 뒤 배달 주문이 들어올 때까지(초).")]
        [SerializeField] private float orderSeconds = 6f;
        [Tooltip("포스기와 픽업대에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float posHeight = 0.4f;
        [SerializeField] private float pickupHeight = 0.2f;

        private readonly Goal[] goals = new Goal[4];
        private OrderCustomer rider;
        private TakeoutBag bag;
        private float ringAt;
        private bool delivered;

        private bool HasFood => bag != null;
        private bool HasReceipt => bag != null && rider != null && bag.Receipt != null && bag.Receipt.Number == rider.Number;

        // 이 기사의 영수증을 붙인 봉투가 배달 칸 상판에 놓였는지.
        public bool OnPickup => HasReceipt && bag.KeepFoodsWarm;

        public Transform Pickup => pickup.DropZone;

        public override bool Finished => delivered;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.deliver.row.accept", delivered || rider != null);
                goals[1] = One("tutorial.deliver.row.make", delivered || (rider != null && HasFood));
                goals[2] = One("tutorial.deliver.row.receipt", delivered || HasReceipt);
                goals[3] = One("tutorial.deliver.row.put", delivered || OnPickup);
                return goals;
            }
        }

        public void Begin()
        {
            ringAt = Time.time + orderSeconds;
            pos.Patient = true;
            spawner.Spawned += OnSpawned;
        }

        // 튜토리얼이 끝났거나 건너뛰었을 때 부른다.
        public void End()
        {
            spawner.Spawned -= OnSpawned;
            pos.Patient = false;
            if (rider == null) return;
            rider.Patient = false;
            rider.HoldDispatch = false;
        }

        private void OnDestroy()
        {
            if (spawner != null) spawner.Spawned -= OnSpawned;
        }

        private void OnSpawned(OrderCustomer customer)
        {
            if (rider != null || !customer.IsDelivery || customer.Order.Count != 1 || customer.Order[0] != open.Menu) return;
            rider = customer;
            customer.Patient = true;
            customer.HoldDispatch = true;
            customer.Finished += OnFinished;
        }

        private void OnFinished(OrderCustomer customer, ServeResult result)
        {
            rider = null;
            if (result == ServeResult.Success || result == ServeResult.Cold) delivered = true;
            else ringAt = Time.time + orderSeconds;
        }

        public override void Check()
        {
            Mark(null, "", 0f);
            bag = FindBag();
            if (delivered) return;
            if (OnPickup)
            {
                rider.DispatchNow(eye);
                return;
            }
            if (rider == null)
            {
                if (pos.Ringing)
                {
                    Mark(pos.transform, Loc.Get("tutorial.deliver.accept"), posHeight);
                    // 거절하면 그때부터 다시 센다.
                    ringAt = Time.time + orderSeconds;
                }
                else if (Time.time >= ringAt) pos.Ring(Order());
                return;
            }
            // 6, 7단계에서 해 본 일이라 만들어 담는 동안은 화살표를 띄우지 않는다.
            if (!HasFood) return;
            if (!HasReceipt)
            {
                var receipt = FindReceipt();
                if (receipt == null) pos.Reprint(rider.Number);
                else if (InHand(receipt)) Mark(bag.transform, Loc.Get("tutorial.deliver.row.receipt"), itemHeight);
                else
                {
                    Mark(receipt.transform, Loc.Get(Held(bag) ? "tutorial.deliver.row.receipt" : "tutorial.deliver.takeReceipt"), itemHeight);
                    SetFetch(receipt.gameObject);
                }
                return;
            }
            if (Held(bag)) Mark(Pickup, Loc.Get("tutorial.deliver.row.put"), pickupHeight);
            else
            {
                Mark(bag.transform, Loc.Get("tutorial.pack.holdBag"), itemHeight);
                SetFetch(bag.gameObject);
            }
        }

        private List<Data.MenuData> Order() => new List<Data.MenuData> { open.Menu };

        // 치킨마요가 든 봉투. 이 기사의 영수증을 붙인 것이 먼저, 다음은 손에 든 것이다. 다른 영수증을 붙인 봉투는 뺀다.
        private TakeoutBag FindBag()
        {
            TakeoutBag best = null;
            var bestScore = -1;
            foreach (var b in FindObjectsByType<TakeoutBag>(FindObjectsInactive.Exclude))
            {
                var mine = b.Receipt != null && rider != null && b.Receipt.Number == rider.Number;
                if ((b.Receipt != null && !mine) || !pack.HasMenu(b)) continue;
                var score = (mine ? 2 : 0) + (Held(b) ? 1 : 0);
                if (score <= bestScore) continue;
                best = b;
                bestScore = score;
            }
            return best;
        }

        // 이 기사의 번호가 적힌, 아직 붙이지 않은 영수증.
        private Item FindReceipt()
        {
            foreach (var r in FindObjectsByType<DeliveryReceipt>(FindObjectsInactive.Exclude))
                if (r.Number == rider.Number && r.GetComponentInParent<TakeoutBag>() == null) return r.GetComponent<Item>();
            return null;
        }

        // 주문을 받아 치킨마요를 담고 영수증을 붙인 봉투를 픽업대에 올리고 기사를 바로 세운다.
        public override void Complete()
        {
            Check();
            if (delivered) return;
            if (OnPickup)
            {
                rider.ArriveNow();
                return;
            }
            if (rider == null)
            {
                if (!pos.Ringing) pos.Ring(Order());
                pos.Accept();
            }
            if (rider == null) return;
            bag = FindBag();
            if (bag == null) bag = pack.MakeBag();
            if (!HasReceipt)
            {
                if (FindReceipt() == null) pos.Reprint(rider.Number);
                bag.Receive(FindReceipt());
            }
            bag.GetComponent<Item>().PlaceAt(new Pose(Pickup.position, Quaternion.identity));
            rider.DispatchNow();
            rider.ArriveNow();
        }
    }
}
