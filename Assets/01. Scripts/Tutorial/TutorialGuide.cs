// 튜토리얼 진행. 오른쪽 위 패널과 PC 바탕화면 오른쪽 패널에 단계와 할 일 체크 줄을 보이고, 화살표와 강조로 지금 할 일을 안내한다. 4단계까지는 영업을 열 수 없고, 건너뛰기 키를 길게 누르면 끝낸다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Orders;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

namespace Dosirak.Tutorial
{
    public class TutorialGuide : MonoBehaviour
    {
        [System.Serializable]
        private class PurchaseGoal
        {
            public ShopItemData item;
            public int count = 1;
        }

        private enum Stage { Buy, Carry, Fry, Rice, Open, Bowl, Pack, Deliver, Close, Done, Skipped }

        [SerializeField] private PcDesktop desktop;
        [SerializeField] private ShopWindow window;
        [SerializeField] private TutorialMarker marker;
        [Tooltip("4단계까지 영업을 열지 못하게 막을 영업 하루.")]
        [SerializeField] private BusinessDay day;

        [Header("건너뛰기")]
        [SerializeField] private InputActionAsset actions;
        [Tooltip("건너뛰기 안내 글. HUD 패널 맨 아래 오른쪽 줄이다. 키 이름은 액션 바인딩에서 읽는다.")]
        [SerializeField] private TMP_Text skipText;
        [Tooltip("건너뛰기 글의 키 글자 뒤에 까는 키 모양 배경. 패널 안에서 레이아웃을 무시하고 글 바로 앞 형제로 둔다.")]
        [SerializeField] private RectTransform keyBackground;
        [Tooltip("키 글자 양옆에 띄울 거리(캔버스 단위). 키 배경이 옆 글자에 닿지 않게 한다.")]
        [SerializeField] private float keyGap = 9f;
        [Tooltip("건너뛰기 키를 누르는 동안 차는 원형 게이지(Filled Radial). 조준점 가운데에 하나, 키 배경 둘레에 하나다.")]
        [SerializeField] private Image aimGauge;
        [SerializeField] private Image textGauge;
        [Tooltip("건너뛰기 키를 이만큼(초) 누르고 있으면 튜토리얼을 끝낸다.")]
        [SerializeField] private float skipHoldSeconds = 1.5f;

        [Header("패널")]
        [Tooltip("화면 오른쪽 위 패널. PC를 쓰는 동안 페이드로 숨긴다.")]
        [SerializeField] private TutorialPanelView hudPanel;
        [Tooltip("PC 바탕화면 오른쪽의 같은 패널. 바탕화면에 늘 붙어 있다. 앱 창이 열리면 창이 그 위를 덮는다.")]
        [SerializeField] private TutorialPanelView desktopPanel;
        [Tooltip("할 일 줄의 개수(0/1) 색. 아직 못 했을 때.")]
        [SerializeField] private Color pendingCountColor = new Color(0.78f, 0.25f, 0.2f);
        [Tooltip("할 일 줄의 개수(1/1) 색. 다 했을 때.")]
        [SerializeField] private Color doneCountColor = new Color(0.25f, 0.6f, 0.3f);

        [Header("1단계. 재료 구매")]
        [SerializeField] private List<PurchaseGoal> buyGoals = new List<PurchaseGoal>();
        [Tooltip("화살표가 가리킬 PC 자리.")]
        [SerializeField] private Transform pcTarget;

        [Header("2단계. 택배 상자 옮기기")]
        [SerializeField] private DeliveryZone delivery;
        [Tooltip("옮길 상자에 벽을 뚫고 보이는 외곽선을 그린다.")]
        [SerializeField] private TutorialOutline outline;
        [Tooltip("상자를 옮겨 놓을 주방 안(월드 좌표). 상자를 든 사람이나 놓인 상자가 이 안에 들어오면 옮긴 것으로 본다.")]
        [SerializeField] private Bounds kitchenArea;
        [Tooltip("상자 바닥에서 화살표 기준 높이까지(m). 상자 위에 뜨게 한다.")]
        [SerializeField] private float boxMarkerHeight = 0.25f;

