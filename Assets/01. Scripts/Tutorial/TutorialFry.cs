// 튜토리얼 3단계(치킨 튀기기)의 진행을 살핀다. 기름, 전원, 바구니, 치킨의 지금 상태에서 할 일 개수와 다음에 할 일의 화살표, 외곽선 대상을 정한다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    // 순서를 외우지 않고 매번 지금 상태만 본다. 태우거나 쏟거나 다시 꺼내도 그때 할 일로 돌아온다.
    public class TutorialFry : MonoBehaviour
    {
        [SerializeField] private FryerOil fryer;
        [SerializeField] private FryerSlot[] slots;
        [Tooltip("손에 든 것을 알아볼 플레이어 루트.")]
        [SerializeField] private Transform player;
        [SerializeField] private DeliveryZone delivery;
        [Tooltip("재료가 모자라면 화살표가 가리킬 PC 자리.")]
        [SerializeField] private Transform pcTarget;
        [SerializeField] private ShopItemData oilItem;
        [SerializeField] private ShopItemData chickenItem;
        [SerializeField] private ShopItemData trayItem;
        [Tooltip("잘 튀겨 공용 트레이에 담을 치킨 개수.")]
        [SerializeField] private int goalCount = 10;
        [Tooltip("상태를 다시 살피는 간격(초).")]
        [SerializeField] private float checkSeconds = 0.1f;
        [Tooltip("튀김기 원점, 바구니 칸, 그 밖의 물건에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float fryerHeight = 0.6f;
        [SerializeField] private float slotHeight = 0.3f;
        [SerializeField] private float itemHeight = 0.1f;
        [SerializeField] private float drainHeight = 0.3f;

        private readonly List<PieceContainer> trays = new List<PieceContainer>();
        private float timer;
        private int inBasket, cooked, trayed;

        public int GoalCount => goalCount;
        public int OilDone => fryer.HasOil ? 1 : 0;
        // 다 부은 빈 통을 배유 밸브 밑 칸에 두었는지.
        public int CanDone => fryer.DrainSlot.HasCan ? 1 : 0;
        public int PowerDone => fryer.PowerOn ? 1 : 0;
        // 바구니에 든 치킨. 이미 잘 튀긴 것은 꺼낸 뒤에도 센다.
        public int InBasket => Mathf.Min(inBasket, goalCount);
        public int Cooked => Mathf.Min(cooked, goalCount);
        public int Trayed => Mathf.Min(trayed, goalCount);
        public bool Finished => trayed >= goalCount;

        // 화살표를 띄울 대상(없으면 숨긴다)과 글과 높이, 외곽선을 그릴 가져올 물건(없으면 null).
        public Transform MarkTarget { get; private set; }
        public string MarkText { get; private set; }
        public float MarkHeight { get; private set; }
        public GameObject Fetch { get; private set; }

        // checkSeconds마다 상태를 다시 살핀다. 살폈으면 true다.
        public bool Tick()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return false;
            timer = checkSeconds;
            Check();
            return true;
        }

        private void Check()
        {
            Item can = null, emptyCan = null, raw = null, carried = null;
            var basketRaw = 0;
            inBasket = cooked = trayed = 0;
            trays.Clear();
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                if (item.TryGetComponent<OilCan>(out var oil))
                {
                    if (!oil.IsEmpty && (can == null || Held(item))) can = item;
                    else if (oil.IsEmpty && (emptyCan == null || Held(item))) emptyCan = item;
                }
                // 슬라이서에 꽂힌 트레이는 담을 자리로 안내하지 않는다.
                if (item.Data == trayItem.BagKind && item.GetComponentInParent<ChickenSlicer>() == null && item.TryGetComponent<PieceContainer>(out var tray)) trays.Add(tray);
                if (item.Data != chickenItem.FillKind || item.Doneness == Doneness.Burnt) continue;
                var holder = Holder(item);
                var basket = holder != null && System.Array.Exists(slots, s => s.Contents == holder);
                if (item.Doneness == Doneness.Good)
                {
                    inBasket++;
                    cooked++;
                    if (holder != null && holder.GetComponent<Item>().Data == trayItem.BagKind) trayed++;
                    else if (Held(item)) carried = item;
                }
                else if (basket)
                {
                    inBasket++;
                    basketRaw++;
                }
                else if (raw == null || Held(item)) raw = item;
            }
            Guide(can, emptyCan, raw, carried, basketRaw);
        }

        private void Guide(Item can, Item emptyCan, Item raw, Item carried, int basketRaw)
        {
            Mark(null, "", 0f);
            // 내려 둔 바구니가 먼저다. 타기 전에 올려야 한다.
            foreach (var slot in slots)
            {
                if (!slot.IsLowered || slot.Contents == null || slot.Contents.Count == 0) continue;
                var burnt = Has(slot, Doneness.Burnt);
                if (!burnt && Has(slot, Doneness.Raw))
                {
                    if (!fryer.HasOil || !fryer.PowerOn) continue;
                    Mark(slot.transform, Loc.Get("tutorial.fry.wait"), slotHeight);
                }
                else Mark(slot.transform, Loc.Get(burnt ? "tutorial.fry.raiseBurnt" : "tutorial.fry.raise"), slotHeight);
                return;
            }

            // 잘 익은 치킨은 트레이로 옮긴다. 손에 들었으면 화살표를 트레이에 띄운다.
            var ready = System.Array.Find(slots, s => !s.IsLowered && s.Contents != null && Has(s, Doneness.Good));
            if (carried != null || ready != null)
            {
                var piece = carried != null ? carried : ready.Contents.Last;
                // 손에 든 트레이, 꺼내 둔 트레이, 상자 안 트레이 순으로 고른다.
                trays.RemoveAll(t => !t.CanReceive(piece));
                var tray = trays.Find(t => Held(t.GetComponent<Item>())) ?? trays.Find(t => t.GetComponentInParent<CardboardBox>() == null) ?? trays.Find(t => true);
                if (tray == null)
                {
                    MarkBuy(trayItem);
                    return;
                }
                var place = Place(tray.GetComponent<Item>());
                if (carried != null) Mark(place.transform, Loc.Get("tutorial.fry.tray"), itemHeight);
                else Mark(ready.transform, Loc.Get("tutorial.fry.takeBasket"), slotHeight);
                SetFetch(place);
                return;
            }

            if (!fryer.HasOil)
            {
                // 붓는 동안은 통이 튀김기에 붙어 있다.
                var pouring = fryer.Level > 0f || (can != null && can.InHand);
                if (can == null && !pouring) MarkBuy(oilItem);
                else Mark(fryer.transform, Loc.Get(pouring ? "tutorial.fry.pour" : "tutorial.fry.fetchOil"), fryerHeight);
                if (can != null && !pouring) SetFetch(Place(can));
                return;
            }
            // 빈 통을 버렸으면 건너뛴다.
            if (CanDone == 0 && emptyCan != null)
            {
                Mark(fryer.DrainSlot.transform, Loc.Get("tutorial.fry.drainCan"), drainHeight);
                SetFetch(Place(emptyCan));
                return;
            }
            if (!fryer.PowerOn)
            {
                Mark(fryer.transform, Loc.Get("tutorial.fry.power"), fryerHeight);
                return;
            }

            if (raw != null && basketRaw < goalCount - cooked)
            {
                // 이미 치킨을 넣던 바구니를 먼저 가리킨다. 탄 것이 든 바구니에는 넣지 않는다.
                var open = System.Array.FindAll(slots, s => !s.IsLowered && s.Contents != null && s.Contents.CanReceive(raw) && !Has(s, Doneness.Burnt));
                var slot = System.Array.Find(open, s => s.Contents.Count > 0) ?? (open.Length > 0 ? open[0] : null);
                if (slot != null)
                {
                    var held = Held(raw) && raw.GetComponentInParent<CardboardBox>() == null;
                    Mark(slot.transform, Loc.Get(held ? "tutorial.fry.fill" : "tutorial.fry.fetchChicken"), slotHeight);
                    if (!held) SetFetch(Place(raw));
                    return;
                }
            }
            var waiting = System.Array.Find(slots, s => s.Contents != null && Has(s, Doneness.Raw));
            var burntSlot = System.Array.Find(slots, s => s.Contents != null && Has(s, Doneness.Burnt));
            if (waiting != null && waiting != burntSlot) Mark(waiting.transform, Loc.Get("tutorial.fry.lower"), slotHeight);
            else if (burntSlot != null) Mark(burntSlot.transform, Loc.Get("tutorial.fry.takeBurnt"), slotHeight);
            else if (raw == null) MarkBuy(chickenItem);
        }

        // 재료가 모자라면 PC를 가리킨다. 이미 주문해 배달을 기다리는 동안은 띄우지 않는다.
        private void MarkBuy(ShopItemData item)
        {
            if (delivery.PendingBoxes(item) == 0) Mark(pcTarget, Loc.Get("tutorial.fry.buy", item.DisplayName), 0f);
        }

        private void Mark(Transform target, string text, float height)
        {
            MarkTarget = target;
            MarkText = text;
            MarkHeight = height;
            Fetch = null;
        }

        // 손에 든 것은 외곽선을 그리지 않는다.
        private void SetFetch(GameObject place) => Fetch = place.transform.root == player ? null : place;

        private bool Held(Item item) => item.transform.root == player;

        private static bool Has(FryerSlot slot, Doneness doneness)
        {
            foreach (var p in slot.Contents.Pieces)
                if (p.IsCookable && p.Doneness == doneness) return true;
            return false;
        }

        // 낱개가 담긴 용기(봉지, 바구니, 트레이). 낱개로 놓여 있으면 null.
        private static PieceContainer Holder(Item piece) =>
            piece.transform.parent != null ? piece.transform.parent.GetComponentInParent<PieceContainer>() : null;

        // 가서 봐야 할 물건. 택배 상자 안이면 상자, 용기에 담겼으면 용기, 아니면 그 물건이다.
        private static GameObject Place(Item item)
        {
            var box = item.GetComponentInParent<CardboardBox>();
            if (box != null) return box.gameObject;
            var holder = Holder(item);
            return holder != null ? holder.gameObject : item.gameObject;
        }
    }
}
