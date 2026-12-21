// 튜토리얼 진행. 오른쪽 위 패널(PC를 쓰는 동안은 PC 바탕화면 오른쪽)에 단계와 할 일 체크 줄을 보이고, 화살표와 강조로 지금 할 일을 안내한다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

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

        private enum Stage { Buy, Done }

        [SerializeField] private PcDesktop desktop;
        [SerializeField] private ShopWindow window;
        [SerializeField] private TutorialMarker marker;

        [Header("패널")]
        [Tooltip("화면 오른쪽 위 패널. PC를 쓰는 동안 페이드로 숨긴다.")]
        [SerializeField] private TutorialPanelView hudPanel;
        [Tooltip("PC 바탕화면 오른쪽의 같은 패널. 바탕화면을 보는 동안만 페이드로 보이고, 앱 창을 열면 숨긴다.")]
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

        private void Awake() => window.Purchased += OnPurchased;

        private void OnDestroy()
        {
            if (window != null) window.Purchased -= OnPurchased;
        }

        private void Start()
        {
            desktopPanel.SetShown(false, true);
            Begin(Stage.Buy);
        }

        private void Update()
        {
            var pcOn = desktop.IsOn;
            hudPanel.SetShown(!pcOn);
            desktopPanel.SetShown(pcOn && !window.IsOpen);
            marker.SetVisible(!pcOn);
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
