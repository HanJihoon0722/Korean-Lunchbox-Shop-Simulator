// 튜토리얼 7단계(포장해서 건네기)의 진행을 살핀다. 비닐봉투에 수저 세트와 치킨마요를 담아 손님 앞에 내려놓을 때까지 다음 할 일을 정한다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Orders;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialPack : TutorialTask
    {
        [Tooltip("손님을 기억하는 5단계와, 보울이 없어졌을 때 다시 만들도록 안내를 맡길 6단계.")]
        [SerializeField] private TutorialOpen open;
        [SerializeField] private TutorialBowl bowl;
        [SerializeField] private ShopItemData cutleryItem;
        [SerializeField] private ShopItemData bagItem;
        [Tooltip("단계를 스킵할 때 비닐봉투 묶음이 없으면 만들 비닐봉투.")]
        [SerializeField] private Item bagPrefab;
        [SerializeField] private ItemData bagKind;
        [Tooltip("봉투 놓을 자리에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float dropHeight = 0.2f;

        private readonly Goal[] goals = new Goal[3];
        private TakeoutBag bag;

        private bool HasCutlery => bag != null && bag.Others.Count > 0;
        private bool HasFood => HasMenu(bag);

        public override bool Finished => open.Served;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.pack.row.cutlery", Finished || HasCutlery);
                goals[1] = One("tutorial.pack.row.food", Finished || HasFood);
                goals[2] = One("tutorial.pack.row.give", Finished);
                return goals;
            }
        }

        public override void Check()
        {
            Mark(null, "", 0f);
            bag = FindBag();
            if (Finished) return;
            // 하루를 넘겨 손님이 사라졌으면 다시 가게를 열게 한다.
            if (open.Guest == null)
            {
                open.Check();
                MarkLike(open);
                return;
            }
            if (bag == null)
            {
                var stack = FindAnyObjectByType<BagStack>();
                if (stack == null) MarkBuy(bagItem);
                else Fetching(stack.gameObject, "tutorial.pack.takeBag");
                return;
            }
            if (!HasCutlery)
            {
                var set = Find(cutleryItem.FillKind);
                if (set == null) MarkBuy(cutleryItem);
                else if (InHand(set)) Mark(bag.transform, Loc.Get("tutorial.pack.row.cutlery"), itemHeight);
                else Fetching(Place(set), Held(bag) ? "tutorial.pack.row.cutlery" : "tutorial.pack.takeCutlery");
                return;
            }
            if (!HasFood)
            {
                bowl.Check();
                var ready = bowl.Ready;
                if (ready == null) MarkLike(bowl);
                else if (Held(ready)) Mark(bag.transform, Loc.Get("tutorial.pack.row.food"), itemHeight);
                else Fetching(ready.gameObject, Held(bag) ? "tutorial.pack.row.food" : "tutorial.pack.takeFood");
                return;
            }
            if (!Held(bag)) Fetching(bag.gameObject, "tutorial.pack.holdBag");
            else if (open.Guest.Spot != null) Mark(open.Guest.Spot.GetComponentInParent<CounterLane>().DropZone, Loc.Get("tutorial.pack.drop"), dropHeight);
        }

        private void Fetching(GameObject place, string key)
        {
            Mark(place.transform, Loc.Get(key), itemHeight);
            SetFetch(place);
        }

        // 가장 많이 담은 봉투. 같으면 손에 든 것이다.
        private TakeoutBag FindBag()
        {
            TakeoutBag best = null;
            var bestScore = -1;
            foreach (var b in FindObjectsByType<TakeoutBag>(FindObjectsInactive.Exclude))
            {
                var score = (HasMenu(b) ? 4 : 0) + (b.Others.Count > 0 ? 2 : 0) + (Held(b) ? 1 : 0);
                if (score <= bestScore) continue;
                best = b;
                bestScore = score;
            }
            return best;
        }

        public bool HasMenu(TakeoutBag b) => FoodCount(b) > 0;

        // 봉투에 든 것 중 손님이 시킨 메뉴의 개수.
        private int FoodCount(TakeoutBag b)
        {
            var count = 0;
            if (b == null) return 0;
            foreach (var food in b.Foods)
                if (TakeoutBag.TryGetMenu(food, out var menu, out _, out _) && menu == open.Menu) count++;
            return count;
        }

        // 봉투에 수저 세트와 치킨마요를 담아 손님에게 바로 건넨다.
        public override void Complete()
        {
            Check();
            if (Finished) return;
            if (open.Guest == null) open.Complete();
            if (open.Guest == null) return;
            open.Guest.Receive(MakeBag().GetComponent<Item>());
        }

        // 단계 스킵용. 수저 세트와 치킨마요를 담은 봉투를 만든다.
        public TakeoutBag MakeBag()
        {
            bag = FindBag();
            if (bag == null)
            {
                var stack = FindAnyObjectByType<BagStack>();
                bag = (stack != null ? stack.TakeOne(null) : ItemFactory.Create(bagPrefab, bagKind)).GetComponent<TakeoutBag>();
            }
            if (!HasCutlery) bag.Receive(TakeOrCreate(cutleryItem.FillKind, cutleryItem.PiecePrefab));
            if (!HasFood)
            {
                bowl.Complete();
                bag.Receive(bowl.Ready.GetComponent<Item>());
            }
            return bag;
        }
    }
}
