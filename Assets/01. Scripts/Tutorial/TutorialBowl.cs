// 튜토리얼 7단계(치킨마요 만들기)의 진행을 살핀다. 치킨을 슬라이스하고, 보울에 밥, 계란지단, 슬라이스 치킨, 뚜껑, 소스를 차례로 얹도록 다음 할 일을 정한다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialBowl : TutorialTask
    {
        [SerializeField] private TutorialOpen open;
        [Tooltip("튀긴 치킨이나 밥이 떨어졌을 때 다시 만들도록 안내를 맡길 단계.")]
        [SerializeField] private TutorialFry fry;
        [SerializeField] private TutorialRice rice;
        [SerializeField] private ChickenSlicer slicer;
        [SerializeField] private RiceCooker cooker;
        [SerializeField] private RicePot pot;
        [SerializeField] private ShopItemData chickenItem;
        [SerializeField] private ShopItemData trayItem;
        [SerializeField] private ShopItemData bowlItem;
        [SerializeField] private ShopItemData jidanItem;
        [SerializeField] private ShopItemData lidItem;
        [SerializeField] private ShopItemData sauceItem;
        [Tooltip("보울을 내려놓을 작업대.")]
        [SerializeField] private Transform placeTarget;
        [Tooltip("슬라이서, 밥솥, 작업대 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float slicerHeight = 0.45f;
        [SerializeField] private float cookerHeight = 0.4f;
        [SerializeField] private float placeHeight = 0.5f;
        [Tooltip("단계를 스킵할 때 보울을 내려놓을 작업대 윗면(월드 좌표, 바닥 높이가 윗면).")]
        [SerializeField] private Bounds skipBowlArea;
        [Tooltip("단계를 스킵할 때 보울에 담을 밥(쌀 기준 g).")]
        [SerializeField] private int skipRiceGrams = 100;

        private readonly Goal[] goals = new Goal[6];
        private RiceBowl bowl;
        private bool sliced;

        private ItemData SlicedKind => chickenItem.FillKind.SlicedResult;
        private bool Covered => bowl != null && bowl.Menu != null;

        // 소스까지 얹은 보울. 없으면 null이다.
        public RiceBowl Ready => bowl != null && bowl.HasSauce ? bowl : null;

        public override bool Finished => Ready != null || open.Served;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.bowl.row.slice", sliced);
                goals[1] = One("tutorial.bowl.row.rice", bowl != null && bowl.HasRice);
                goals[2] = One("tutorial.bowl.row.jidan", bowl != null && bowl.HasJidan);
                goals[3] = One("tutorial.bowl.row.chicken", bowl != null && bowl.HasChicken);
                goals[4] = One("tutorial.bowl.row.lid", Covered);
                goals[5] = One("tutorial.bowl.row.sauce", Ready != null);
                return goals;
            }
        }

        public override void Check()
        {
            Mark(null, "", 0f);
            bowl = FindBowl();
            var slice = Covered || (bowl != null && bowl.HasChicken) ? null : Find(SlicedKind);
            sliced = Covered || (bowl != null && bowl.HasChicken) || slice != null;
            if (Finished) return;
            if (!sliced) GuideSlice();
            else if (bowl == null) MarkBuy(bowlItem);
            else if (!bowl.HasRice) GuideRice();
            else if (Held(bowl)) MarkPutDown();
            else if (Covered) GuideTopping(Find(sauceItem.FillKind), sauceItem, "tutorial.bowl.takeSauce", "tutorial.bowl.row.sauce");
            else if (!bowl.HasJidan) GuideTopping(Find(jidanItem.FillKind), jidanItem, "tutorial.bowl.takeJidan", "tutorial.bowl.row.jidan");
            else if (!bowl.HasChicken) GuideTopping(slice, chickenItem, "tutorial.bowl.takeSlice", "tutorial.bowl.row.chicken");
            else GuideTopping(Find(lidItem.BagKind), lidItem, "tutorial.bowl.takeLid", "tutorial.bowl.row.lid");
        }

        // 가장 많이 만든 보울. 같으면 손에 든 것, 밖에 놓인 것, 상자 안의 것 순이다. 비닐봉투에 담은 것은 소스까지 얹은 것만 센다.
        private RiceBowl FindBowl()
        {
            RiceBowl best = null;
            var bestScore = -1;
            foreach (var b in FindObjectsByType<RiceBowl>(FindObjectsInactive.Exclude))
            {
                if (b.TryGetComponent<TrayNest>(out var nest) && nest.HasUpper) continue;
                if (!b.HasSauce && b.GetComponentInParent<TakeoutBag>() != null) continue;
                var made = (b.HasSauce ? 16 : 0) + (b.Menu != null ? 8 : 0) + (b.HasRice ? 4 : 0) + (b.HasChicken ? 1 : 0) + (b.HasJidan ? 1 : 0);
                var score = made * 3 + (Held(b) ? 2 : b.GetComponentInParent<CardboardBox>() == null ? 1 : 0);
                if (score <= bestScore) continue;
                best = b;
                bestScore = score;
            }
            return best;
        }

        private void MarkPutDown() => Mark(placeTarget, Loc.Get("tutorial.bowl.putDown"), placeHeight);

        private void GuideSlice()
        {
            if (slicer.Running) Mark(slicer.transform, Loc.Get("tutorial.bowl.waitSlice"), slicerHeight);
            else if (slicer.CanUnload) Mark(slicer.transform, Loc.Get("tutorial.bowl.turnOn"), slicerHeight);
            else
            {
                var fried = Find(chickenItem.FillKind);
                if (fried == null)
                {
                    fry.Check();
                    MarkLike(fry);
                }
                else if (!slicer.CanReceive(fried)) GuideTray();
                else GuideItem(fried, slicer.transform, slicerHeight, "tutorial.bowl.takeChicken", "tutorial.bowl.putChicken");
            }
        }

        // 슬라이서에 트레이가 없거나 다른 것이 든 트레이가 꽂혀 있으면 빈 트레이를 꽂게 한다.
        private void GuideTray()
        {
            Item tray = null;
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                if (item.Data != trayItem.BagKind || item.GetComponentInParent<ChickenSlicer>() != null || !item.TryGetComponent<PieceContainer>(out var c) || c.Count > 0) continue;
                if (item.TryGetComponent<TrayNest>(out var nest) && nest.HasUpper) continue;
                if (tray == null || Held(item)) tray = item;
            }
            if (tray == null) MarkBuy(trayItem);
            else if (Held(tray)) Mark(slicer.transform, Loc.Get("tutorial.bowl.putTray"), slicerHeight);
            else
            {
                var place = Place(tray);
                Mark(place.transform, Loc.Get("tutorial.bowl.putTray"), itemHeight);
                SetFetch(place);
            }
        }

        // 보울을 들고 밥솥에 대면 바로 담긴다. 주걱으로 떠서 담아도 된다.
        private void GuideRice()
        {
            RicePaddle paddle = null;
            foreach (var p in FindObjectsByType<RicePaddle>(FindObjectsInactive.Exclude))
                if (Held(p)) paddle = p;
            if (paddle != null && paddle.HasRice) Mark(bowl.transform, Loc.Get("tutorial.bowl.row.rice"), itemHeight);
            else if (!pot.Cooked)
            {
                rice.Check();
                MarkLike(rice);
            }
            else if (pot.transform.IsChildOf(cooker.transform) && !cooker.LidOpen) Mark(cooker.transform, Loc.Get("tutorial.rice.openLid"), cookerHeight);
            else if (paddle != null || Held(bowl)) Mark(pot.transform, Loc.Get(paddle != null ? "tutorial.bowl.scoop" : "tutorial.bowl.row.rice"), cookerHeight);
            else
            {
                var place = Place(bowl.GetComponent<Item>());
                Mark(place.transform, Loc.Get("tutorial.bowl.takeBowl"), itemHeight);
                SetFetch(place);
            }
        }

        private void GuideTopping(Item item, ShopItemData shopItem, string takeKey, string putKey)
        {
            if (item == null) MarkBuy(shopItem);
            else GuideItem(item, bowl.transform, itemHeight, takeKey, putKey);
        }

        // 낱개를 들었으면 넣을 곳을, 팩이나 상자째 들었으면 내려놓을 작업대를, 아니면 가져올 물건을 가리킨다.
        private void GuideItem(Item item, Transform target, float height, string takeKey, string putKey)
        {
            if (InHand(item)) Mark(target, Loc.Get(putKey), height);
            else if (Held(item)) MarkPutDown();
            else
            {
                var place = Place(item);
                Mark(place.transform, Loc.Get(takeKey), itemHeight);
                SetFetch(place);
            }
        }

        // 가진 재료를 하나씩 꺼내(없으면 만들어) 치킨마요 하나를 작업대에 만들어 둔다.
        public override void Complete()
        {
            Check();
            if (Finished) return;
            if (bowl == null) bowl = ItemFactory.Create(bowlItem.BagPrefab, bowlItem.BagKind).GetComponent<RiceBowl>();
            if (!bowl.HasRice)
            {
                PutDown(bowl.GetComponent<Item>(), skipBowlArea);
                bowl.AddRice(pot.Cooked && pot.Grams >= skipRiceGrams ? pot.TakeCooked(skipRiceGrams) : skipRiceGrams);
            }
            if (!Covered)
            {
                if (!bowl.HasJidan) bowl.Receive(TakeOrCreate(jidanItem.FillKind, jidanItem.PiecePrefab));
                if (!bowl.HasChicken)
                {
                    var slice = Find(SlicedKind) != null ? TakeOrCreate(SlicedKind, chickenItem.PiecePrefab) : TakeOrCreate(chickenItem.FillKind, chickenItem.PiecePrefab);
                    if (slice.Data != SlicedKind) slice.ChangeData(SlicedKind);
                    bowl.Receive(slice);
                }
                bowl.Receive(TakeOrCreate(lidItem.BagKind, lidItem.BagPrefab));
            }
            bowl.Receive(TakeOrCreate(sauceItem.FillKind, sauceItem.PiecePrefab));
        }
    }
}
