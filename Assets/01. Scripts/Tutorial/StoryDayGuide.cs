// 첫 스토리 단체를 배달하는 날(4일차)의 안내. 단체 박스 사기, 보울 더미로 밥 담기, 트레이나 봉지째 재료 얹기, 박스에 담아 봉고에 싣기까지 오른쪽 위 패널에 할 일을 보이고 다음 할 일을 가리킨다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Orders;
using Dosirak.Placement;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class StoryDayGuide : TutorialTask
    {
        [Header("진행")]
        [SerializeField] private TutorialGuide tutorial;
        [SerializeField] private StoryGroup story;
        [SerializeField] private StoryTrip trip;
        [Tooltip("이 스토리를 배달하는 날에만 안내한다.")]
        [SerializeField] private StoryOrderData order;
        [SerializeField] private PlayerInteractor interactor;
        [Tooltip("조작을 알려 주는 안내(밥 담기, 재료 얹기, 박스에 담기)는 이만큼 해 보면 그만 띄운다. 계란지단과 치킨은 따로 센다.")]
        [SerializeField] private int practiceCount = 2;

        [Header("화면")]
        [SerializeField] private TutorialPanelView hudPanel;
        [SerializeField] private TutorialPanelView desktopPanel;
        [SerializeField] private PcDesktop desktop;
        [SerializeField] private TutorialMarker marker;
        [SerializeField] private TutorialOutline outline;
        [Tooltip("불 끄는 안내가 떠 있는 동안은 기다린다. 같은 화살표를 쓴다.")]
        [SerializeField] private FireGuide fire;
        [Tooltip("이 안내에는 건너뛰기가 없어 숨겨 두는 줄(건너뛰기 글과 키 배경).")]
        [SerializeField] private GameObject[] hideRows;

        [Header("물건")]
        [SerializeField] private ShopItemData boxItem;
        [SerializeField] private ShopItemData bowlItem;
        [SerializeField] private ShopItemData jidanItem;
        [SerializeField] private ShopItemData chickenItem;
        [SerializeField] private RiceCooker cooker;
        [SerializeField] private RicePot pot;
        [SerializeField] private TutorialRice rice;
        [Tooltip("밥 담은 보울을 내려놓으라고 가리킬 작업대.")]
        [SerializeField] private Transform table;
        [Tooltip("박스를 실을 봉고.")]
        [SerializeField] private Transform van;
        [Tooltip("밥솥, 작업대, 박스, 봉고 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float cookerHeight = 0.4f;
        [SerializeField] private float tableHeight = 0.5f;
        [SerializeField] private float boxHeight = 0.25f;
        [SerializeField] private float vanHeight = 2f;

        private readonly Goal[] goals = new Goal[6];
        private readonly List<GroupBox> boxes = new List<GroupBox>();
        private bool showing;
        private int boxesHad;
        private int riced;
        private int topped;
        private int jidaned;
        private int chickened;
        private int finished;
        private int packed;
        // 아직 담지 않은 완성 보울, 계란지단이나 치킨을 얹을 보울, 빈 보울.
        private RiceBowl loose;
        private RiceBowl noJidan;
        private RiceBowl noChicken;
        private RiceBowl empty;
        private Transform shownMark;
        private string shownText;
        private GameObject shownFetch;
        // 외곽선을 그린 더미의 개수. 하나씩 집어 가면 다시 그린다.
        private int shownPile;
        private int shownState;

        private ItemData SlicedKind => chickenItem.FillKind.SlicedResult;
        private int BoxesNeeded => Mathf.CeilToInt((float)order.Count / boxItem.BagPrefab.GetComponent<GroupBox>().Capacity);
        private bool AllLoaded => story.Loaded >= order.Count;

        public override bool Finished => AllLoaded;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = Count("story.guide.row.box", AllLoaded ? BoxesNeeded : boxesHad, BoxesNeeded);
                goals[1] = Count("story.guide.row.rice", riced, order.Count);
                goals[2] = Count("story.guide.row.topping", topped, order.Count);
                goals[3] = Count("story.guide.row.finish", finished, order.Count);
                goals[4] = Count("story.guide.row.pack", packed, order.Count);
                goals[5] = Count("story.guide.row.load", story.Loaded, order.Count);
                return goals;
            }
        }

        private static Goal Count(string key, int have, int count) => new Goal { Label = Loc.Get(key), Have = Mathf.Min(have, count), Count = count };

        private void Update()
        {
            var on = story.IsDeliveryDay && story.Active == order && !tutorial.Running && !trip.Away && !fire.Showing;
            if (on != showing) Show(on);
            if (!on) return;
            var pcOn = desktop.IsOn;
            hudPanel.SetShown(!pcOn);
            marker.SetVisible(!pcOn);
            outline.enabled = !pcOn;
            if (Tick()) Refresh();
        }

        private void Show(bool on)
        {
            showing = on;
            foreach (var row in hideRows) row.SetActive(!on);
            hudPanel.SetShown(on);
            desktopPanel.SetShown(on, true);
            marker.Hide();
            outline.Clear();
            shownMark = null;
            shownText = null;
            shownFetch = null;
            shownState = 0;
            if (!on)
            {
                desktop.SetHighlights(new Dictionary<ShopItemData, int>());
                return;
            }
            var title = Loc.Get("story.guide.title");
            var desc = Loc.Get("story.guide.desc", order.Menu.DisplayName, order.Count);
            hudPanel.SetText(title, desc);
            desktopPanel.SetText(title, desc);
        }

        // 다음에 할 일이나 개수가 바뀔 때만 화면을 고친다.
        private void Refresh()
        {
            if (MarkTarget != shownMark || MarkText != shownText)
            {
                shownMark = MarkTarget;
                shownText = MarkText;
                if (shownMark != null) marker.Show(shownMark, shownText, MarkHeight);
                else marker.Hide();
            }
            var pile = Fetch != null && Fetch.TryGetComponent<TrayNest>(out var nest) ? nest.StackCount : 0;
            if (Fetch != shownFetch || pile != shownPile)
            {
                outline.Clear();
                shownFetch = Fetch;
                shownPile = pile;
                if (shownFetch != null) outline.Add(shownFetch, false, true);
            }
            var left = new Dictionary<ShopItemData, int>();
            if (ToBuy != null) left[ToBuy] = ToBuy == boxItem ? BoxesNeeded - boxesHad : 1;
            var state = ToBuy != null ? ToBuy.GetHashCode() : 1;
            foreach (var goal in Goals) state = System.HashCode.Combine(state, goal.Have);
            if (state == shownState) return;
            shownState = state;
            var rows = new List<TutorialPanelView.Row>();
            foreach (var goal in Goals) rows.Add(tutorial.GoalRow(goal.Label, goal.Have, goal.Count));
            hudPanel.SetRows(rows);
            desktopPanel.SetRows(rows);
            desktop.SetHighlights(left);
        }

        public override void Check()
        {
            Mark(null, "", 0f);
            CountAll();
            if (AllLoaded) Mark(van, Loc.Get("story.guide.depart"), vanHeight);
            else if (boxesHad < BoxesNeeded && packed + story.Loaded < order.Count) MarkBuy(boxItem);
            else if (ReadyBox() is GroupBox full) GuideLoad(full);
            else if (riced < Mathf.Min(practiceCount, order.Count)) GuideRice();
            else if (jidaned < practiceCount) GuideTopping(noJidan, jidanItem.FillKind);
            else if (chickened < practiceCount) GuideTopping(noChicken, SlicedKind);
            // 담는 법은 다 만든 뒤에 알려 준다.
            else if (loose != null && finished >= order.Count && packed < practiceCount) GuidePack();
        }

        private void CountAll()
        {
            boxes.Clear();
            boxes.AddRange(FindObjectsByType<GroupBox>(FindObjectsInactive.Exclude));
            boxesHad = Mathf.Max(boxesHad, boxes.Count);
            riced = topped = jidaned = chickened = finished = packed = 0;
            loose = noJidan = noChicken = empty = null;
            foreach (var b in FindObjectsByType<RiceBowl>(FindObjectsInactive.Exclude))
            {
                if (!b.HasRice)
                {
                    // 밖에 놓인 것, 상자 안의 것, 손에 든 것 순으로, 그중 가장 높은 더미를 고른다.
                    if (empty == null || Rank(b) > Rank(empty) || (Rank(b) == Rank(empty) && Piled(b) > Piled(empty))) empty = b;
                    continue;
                }
                riced++;
                if (b.HasJidan && b.HasChicken) topped++;
                var open = b.Menu == null && !Held(b);
                if (b.HasJidan) jidaned++;
                else if (open && noJidan == null) noJidan = b;
                if (b.HasChicken) chickened++;
                else if (open && noChicken == null) noChicken = b;
                if (b.Menu != order.Menu || !b.HasSauce) continue;
                finished++;
                if (b.GetComponentInParent<GroupBox>() != null || b.GetComponentInParent<TakeoutBag>() != null) packed++;
                else if (loose == null || Held(b)) loose = b;
            }
        }

        private int Rank(RiceBowl b) => Held(b) ? 0 : b.GetComponentInParent<CardboardBox>() == null ? 2 : 1;

        private static int Piled(RiceBowl b) => b.TryGetComponent<TrayNest>(out var nest) ? nest.StackCount : 1;

        // 아직 싣지 않은 박스 중 가득 찼거나, 남은 것을 모두 담아 이제 실으면 되는 것.
        private GroupBox ReadyBox()
        {
            foreach (var box in boxes)
                if (box.Foods.Count > 0 && !box.transform.IsChildOf(van) && (box.IsFull || packed >= order.Count)) return box;
            return null;
        }

        private void GuideLoad(GroupBox box)
        {
            if (Held(box))
            {
                Mark(van, Loc.Get("story.guide.toVan"), vanHeight);
                return;
            }
            Mark(box.transform, Loc.Get("story.guide.takeBox"), boxHeight);
            SetFetch(box.gameObject);
        }

        // 보울 더미를 든 채 밥솥을 누르면 맨 위 보울에 밥이 담기고, 작업대를 누르면 그 보울만 내려놓는다.
        private void GuideRice()
        {
            var held = interactor.HeldWhole != null && interactor.HeldWhole.TryGetComponent<TrayNest>(out var nest) ? nest.TopItem.GetComponent<RiceBowl>() : null;
            // 하나만 들었으면 아직 더미를 든 것이 아니다. 놓인 더미가 있으면 그것을 계속 가리킨다.
            if (held != null && !held.HasRice && Piled(held) < 2 && empty != null && !Held(empty) && Piled(empty) > 1) held = null;
            if (held != null && held.HasRice) Mark(table, Loc.Get("story.guide.putBowl"), tableHeight);
            else if (!pot.Cooked)
            {
                rice.CheckFull();
                MarkLike(rice);
            }
            else if (held != null) Mark(cooker.transform, Loc.Get(cooker.LidOpen ? "story.guide.scoop" : "tutorial.rice.openLid"), cookerHeight);
            else if (empty == null) MarkBuy(bowlItem);
            else
            {
                var stack = empty.TryGetComponent<TrayNest>(out var pile) ? pile.BottomItem : empty.GetComponent<Item>();
                // 열린 상자에 든 더미는 상자가 아니라 더미를 가리킨다.
                var box = stack.GetComponentInParent<CardboardBox>();
                var place = box != null && box.IsOpen ? stack.gameObject : Place(stack);
                Mark(place.transform, Loc.Get("story.guide.takeBowls"), itemHeight);
                SetFetch(place);
            }
        }

        // 재료가 든 트레이나 봉지를 통째로 들고 보울을 누르면 하나씩 얹는다.
        private void GuideTopping(RiceBowl bowl, ItemData kind)
        {
            if (bowl == null) return;
            var item = Find(kind);
            if (item == null)
            {
                if (kind == jidanItem.FillKind) MarkBuy(jidanItem);
                return;
            }
            if (Held(item))
            {
                Mark(bowl.transform, Loc.Get("story.guide.putTopping"), itemHeight);
                SetFetch(bowl.gameObject);
                return;
            }
            var place = Place(item);
            Mark(place.transform, Loc.Get("story.guide.takeTopping", item.Data.DisplayName), itemHeight);
            SetFetch(place);
        }

        // 박스를 통째로 든 채 완성한 도시락을 왼쪽 클릭하면 하나씩 담긴다.
        private void GuidePack()
        {
            // 위에 다른 박스가 얹힌 것은 채울 수 없다.
            var open = boxes.FindAll(b => !b.IsFull && !b.transform.IsChildOf(van) && !b.GetComponent<StackTop>().Loaded);
            var box = open.Find(b => Held(b)) ?? open.Find(b => true);
            if (box == null) return;
            if (Held(loose)) Mark(box.transform, Loc.Get("story.guide.putBox"), boxHeight);
            else if (Held(box))
            {
                Mark(loose.transform, Loc.Get("story.guide.fillBox"), itemHeight);
                SetFetch(loose.gameObject);
            }
            else
            {
                Mark(box.transform, Loc.Get("story.guide.takeBox"), boxHeight);
                SetFetch(box.gameObject);
            }
        }

        // 개발자 패널의 단계 스킵은 이 안내를 다루지 않는다.
        public override void Complete() { }
    }
}
