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

        private enum Stage { Buy, Done, Skipped }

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

        private Stage stage;
        private readonly Dictionary<ShopItemData, int> bought = new Dictionary<ShopItemData, int>();
        private InputAction skip;
        private float skipHeld;

        private void Awake()
        {
            window.Purchased += OnPurchased;
            skip = actions.FindActionMap("Player", true).FindAction("SkipTutorial", true);
        }

        private void OnDestroy()
        {
            if (window != null) window.Purchased -= OnPurchased;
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
            marker.SetVisible(!pcOn);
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
                case Stage.Done:
                    SetText(Loc.Get("tutorial.done.title"), Loc.Get("tutorial.done.desc"));
                    marker.Hide();
                    break;
                case Stage.Skipped:
                    ShowSkipGauge(0f);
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
            // 줄은 본 뒤에 붙으므로 건너뛰기 글을 다시 맨 아래로 보내고, 키 배경을 그 바로 앞에 둔다.
            if (keyBackground != null) keyBackground.SetAsLastSibling();
            skipText.transform.SetAsLastSibling();
            desktopPanel.SetRows(rows);
            desktop.SetHighlights(left);
        }
    }
}