        [Header("3단계. 치킨 튀기기")]
        [SerializeField] private TutorialFry fry;
        [Tooltip("튀긴 뒤 워머에 넣기까지. 3단계 전체를 맡는다.")]
        [SerializeField] private TutorialWarm warm;
        [Tooltip("튀김이 식는다고 트레이 위에, 워머는 식지 않는다고 워머 위에 잠깐 알리는 패널.")]
        [SerializeField] private TutorialNotice notice;
        [Tooltip("트레이와 워머 원점에서 알림 패널 밑까지의 높이(m).")]
        [SerializeField] private float trayNoticeHeight = 0.2f;
        [SerializeField] private float warmerNoticeHeight = 0.65f;

        [Header("4단계. 밥하기")]
        [SerializeField] private TutorialRice rice;

        [Header("5단계. 가게 열기, 6단계. 치킨마요 만들기, 7단계. 포장해서 건네기")]
        [SerializeField] private TutorialOpen open;
        [SerializeField] private TutorialBowl bowl;
        [SerializeField] private TutorialPack pack;

        [Header("8단계. 배달 주문")]
        [SerializeField] private TutorialDeliver deliver;
        [Tooltip("봉투를 올린 픽업대에서 알림 패널 밑까지의 높이(m).")]
        [SerializeField] private float pickupNoticeHeight = 0.45f;

        [Header("9단계. 마감과 퇴근")]
        [SerializeField] private TutorialClose close;

        [Header("시험용 단계 스킵 (개발자 패널)")]
        [Tooltip("2단계를 스킵할 때 상자를 늘어놓을 주방 바닥(월드 좌표).")]
        [SerializeField] private Bounds skipBoxArea;

        // 도착한 튜토리얼 상자 하나. 한 번 주방에 들어오면 다시 나가도 옮긴 것으로 둔다.
        private class Parcel
        {
            public ShopItemData Item;
            public GameObject Box;
            public bool Moved;
        }

        private readonly List<Parcel> parcels = new List<Parcel>();
        private Transform markedBox;
        // 3단계부터 단계마다 하나씩 맡는 진행과, 지금 띄운 화살표, 외곽선, 할 일 상태.
        private TutorialTask task;
        private Transform taskMark;
        private string taskText;
        private GameObject taskFetch;
        private int taskState;
        private bool skipping;
        // 튀김이 식는다는 알림을 띄웠는지. 3단계에서 치킨을 트레이에 다 담으면 한 번만 띄운다.
        private bool coolNoticed;
        private int shownPending;
        private Stage stage;
        private readonly Dictionary<ShopItemData, int> bought = new Dictionary<ShopItemData, int>();
        private InputAction skip;
        private float skipHeld;

        private void Awake()
        {
            window.Purchased += OnPurchased;
            delivery.Delivered += OnDelivered;
            skip = actions.FindActionMap("Player", true).FindAction("SkipTutorial", true);
        }

        private void OnDestroy()
        {
            if (window != null) window.Purchased -= OnPurchased;
            if (delivery != null) delivery.Delivered -= OnDelivered;
        }

        private void Start()
        {
            var key = skip.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
            skipText.text = Loc.Get("tutorial.skip", $"<space={keyGap}>{key}<space={keyGap}>");
            day.OpenLocked = true;
            day.LeaveLocked = true;
            ShowSkipGauge(0f);
            Begin(Stage.Buy);
        }

        private void Update()
        {
            if (stage >= Stage.Done) return;
            var pcOn = desktop.IsOn;
            hudPanel.SetShown(!pcOn);
            if (stage == Stage.Carry) UpdateCarry();
            else if (task != null) UpdateTask();
            marker.SetVisible(!pcOn);
            // PC 화면을 가리지 않게 PC를 쓰는 동안은 외곽선도 숨긴다.
            outline.enabled = !pcOn;
            if (pcOn) notice.Hide();
            UpdateSkip();
            PlaceKeyBackground();
        }

        // 건너뛰기 키를 skipHoldSeconds 동안 누르고 있으면 튜토리얼을 끝낸다. 누르는 동안 게이지가 차고, 떼면 처음부터 다시 센다.
        private void UpdateSkip()
        {
            skipHeld = skip.IsPressed() ? skipHeld + Time.unscaledDeltaTime : 0f;
            ShowSkipGauge(skipHeld / skipHoldSeconds);
            if (skipHeld >= skipHoldSeconds) Begin(Stage.Skipped);
        }

        // 두 게이지를 progress(0~1)만큼 채운다. 0이면 숨긴다.
        private void ShowSkipGauge(float progress)
        {
            var show = progress > 0f;
            foreach (var gauge in new[] { aimGauge, textGauge })
            {
                if (gauge == null) continue;
                if (gauge.gameObject.activeSelf != show) gauge.gameObject.SetActive(show);
                gauge.fillAmount = Mathf.Clamp01(progress);
            }
        }

