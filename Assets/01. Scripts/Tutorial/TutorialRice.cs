// 튜토리얼 4단계(밥하기)의 진행을 살핀다. 내솥에 쌀을 붓고, 싱크대에서 물을 받고, 밥솥에 넣어 밥이 다 될 때까지 다음 할 일을 정한다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialRice : TutorialTask
    {
        [SerializeField] private RiceCooker cooker;
        [SerializeField] private SinkBasin sink;
        [SerializeField] private RicePot pot;
        [SerializeField] private ShopItemData sackItem;
        [Tooltip("내솥에 부을 쌀(g). 더 부어도 된다.")]
        [SerializeField] private int goalGrams = 1000;
        [Tooltip("밥솥, 싱크대, 내솥 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float cookerHeight = 0.4f;
        [SerializeField] private float sinkHeight = 0.6f;
        [SerializeField] private float potHeight = 0.2f;

        private readonly Goal[] goals = new Goal[4];
        // 내솥을 가득 채우도록 이끄는지(단체 배달날).
        private bool full;

        // 물을 받기 시작하면 쌀을 더 넣지 못하므로, 적게 부었어도 부은 것으로 보고 넘어간다.
        private bool Poured => (full ? pot.Room <= 0 : pot.Grams >= goalGrams) || pot.Water > 0f || pot.Cooked;
        private bool Watered => pot.ReadyToCook || pot.Cooked;
        private bool InCooker => pot.transform.IsChildOf(cooker.transform);

        public override bool Finished => pot.Cooked;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.rice.row.pour", Poured);
                goals[1] = One("tutorial.rice.row.water", Watered);
                goals[2] = One("tutorial.rice.row.pot", Watered && InCooker);
                goals[3] = One("tutorial.rice.row.cook", pot.Cooked);
                return goals;
            }
        }

        public override void Check()
        {
            Mark(null, "", 0f);
            if (pot.Cooked) return;
            if (!Poured) GuidePour();
            else if (!Watered) GuideWater();
            else GuideCook();
        }

        // 단체 배달날. 내솥이 가득 찰 때까지 쌀을 더 부으라고 한다.
        public void CheckFull()
        {
            full = true;
            Check();
            full = false;
        }

        // 든 쌀(포대나 쌀이 담긴 되박)이 있으면 내솥을, 없으면 가져올 포대를 가리킨다.
        private void GuidePour()
        {
            // 내솥을 든 채로는 쌀을 붓지 못한다. 싱크대에 넣어 두고 부어도 된다.
            if (Held(pot)) MarkSink("tutorial.rice.toSink");
            else if (InCooker && !cooker.LidOpen) MarkCooker("tutorial.rice.openLid");
            else
            {
                var stock = FindRice(out var scooping);
                if (stock == null) MarkBuy(sackItem);
                else if (Held(stock)) Mark(pot.transform, full ? Loc.Get("story.guide.pour", pot.Grams.ToString("N0"), (pot.Grams + pot.Room).ToString("N0")) : Loc.Get("tutorial.rice.pour"), potHeight);
                else
                {
                    Mark(stock.transform, Loc.Get(scooping ? "tutorial.rice.scoop" : "tutorial.rice.bringSack"), potHeight);
                    SetFetch(stock.gameObject);
                }
            }
        }

        private void GuideWater()
        {
            if (pot.Filling) MarkSink("tutorial.rice.waitWater");
            else if (sink.Pot == pot) MarkSink("tutorial.rice.fill");
            else if (Held(pot)) MarkSink("tutorial.rice.toSink");
            else if (InCooker && !cooker.LidOpen) MarkCooker("tutorial.rice.openLid");
            else
            {
                Mark(pot.transform, Loc.Get("tutorial.rice.takePot"), potHeight);
                SetFetch(pot.gameObject);
            }
        }

        private void GuideCook()
        {
            if (cooker.Cooking) MarkCooker("tutorial.rice.waitCook");
            else if (InCooker) MarkCooker(cooker.LidOpen ? "tutorial.rice.closeLid" : "tutorial.rice.cook");
            else if (Held(pot)) MarkCooker(cooker.LidOpen ? "tutorial.rice.toCooker" : "tutorial.rice.openLid");
            else
            {
                Mark(pot.transform, Loc.Get("tutorial.rice.takePot"), potHeight);
                SetFetch(pot.gameObject);
            }
        }

        private void MarkCooker(string key) => Mark(cooker.transform, Loc.Get(key), cookerHeight);

        private void MarkSink(string key) => Mark(sink.transform, Loc.Get(key), sinkHeight);

        // 손에 든 쌀이 먼저고, 다음은 놓인 포대다. 위에 쌓인 채로는 붓지 못하므로 가장 높이 있는 포대를 고른다. scooping은 빈 되박을 들고 있어 포대에서 뜨면 되는지다.
        private RiceStock FindRice(out bool scooping)
        {
            scooping = false;
            RiceStock sack = null;
            foreach (var stock in FindObjectsByType<RiceStock>(FindObjectsInactive.Exclude))
            {
                if (Held(stock) && stock.Grams > 0) return stock;
                if (Held(stock)) scooping = true;
                else if (stock.GetComponent<Item>().Data != sackItem.BagKind || stock.Grams <= 0) continue;
                else if (sack == null || stock.transform.position.y > sack.transform.position.y) sack = stock;
            }
            scooping &= sack != null;
            return sack;
        }

        // 가진 포대에서 쌀을 붓고(없으면 그냥 채우고) 물을 받아 밥솥에서 밥이 다 된 상태로 만든다.
        public override void Complete()
        {
            // 물을 받는 중에 내솥을 옮기면 개수대가 꼬인다. 1~3초면 끝난다.
            if (pot.Cooked || pot.Filling) return;
            if (!Poured)
            {
                var sack = FindRice(out _);
                while (sack != null && pot.Grams < goalGrams && sack.CanPourInto(pot)) sack.PourInto(pot);
                if (pot.Grams < goalGrams) pot.AddRice(goalGrams - pot.Grams);
            }
            if (!InCooker)
            {
                if (!cooker.LidOpen) cooker.ToggleLid();
                cooker.Receive(pot.Item);
            }
            if (cooker.LidOpen) cooker.ToggleLid();
            pot.Cook();
        }
    }
}
