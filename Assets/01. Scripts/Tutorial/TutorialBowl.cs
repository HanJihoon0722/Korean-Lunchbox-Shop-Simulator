// 튜토리얼 6단계(치킨마요 만들기)의 진행을 살핀다. 치킨을 슬라이스하고, 건설 모드로 작업대에 홈을 파 트레이를 꽂고, 지단을 옮겨 담고, 보울에 밥, 계란지단, 슬라이스 치킨, 뚜껑, 소스를 차례로 얹도록 다음 할 일을 정한다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Placement;
using Dosirak.Player;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dosirak.Tutorial
{
    public class TutorialBowl : TutorialTask
    {
        [SerializeField] private TutorialOpen open;
        [Tooltip("튀긴 치킨이나 밥이 떨어졌을 때 다시 만들도록 안내를 맡길 단계.")]
        [SerializeField] private TutorialFry fry;
        [SerializeField] private TutorialRice rice;
        [SerializeField] private ChickenSlicer slicer;
        [SerializeField] private RicePot pot;
        [SerializeField] private ShopItemData chickenItem;
        [SerializeField] private ShopItemData trayItem;
        [SerializeField] private ShopItemData bowlItem;
        [SerializeField] private ShopItemData jidanItem;
        [SerializeField] private ShopItemData lidItem;
        [SerializeField] private ShopItemData sauceItem;
        [Header("트레이 홈 파기")]
        [SerializeField] private PlayerInteractor interactor;
        [Tooltip("안내 글에 보일 건설 모드 키와 홈 파기 키를 읽을 액션.")]
        [SerializeField] private InputActionAsset actions;
        [Tooltip("홈을 파라고 가리킬 작업대. 다른 작업대에 파도 된다.")]
        [SerializeField] private TrayWellTop table;
        [Tooltip("작업대 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float tableHeight = 0.5f;
        [Tooltip("슬라이서, 밥솥 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float slicerHeight = 0.45f;
        [SerializeField] private float cookerHeight = 0.4f;
        [Tooltip("단계를 스킵할 때 보울을 내려놓을 작업대 윗면(월드 좌표, 바닥 높이가 윗면).")]
        [SerializeField] private Bounds skipBowlArea;
        [Tooltip("단계를 스킵할 때 보울에 담을 밥(쌀 기준 g).")]
        [SerializeField] private int skipRiceGrams = 100;

        private readonly Goal[] goals = new Goal[8];
        private RiceBowl bowl;
        // 공용 트레이 홈. 지단이 든 트레이가 꽂힌 것이 먼저고, 다음은 빈 트레이, 빈 홈 순이다. 다른 재료가 든 홈은 빼고, 없으면 null이다.
        private TraySlot slot;
        private PieceContainer jidanTray;
        private bool sliced;
        // 홈에 꽂은 트레이에 지단 말고 다른 재료(썬 치킨, 튀긴 치킨)를 담았는지. 홈에 재료를 담아 쓰는 법을 이미 아는 것이라 그 부분은 끝난 것으로 본다.
        private bool wellUsed;

        private ItemData SlicedKind => chickenItem.FillKind.SlicedResult;
        // 지단을 트레이에 옮겨 담았는지. 이미 보울에 얹었으면 옮긴 것으로 본다.
        private bool JidanMoved => wellUsed || (bowl != null && bowl.HasJidan) || (jidanTray != null && jidanTray.Count > 0);
        private bool Covered => bowl != null && bowl.Menu != null;

        // 소스까지 얹은 보울. 없으면 null이다.
        public RiceBowl Ready => bowl != null && bowl.HasSauce ? bowl : null;

        public override bool Finished => Ready != null || open.Served;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.bowl.row.slice", sliced);
                goals[1] = KeyGoal(actions, "tutorial.bowl.row.well", "InteriorMode", slot != null || JidanMoved);
                goals[2] = One("tutorial.bowl.row.moveJidan", JidanMoved);
                goals[3] = One("tutorial.bowl.row.rice", bowl != null && bowl.HasRice);
                goals[4] = One("tutorial.bowl.row.jidan", bowl != null && bowl.HasJidan);
                goals[5] = One("tutorial.bowl.row.chicken", bowl != null && bowl.HasChicken);
                goals[6] = One("tutorial.bowl.row.lid", Covered);
                goals[7] = One("tutorial.bowl.row.sauce", Ready != null);
                return goals;
            }
        }

        public override void Check()
        {
            Mark(null, "", 0f);
            bowl = FindBowl();
            FindSlot();
            var slice = Covered || (bowl != null && bowl.HasChicken) ? null : Find(SlicedKind);
            sliced = Covered || (bowl != null && bowl.HasChicken) || slice != null;
            if (Finished) return;
            if (!sliced) GuideSlice();
            else if (!JidanMoved) GuideJidanTray();
            else if (bowl == null) MarkBuy(bowlItem);
            else if (!bowl.HasRice) GuideRice();
            else if (Covered) GuideTopping(Find(sauceItem.FillKind), sauceItem, "tutorial.bowl.takeSauce", "tutorial.bowl.row.sauce");
            else if (!bowl.HasJidan) GuideTopping(NextJidan(), jidanItem, "tutorial.bowl.takeJidan", "tutorial.bowl.row.jidan");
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

        private void FindSlot()
        {
            slot = null;
            jidanTray = null;
            FilledWell = null;
            foreach (var s in FindObjectsByType<TraySlot>(FindObjectsInactive.Exclude))
            {
                if (s.TrayKind != trayItem.BagKind) continue;
                var c = s.GetComponentInChildren<PieceContainer>();
                if (c != null && !ForJidan(c))
                {
                    wellUsed = true;
                    FilledWell = c.transform;
                    continue;
                }
                if (slot != null && (c == null || (jidanTray != null && c.Count <= jidanTray.Count))) continue;
                slot = s;
                jidanTray = c;
            }
            if (jidanTray == null || jidanTray.Count == 0) return;
            if (jidanTray.Count >= jidanTray.Capacity || (bowl != null && bowl.HasJidan) || !JidanLeftOut()) FilledWell = jidanTray.transform;
        }

        private bool ForJidan(PieceContainer c) => c.Count == 0 || c.Kind == jidanItem.FillKind;

        // 이제 홈을 파야 하는지.
        private bool NeedsWell => sliced && !JidanMoved && slot == null;

        // 재료를 다 옮겨 담은 홈 트레이. 홈을 왜 팠는지 그 위에 한 번 알린다. 아직이면 null이다.
        public Transform FilledWell { get; private set; }

        // 밖에 꺼내 둔 팩에 지단이 남아 있는지. 상자에 든 새 팩과 보울, 홈에 담긴 것은 세지 않는다.
        private bool JidanLeftOut()
        {
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
                if (item.Data == jidanItem.FillKind && item.GetComponentInParent<TraySlot>() == null && item.GetComponentInParent<RiceBowl>() == null && item.GetComponentInParent<CardboardBox>() == null) return true;
            return false;
        }

        // 지금 건설 모드 키를 눌러야 하는지. 손에 든 것이 있으면 들어가지 못하므로 빈손일 때만이다.
        public bool NeedsBuildKey => NeedsWell && !interactor.InteriorMode && interactor.HandsEmpty;

        // 작업대에 홈을 파고, 공용 트레이를 꽂고, 지단 팩을 전부 옮겨 담게 한다.
        private void GuideJidanTray()
        {
            // 건설 모드를 켜는 것은 패널 줄과 화면 오른쪽 아래 키 강조(NeedsBuildKey)가, 끄는 것은 화면 위 띠가 알려 주므로 화살표를 띄우지 않는다. 홈 파기에 들어간 뒤에도 띄우지 않는다.
            if (interactor.InteriorMode)
            {
                if (slot == null && !interactor.CuttingWell) Mark(table.transform, KeyText(actions, "tutorial.bowl.startWell", "Use"), tableHeight);
                return;
            }
            if (slot == null) return;
            if (jidanTray == null)
            {
                GuideFetch(FindEmptyTray(), trayItem, slot.transform, "tutorial.bowl.takeTray", "tutorial.bowl.putWellTray");
                return;
            }
            GuideFetch(Find(jidanItem.FillKind), jidanItem, jidanTray.transform, "tutorial.bowl.takeJidanBag", "tutorial.bowl.row.moveJidan");
        }

        // 물건을 들고 있으면(팩째도 된다) 놓을 곳을, 아니면 가져올 물건을 가리킨다.
        private void GuideFetch(Item item, ShopItemData shopItem, Transform target, string takeKey, string putKey)
        {
            if (item == null) MarkBuy(shopItem);
            else if (Held(item)) Mark(target, Loc.Get(putKey), itemHeight);
            else
            {
                var place = Place(item);
                Mark(place.transform, Loc.Get(takeKey), itemHeight);
                SetFetch(place);
            }
        }

        // 홈에 꽂을 공용 트레이. 손에 든 것, 밖에 놓인 것, 상자 안의 것 순이다. 슬라이서에 꽂힌 것과 위에 다른 트레이가 겹친 것은 뺀다.
        private Item FindEmptyTray()
        {
            Item best = null;
            var bestScore = -1;
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                if (item.Data != trayItem.BagKind || !item.TryGetComponent<PieceContainer>(out var c) || !ForJidan(c)) continue;
                if (item.GetComponentInParent<ChickenSlicer>() != null || (item.TryGetComponent<TrayNest>(out var nest) && nest.HasUpper)) continue;
                var score = Held(item) ? 2 : item.GetComponentInParent<CardboardBox>() == null ? 1 : 0;
                if (score <= bestScore) continue;
                best = item;
                bestScore = score;
            }
            return best;
        }

        private void GuideSlice()
        {
            // 가는 동안은 안내하지 않는다.
            if (slicer.Running) return;
            if (!slicer.PanReady) GuideTray();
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
                // 튀긴 치킨을 꺼내 오는 것은 안내하지 않고, 넣을 곳만 들기 전부터 가리킨다.
                else Mark(slicer.transform, Loc.Get("tutorial.bowl.putChicken"), slicerHeight);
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

        // 밥이 있으면 보울에 밥을 담으라고만 한다. 보울을 들고 밥솥에 대든 주걱으로 뜨든 상관없다.
        private void GuideRice()
        {
            if (!pot.Cooked)
            {
                rice.Check();
                MarkLike(rice);
            }
            else if (Held(bowl)) Mark(pot.transform, Loc.Get("tutorial.bowl.row.rice"), cookerHeight);
            else
            {
                var place = Place(bowl.GetComponent<Item>());
                Mark(place.transform, Loc.Get("tutorial.bowl.row.rice"), itemHeight);
                SetFetch(place);
            }
        }

        // 손에 든 지단이 먼저다. 없으면 홈 트레이의 것, 그 밖의 것 순이다.
        private Item NextJidan()
        {
            var item = Find(jidanItem.FillKind);
            return (item == null || !InHand(item)) && jidanTray != null && jidanTray.Count > 0 ? jidanTray.Last : item;
        }

        // 낱개를 들었으면 보울을, 아니면 가져올 물건을 가리킨다.
        private void GuideTopping(Item item, ShopItemData shopItem, string takeKey, string putKey)
        {
            if (item == null) MarkBuy(shopItem);
            else if (InHand(item))
            {
                Mark(bowl.transform, Loc.Get(putKey), itemHeight);
                SetFetch(bowl.gameObject);
            }
            // 팩이나 상자째 들고 있는 동안은 안내하지 않는다.
            else if (!Held(item))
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
            if (Ready != null) return;
            if (bowl == null) bowl = ItemFactory.Create(bowlItem.BagPrefab, bowlItem.BagKind).GetComponent<RiceBowl>();
            if (!bowl.HasRice)
            {
                PutDown(bowl.GetComponent<Item>(), skipBowlArea);
                bowl.AddRice(pot.Cooked && pot.Grams >= skipRiceGrams ? pot.TakeCooked(skipRiceGrams) : skipRiceGrams);
            }
            if (!Covered)
            {
                var bag = Find(jidanItem.FillKind);
                if (jidanTray != null && jidanTray.Count == 0 && bag != null && Holder(bag) != null) jidanTray.PourFrom(Holder(bag));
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
