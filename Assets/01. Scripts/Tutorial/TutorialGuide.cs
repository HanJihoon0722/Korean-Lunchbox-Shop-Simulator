// 튜토리얼 진행. 오른쪽 위 패널과 PC 바탕화면 오른쪽 패널에 단계와 할 일 체크 줄을 보이고, 화살표와 강조로 지금 할 일을 안내한다. 진행 중에는 영업을 열 수 없고, 건너뛰기 키를 길게 누르면 끝낸다
using System.Collections.Generic;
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

        private enum Stage { Buy, Carry, Fry, Done, Skipped }

        [SerializeField] private PcDesktop desktop;
        [SerializeField] private ShopWindow window;
        [SerializeField] private TutorialMarker marker;
        [Tooltip("튜토리얼 동안 영업을 열지 못하게 막을 영업 하루.")]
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

        // 도착한 튜토리얼 상자 하나. 한 번 주방에 들어오면 다시 나가도 옮긴 것으로 둔다.
        private class Parcel
        {
            public ShopItemData Item;
            public GameObject Box;
            public bool Moved;
        }

        private readonly List<Parcel> parcels = new List<Parcel>();
        private Transform markedBox;
        // 3단계에서 지금 띄운 화살표와 외곽선, 할 일 개수.
        private Transform fryMark;
        private string fryText;
        private GameObject fryFetch;
        private int fryState = -1;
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
            ShowSkipGauge(0f);
            Begin(Stage.Buy);
        }

        private void Update()
        {
            if (stage == Stage.Skipped) return;
            var pcOn = desktop.IsOn;
            hudPanel.SetShown(!pcOn);
            if (stage == Stage.Carry) UpdateCarry();
            else if (stage == Stage.Fry) UpdateFry();
            marker.SetVisible(!pcOn);
            // PC 화면을 가리지 않게 PC를 쓰는 동안은 외곽선도 숨긴다.
            outline.enabled = !pcOn;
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
            stage = next;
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
                    marker.Hide();
                    outline.Clear();
                    break;
                case Stage.Done:
                    SetText(Loc.Get("tutorial.done.title"), Loc.Get("tutorial.done.desc"));
                    marker.Hide();
                    outline.Clear();
                    break;
                case Stage.Skipped:
                    ShowSkipGauge(0f);
                    marker.Hide();
                    outline.Clear();
                    hudPanel.SetShown(false);
                    desktopPanel.SetShown(false, true);
                    day.OpenLocked = false;
                    break;
            }
            ShowRows();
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

        // 다음에 할 일이 바뀔 때만 화살표, 외곽선, 할 일 줄을 고친다. 트레이에 다 담으면 끝난다.
        private void UpdateFry()
        {
            if (!fry.Tick()) return;
            if (fry.Finished)
            {
                Begin(Stage.Done);
                return;
            }
            if (fry.MarkTarget != fryMark || fry.MarkText != fryText)
            {
                fryMark = fry.MarkTarget;
                fryText = fry.MarkText;
                if (fryMark != null) marker.Show(fryMark, fryText, fry.MarkHeight);
                else marker.Hide();
            }
            if (fry.Fetch != fryFetch)
            {
                outline.Clear();
                fryFetch = fry.Fetch;
                if (fryFetch != null) outline.Add(fryFetch);
            }
            var state = System.HashCode.Combine(fry.OilDone, fry.CanDone, fry.PowerDone, fry.InBasket, fry.Cooked, fry.Trayed);
            if (state == fryState) return;
            fryState = state;
            ShowRows();
        }

        private int Bought(ShopItemData item) => bought.TryGetValue(item, out var n) ? n : 0;

        // 할 일 줄 하나. 개수가 차면 체크하고 개수 색을 바꾼다.
        private TutorialPanelView.Row GoalRow(string label, int have, int count)
        {
            var done = have >= count;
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
                    rows.Add(GoalRow(Loc.Get("box.title", goal.item.DisplayName), boxes.FindAll(p => p.Moved).Count, boxes.Count + delivery.PendingBoxes(goal.item)));
                }
            }
            else if (stage == Stage.Fry)
            {
                rows.Add(GoalRow(Loc.Get("tutorial.fry.row.oil"), fry.OilDone, 1));
                rows.Add(GoalRow(Loc.Get("tutorial.fry.row.can"), fry.CanDone, 1));
                rows.Add(GoalRow(Loc.Get("tutorial.fry.row.power"), fry.PowerDone, 1));
                rows.Add(GoalRow(Loc.Get("tutorial.fry.row.basket"), fry.InBasket, fry.GoalCount));
                rows.Add(GoalRow(Loc.Get("tutorial.fry.row.cook"), fry.Cooked, fry.GoalCount));
                rows.Add(GoalRow(Loc.Get("tutorial.fry.row.tray"), fry.Trayed, fry.GoalCount));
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