        // 키 배경을 건너뛰기 글의 첫 글자(키 이름) 가운데에 맞춘다. 키 배경은 글 바로 앞 형제라 글자 뒤에 그려진다.
        private void PlaceKeyBackground()
        {
            if (keyBackground == null || skipText.textInfo.characterCount == 0) return;
            var first = skipText.textInfo.characterInfo[0];
            keyBackground.position = skipText.transform.TransformPoint((first.bottomLeft + first.topRight) * 0.5f);
        }

        private void SetText(string title, string desc)
        {
            hudPanel.SetText(title, desc);
            desktopPanel.SetText(title, desc);
        }

        private void Begin(Stage next)
        {
            var openBegun = stage >= Stage.Open;
            stage = next;
            task = null;
            switch (stage)
            {
                case Stage.Buy:
                    SetText(Loc.Get("tutorial.buy.title"), Loc.Get("tutorial.buy.desc"));
                    marker.Show(pcTarget, Loc.Get("tutorial.buy.marker"));
                    break;
                case Stage.Carry:
                    SetText(Loc.Get("tutorial.carry.title"), Loc.Get("tutorial.carry.desc"));
                    marker.Hide();
                    foreach (var p in parcels) outline.Add(p.Box);
                    break;
                case Stage.Fry:
                    SetText(Loc.Get("tutorial.fry.title"), Loc.Get("tutorial.fry.desc"));
                    BeginTask(warm);
                    break;
                case Stage.Rice:
                    SetText(Loc.Get("tutorial.rice.title"), Loc.Get("tutorial.rice.desc"));
                    BeginTask(rice);
                    notice.Show(warm.FilledWarmer, Loc.Get("tutorial.warm.keepNotice"), warmerNoticeHeight);
                    break;
                case Stage.Open:
                    SetText(Loc.Get("tutorial.open.title"), Loc.Get("tutorial.open.desc"));
                    day.OpenLocked = false;
                    open.Begin();
                    BeginTask(open);
                    break;
                case Stage.Bowl:
                    SetText(Loc.Get("tutorial.bowl.title"), Loc.Get("tutorial.bowl.desc"));
                    BeginTask(bowl);
                    break;
                case Stage.Pack:
                    SetText(Loc.Get("tutorial.pack.title"), Loc.Get("tutorial.pack.desc"));
                    BeginTask(pack);
                    break;
                case Stage.Deliver:
                    SetText(Loc.Get("tutorial.deliver.title"), Loc.Get("tutorial.deliver.desc"));
                    deliver.Begin();
                    BeginTask(deliver);
                    break;
                case Stage.Close:
                    deliver.End();
                    day.LeaveLocked = false;
                    notice.Show(deliver.Pickup, Loc.Get("tutorial.deliver.notice"), pickupNoticeHeight);
                    SetText(Loc.Get("tutorial.close.title"), Loc.Get("tutorial.close.desc"));
                    close.Begin();
                    BeginTask(close);
                    break;
                // 퇴근해 다음 날이 되면 끝난다. 건너뛴 것과 똑같이 패널을 없애고 평소 영업으로 돌린다.
                case Stage.Done:
                case Stage.Skipped:
                    if (openBegun)
                    {
                        open.End(stage == Stage.Skipped);
                        deliver.End();
                        close.End();
                    }
                    notice.Hide();
                    ShowSkipGauge(0f);
                    marker.Hide();
                    outline.Clear();
                    hudPanel.SetShown(false);
                    desktopPanel.SetShown(false, true);
                    day.OpenLocked = false;
                    day.LeaveLocked = false;
                    break;
            }
            ShowRows();
        }

        // 지금 단계 번호(1부터). 끝났거나 건너뛰었으면 0.
        public int CurrentStep => stage < Stage.Done ? (int)stage + 1 : 0;
        public const int StepCount = (int)Stage.Done;

        // 지금 단계부터 step단계까지 차례로 끝낸 상태로 만든다(개발자 패널).
        public void SkipThrough(int step)
        {
            if (!skipping) StartCoroutine(SkipSteps(step));
        }

