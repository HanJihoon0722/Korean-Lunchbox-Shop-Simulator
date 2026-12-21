// 튜토리얼 진행. 오른쪽 위 패널과 PC 바탕화면 오른쪽 패널에 단계와 할 일 체크 줄을 보이고, 화살표와 강조로 지금 할 일을 안내한다. 진행 중에는 영업을 열 수 없고, 건너뛰기 키를 길게 누르면 끝낸다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Orders;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;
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

        private enum Stage { Buy, Done, Skipped }

        [SerializeField] private PcDesktop desktop;
        [SerializeField] private ShopWindow window;
        [SerializeField] private TutorialMarker marker;
        [Tooltip("튜토리얼 동안 영업을 열지 못하게 막을 영업 하루.")]
        [SerializeField] private BusinessDay day;

        [Header("건너뛰기")]
        [SerializeField] private InputActionAsset actions;
        [Tooltip("키 칩 본을 가진 설명 패널. 건너뛰기 칩을 같은 모양으로 만든다.")]
        [SerializeField] private InfoPanel infoPanel;
        [Tooltip("건너뛰기 칩을 넣을 자리. HUD 패널 오른쪽 위에 둔다.")]
        [SerializeField] private Transform skipChipParent;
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

        private Stage stage;
        private readonly Dictionary<ShopItemData, int> bought = new Dictionary<ShopItemData, int>();
        private InputAction skip;
        private float skipHeld;
        private Image skipRing;

        private void Awake()
        {
            window.Purchased += OnPurchased;
            skip = actions.FindActionMap("Player", true).FindAction("SkipTutorial", true);
        }

        private void OnDestroy()
        {
            if (window != null) window.Purchased -= OnPurchased;
        }

        // InfoPanel.Awake가 칩 본을 꺼 둔 뒤에 칩을 만들어야 해서 Start에서 만든다.
        private void Start()
        {
            var chip = infoPanel.MakeChip(skipChipParent, new ActionHint(skip, Loc.Get("tutorial.skip"), hold: true));
            foreach (var image in chip.GetComponentsInChildren<Image>(true))
                if (image.name == "고리") skipRing = image;
            if (skipRing != null)
            {
                skipRing.type = Image.Type.Filled;
                skipRing.fillMethod = Image.FillMethod.Radial360;
                skipRing.fillOrigin = (int)Image.Origin360.Top;
                skipRing.fillClockwise = true;
            }
            day.OpenLocked = true;
            Begin(Stage.Buy);
        }

        private void Update()
        {
            if (stage == Stage.Skipped) return;
            var pcOn = desktop.IsOn;
            hudPanel.SetShown(!pcOn);
            marker.SetVisible(!pcOn);
            UpdateSkip();
        }

        // 건너뛰기 키를 누르는 동안 고리가 차고, 다 차면 튜토리얼을 끝낸다. 떼면 처음부터 다시 찬다.
        private void UpdateSkip()
        {
            skipHeld = skip.IsPressed() ? skipHeld + Time.unscaledDeltaTime : 0f;
            if (skipRing != null) skipRing.fillAmount = skipHeld > 0f ? Mathf.Clamp01(skipHeld / skipHoldSeconds) : 1f;
            if (skipHeld >= skipHoldSeconds) Begin(Stage.Skipped);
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
                case Stage.Done:
                    SetText(Loc.Get("tutorial.done.title"), Loc.Get("tutorial.done.desc"));
                    marker.Hide();
                    break;
                case Stage.Skipped:
                    marker.Hide();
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
            if (buyGoals.TrueForAll(g => Bought(g.item) >= g.count)) Begin(Stage.Done);
            else ShowRows();
        }

        private int Bought(ShopItemData item) => bought.TryGetValue(item, out var n) ? n : 0;

        // 1단계 할 일 줄을 다시 그리고, 아직 다 사지 않은 상품을 PC에서 강조한다.
        private void ShowRows()
        {
            var rows = new List<TutorialPanelView.Row>();
            var left = new Dictionary<ShopItemData, int>();
            if (stage == Stage.Buy)
            {
                foreach (var goal in buyGoals)
                {
                    var have = Mathf.Min(Bought(goal.item), goal.count);
                    var done = have >= goal.count;
                    var color = "#" + ColorUtility.ToHtmlStringRGB(done ? doneCountColor : pendingCountColor);
                    rows.Add(new TutorialPanelView.Row { Text = Loc.Get("tutorial.goal", goal.item.DisplayName, have, goal.count, color), Done = done });
                    if (!done) left[goal.item] = goal.count - have;
                }
            }
            hudPanel.SetRows(rows);
            desktopPanel.SetRows(rows);
            desktop.SetHighlights(left);
        }
    }
}
