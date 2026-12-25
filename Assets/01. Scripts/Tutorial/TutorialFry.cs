// 튜토리얼 3단계(치킨 튀기기)에서 치킨을 튀겨 트레이에 담는 앞부분을 살핀다. 뒷부분과 단계 전체는 TutorialWarm이 맡는다. 기름, 전원, 바구니, 치킨의 지금 상태에서 할 일 개수와 다음에 할 일의 화살표, 외곽선 대상을 정한다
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
        [Tooltip("튀김기 전원 자리에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float powerHeight = 0.05f;

        [Tooltip("단계를 스킵할 때 튀김 트레이를 내려놓을 작업대 윗면(월드 좌표, 바닥 높이가 윗면).")]
        [SerializeField] private Bounds skipTrayArea;

        private readonly List<PieceContainer> trays = new List<PieceContainer>();
        private readonly Goal[] goals = new Goal[6];
        private readonly HashSet<PieceContainer> sources = new HashSet<PieceContainer>();
        private int inBasket, cooked, trayed;

        public override bool Finished => trayed >= goalCount;

        // 잘 튀긴 치킨이 담긴 트레이. 다 담은 뒤 그 위에 알림을 띄운다.
        public Transform FilledTray { get; private set; }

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

        private Goal Many(string key, int have) => new Goal { Label = Loc.Get(key), Have = Mathf.Min(have, goalCount), Count = goalCount };

        public override void Check()
        {
            Item can = null, emptyCan = null, raw = null, carried = null;
            var basketRaw = 0;
            inBasket = cooked = trayed = 0;
            trays.Clear();
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                KeepHot(item);
                if (item.TryGetComponent<OilCan>(out var oil))
                {
                    if (!oil.IsEmpty && (can == null || Held(item))) can = item;
                    else if (oil.IsEmpty && (emptyCan == null || Held(item))) emptyCan = item;
                }
                // 슬라이서와 작업대 홈에 꽂힌 트레이는 담을 자리로 안내하지 않는다.
                if (item.Data == trayItem.BagKind && item.GetComponentInParent<ChickenSlicer>() == null && item.GetComponentInParent<TraySlot>() == null && item.TryGetComponent<PieceContainer>(out var tray)) trays.Add(tray);
                if (item.Data != chickenItem.FillKind || item.Doneness == Doneness.Burnt || item.Frozen) continue;
                var holder = Holder(item);
                var basket = holder != null && System.Array.Exists(slots, s => s.Contents == holder);
                if (item.Doneness == Doneness.Good)
                {
                    inBasket++;
                    cooked++;
                    if (holder != null && holder.GetComponent<Item>().Data == trayItem.BagKind)
                    {
                        trayed++;
                        FilledTray = holder.transform;
                    }
                    // 손에 든 것과, 튀김기 칸이 아닌 곳에 내려놓은 바구니에 든 것도 트레이에 담을 때까지 안내한다.
                    else if (Held(item) || (!basket && carried == null)) carried = item;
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

        // 기름을 붓고 빈 통을 칸에 둔 뒤, 가진 치킨을 잘 튀겨 트레이에 담는다. 모자라는 것은 새로 만든다.
        public override void Complete()
        {
            if (!fryer.HasOil)
            {
                OilCan can = null;
                foreach (var c in FindObjectsByType<OilCan>(FindObjectsInactive.Exclude))
                    if (!c.IsEmpty) can = c;
                if (can == null) can = ItemFactory.Create(oilItem.BagPrefab, oilItem.BagKind).GetComponent<OilCan>();
                fryer.BeginPour(can);
                fryer.FinishPour();
                if (!fryer.DrainSlot.HasCan) fryer.DrainSlot.Receive(can.Item);
                else PutDown(can.Item, skipTrayArea);
            }
            foreach (var slot in slots)
                if (slot.IsLowered) slot.Use();

            Check();
            var left = goalCount - trayed;
            if (left <= 0) return;
            // 트레이 밖의 치킨을 모은다. 탔거나 언 것은 쓰지 않는다.
            var pieces = new List<Item>();
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                if (item.Data != chickenItem.FillKind || item.Doneness == Doneness.Burnt || item.Frozen) continue;
                var holder = Holder(item);
                if (holder == null) pieces.Add(item);
                else if (holder.GetComponent<Item>().Data != trayItem.BagKind) sources.Add(holder);
            }
            foreach (var source in sources)
                while (pieces.Count < left && source.Count > 0 && source.Last.Doneness != Doneness.Burnt && !source.Last.Frozen) pieces.Add(source.TakeOne(null));
            sources.Clear();
            while (pieces.Count < left) pieces.Add(ItemFactory.Create(chickenItem.PiecePrefab, chickenItem.FillKind));

            var tray = trays.Find(t => t.Count > 0 && t.CanReceive(pieces[0])) ?? trays.Find(t => t.CanReceive(pieces[0]));
            if (tray == null) tray = ItemFactory.Create(trayItem.BagPrefab, trayItem.BagKind).GetComponent<PieceContainer>();
            if (tray.Count == 0) PutDown(tray.GetComponent<Item>(), skipTrayArea);
            for (var i = 0; i < left; i++)
            {
                var profile = pieces[i].Data.CookProfile;
                if (pieces[i].Doneness == Doneness.Raw) pieces[i].Cook((profile.GoodFrom + profile.BurntFrom) * 0.5f - pieces[i].CookSeconds);
                tray.Receive(pieces[i]);
            }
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
                else Mark(fryer.transform, Loc.Get("tutorial.fry.fetchOil"), fryerHeight);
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
                Mark(fryer.PowerSpot, Loc.Get("tutorial.fry.power"), powerHeight);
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
                    Mark(slot.transform, Loc.Get("tutorial.fry.fetchChicken"), slotHeight);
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