        private System.Collections.IEnumerator SkipSteps(int step)
        {
            skipping = true;
            while (CurrentStep > 0 && CurrentStep <= step)
            {
                var before = stage;
                CompleteStage();
                // 상자의 내용물은 다음 프레임에 채워진다. 단계는 평소처럼 스스로 넘어가고, 1초가 지나도 못 넘어가면 그만둔다.
                yield return null;
                for (var wait = 0f; stage == before && wait < 1f; wait += Time.unscaledDeltaTime) yield return null;
                if (stage == before)
                {
                    Debug.LogWarning($"튜토리얼 {CurrentStep}단계를 스킵하지 못했다.");
                    break;
                }
            }
            skipping = false;
        }

        private void CompleteStage()
        {
            switch (stage)
            {
                case Stage.Buy:
                    // 마지막 상품을 사는 순간 2단계로 넘어간다.
                    foreach (var goal in buyGoals)
                        if (Bought(goal.item) < goal.count) window.BuyNow(goal.item, goal.count - Bought(goal.item));
                    delivery.ArriveNow();
                    break;
                case Stage.Carry:
                    delivery.ArriveNow();
                    foreach (var p in parcels)
                    {
                        if (p.Moved || p.Box == null || kitchenArea.Contains(p.Box.transform.position)) continue;
                        // 상자 없이 온 쌀 포대는 물건으로 들어 옮긴다. 위에 쌓인 것도 함께 온다.
                        var bare = p.Box.TryGetComponent<Item>(out var item);
                        if (!TutorialTask.TryFindSpot(skipBoxArea, bare ? item.LocalBox.size : DeliveryZone.BoxSize(p.Box.transform), out var spot)) continue;
                        if (!bare)
                        {
                            p.Box.transform.SetPositionAndRotation(spot, Quaternion.identity);
                            continue;
                        }
                        item.Hold(transform);
                        item.PlaceAt(new Pose(spot, Quaternion.identity));
                    }
                    break;
                case Stage.Fry:
                    if (warm.Missing != null) window.BuyNow(warm.Missing, 1);
                    delivery.ArriveNow();
                    warm.Complete();
                    break;
                case Stage.Rice:
                    rice.Complete();
                    break;
                case Stage.Open:
                    open.Complete();
                    break;
                case Stage.Bowl:
                    bowl.Complete();
                    break;
                case Stage.Pack:
                    pack.Complete();
                    break;
                case Stage.Deliver:
                    deliver.Complete();
                    break;
                case Stage.Close:
                    close.Complete();
                    break;
            }
        }

        private void OnPurchased(ShopItemData item, int count)
        {
            if (stage != Stage.Buy) return;
            bought[item] = Bought(item) + count;
            if (buyGoals.TrueForAll(g => Bought(g.item) >= g.count)) Begin(Stage.Carry);
            else ShowRows();
        }

        // 1단계에서 살 상품의 상자만 센다. 1단계가 끝나기 전에 먼저 도착한 상자도 기억해 두고, 2단계에 들어가면 강조한다.
        private void OnDelivered(ShopItemData item, GameObject box)
        {
            if (stage != Stage.Buy && stage != Stage.Carry) return;
            if (!buyGoals.Exists(g => g.item == item)) return;
            parcels.Add(new Parcel { Item = item, Box = box });
            if (stage == Stage.Carry) outline.Add(box);
        }

        // 주방에 들어온 상자를 체크하고, 남은 상자 하나에 화살표를 띄운다. 모두 옮기면 다음 단계로 넘어간다.
        private void UpdateCarry()
        {
            var changed = false;
            foreach (var p in parcels)
            {
                // 손에 든 상자는 플레이어 밑에 붙으므로 루트 위치가 든 사람의 위치다. 벽 너머로 내민 상자를 들어온 것으로 세지 않는다.
                // 버려서 없어진 상자는 옮긴 것으로 본다.
                if (p.Moved || (p.Box != null && !kitchenArea.Contains(p.Box.transform.root.position))) continue;
                p.Moved = true;
                outline.Remove(p.Box);
                changed = true;
            }
            var pending = 0;
            foreach (var goal in buyGoals) pending += delivery.PendingBoxes(goal.item);
            if (pending == 0 && parcels.TrueForAll(p => p.Moved))
            {
                Begin(Stage.Fry);
                return;
            }
            if (changed || pending != shownPending) ShowRows();
            shownPending = pending;

            // 상자를 들고 있는 동안은 화살표를 숨긴다.
            var held = parcels.Exists(p => !p.Moved && p.Box.transform.parent != null);
            var next = held ? null : parcels.Find(p => !p.Moved)?.Box.transform;
            if (next == markedBox) return;
            markedBox = next;
            if (next != null) marker.Show(next, Loc.Get("tutorial.carry.marker"), boxMarkerHeight);
            else marker.Hide();
        }

