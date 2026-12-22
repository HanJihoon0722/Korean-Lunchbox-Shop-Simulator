// 튜토리얼 3단계(치킨 튀기기)의 진행을 살핀다. 기름, 전원, 바구니, 치킨의 지금 상태에서 할 일 개수와 다음에 할 일의 화살표, 외곽선 대상을 정한다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    // 순서를 외우지 않고 매번 지금 상태만 본다. 태우거나 쏟거나 다시 꺼내도 그때 할 일로 돌아온다.
    public class TutorialFry : TutorialTask
    {
        [SerializeField] private FryerOil fryer;
        [SerializeField] private FryerSlot[] slots;
        [SerializeField] private ShopItemData oilItem;
        [SerializeField] private ShopItemData chickenItem;
        [SerializeField] private ShopItemData trayItem;
        [Tooltip("잘 튀겨 공용 트레이에 담을 치킨 개수.")]
        [SerializeField] private int goalCount = 10;
        [Tooltip("튀김기 원점, 바구니 칸, 배유 밸브 밑 칸에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float fryerHeight = 0.6f;
        [SerializeField] private float slotHeight = 0.3f;
        [SerializeField] private float drainHeight = 0.3f;

        private readonly List<PieceContainer> trays = new List<PieceContainer>();
        private readonly Goal[] goals = new Goal[6];
        private int inBasket, cooked, trayed;

        public override bool Finished => trayed >= goalCount;

        // 바구니에 넣은 치킨은 이미 잘 튀긴 것을 꺼낸 뒤에도 센다. 빈 통은 배유 밸브 밑 칸에 두었는지 본다.
        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.fry.row.oil", fryer.HasOil);
                goals[1] = One("tutorial.fry.row.can", fryer.DrainSlot.HasCan);
                goals[2] = One("tutorial.fry.row.power", fryer.PowerOn);
                goals[3] = Many("tutorial.fry.row.basket", inBasket);
                goals[4] = Many("tutorial.fry.row.cook", cooked);
                goals[5] = Many("tutorial.fry.row.tray", trayed);
                return goals;
            }
        }

        private static Goal One(string key, bool done) => new Goal { Label = Loc.Get(key), Have = done ? 1 : 0, Count = 1 };

        private Goal Many(string key, int have) => new Goal { Label = Loc.Get(key), Have = Mathf.Min(have, goalCount), Count = goalCount };

        public override void Check()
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
                if (item.Data != chickenItem.FillKind || item.Doneness == Doneness.Burnt || item.Frozen) continue;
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
            if (!fryer.DrainSlot.HasCan && emptyCan != null)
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

        private static bool Has(FryerSlot slot, Doneness doneness)
        {
            foreach (var p in slot.Contents.Pieces)
                if (p.IsCookable && p.Doneness == doneness) return true;
            return false;
        }
    }
}