        private void BeginTask(TutorialTask next)
        {
            task = next;
            taskMark = null;
            taskText = null;
            taskFetch = null;
            taskState = 0;
            marker.Hide();
            outline.Clear();
            task.Check();
        }

        // 다음에 할 일이 바뀔 때만 화살표, 외곽선, 할 일 줄을 고친다. 알림을 띄운 동안은 화살표를 미룬다.
        private void UpdateTask()
        {
            if (!task.Tick()) return;
            if (task.Finished)
            {
                Begin(stage + 1);
                return;
            }
            if (stage == Stage.Fry && fry.Finished && !coolNoticed)
            {
                coolNoticed = true;
                notice.Show(fry.FilledTray, Loc.Get("tutorial.warm.notice"), trayNoticeHeight);
                marker.Hide();
                outline.Clear();
                taskMark = null;
                taskFetch = null;
            }
            if (!notice.IsShowing && (task.MarkTarget != taskMark || task.MarkText != taskText))
            {
                taskMark = task.MarkTarget;
                taskText = task.MarkText;
                if (taskMark != null) marker.Show(taskMark, taskText, task.MarkHeight);
                else marker.Hide();
            }
            if (!notice.IsShowing && task.Fetch != taskFetch)
            {
                outline.Clear();
                taskFetch = task.Fetch;
                if (taskFetch != null) outline.Add(taskFetch);
            }
            var state = task.ToBuy != null ? task.ToBuy.GetHashCode() : 1;
            foreach (var goal in task.Goals) state = System.HashCode.Combine(state, goal.Have);
            if (state == taskState) return;
            taskState = state;
            ShowRows();
        }

        private int Bought(ShopItemData item) => bought.TryGetValue(item, out var n) ? n : 0;

        // 할 일 줄 하나. 개수가 차면 체크하고 개수 색을 바꾼다.
        // showCount가 꺼져 있으면 0/1 없이 할 일만 적는다. 워머 놓기, 기름 붓기처럼 개수와 상관없는 일이다.
        private TutorialPanelView.Row GoalRow(string label, int have, int count, bool showCount = true)
        {
            var done = have >= count;
            if (!showCount) return new TutorialPanelView.Row { Text = label, Done = done };
            var color = "#" + ColorUtility.ToHtmlStringRGB(done ? doneCountColor : pendingCountColor);
            return new TutorialPanelView.Row { Text = Loc.Get("tutorial.goal", label, have, count, color), Done = done };
        }

        // 지금 단계의 할 일 줄을 다시 그리고, 아직 다 사지 않은 상품을 PC에서 강조한다.
        private void ShowRows()
        {
            var rows = new List<TutorialPanelView.Row>();
            var left = new Dictionary<ShopItemData, int>();
            if (stage == Stage.Buy)
            {
                foreach (var goal in buyGoals)
                {
                    var have = Mathf.Min(Bought(goal.item), goal.count);
                    rows.Add(GoalRow(goal.item.DisplayName, have, goal.count));
                    if (have < goal.count) left[goal.item] = goal.count - have;
                }
            }
            else if (stage == Stage.Carry)
            {
                foreach (var goal in buyGoals)
                {
                    var boxes = parcels.FindAll(p => p.Item == goal.item);
                    rows.Add(GoalRow(goal.item.ComesBare ? goal.item.DisplayName : Loc.Get("box.title", goal.item.DisplayName), boxes.FindAll(p => p.Moved).Count, boxes.Count + delivery.PendingBoxes(goal.item)));
                }
            }
            else if (task != null)
            {
                foreach (var goal in task.Goals) rows.Add(GoalRow(goal.Label, goal.Have, goal.Count, goal.Count > 1));
                if (task.ToBuy != null) left[task.ToBuy] = 1;
            }
            hudPanel.SetRows(rows);
            // 줄은 본 뒤에 붙으므로 건너뛰기 글을 다시 맨 아래로 보내고, 키 배경을 그 바로 앞에 둔다.
            if (keyBackground != null) keyBackground.SetAsLastSibling();
            skipText.transform.SetAsLastSibling();
            desktopPanel.SetRows(rows);
            desktop.SetHighlights(left);
        }
    }
}
