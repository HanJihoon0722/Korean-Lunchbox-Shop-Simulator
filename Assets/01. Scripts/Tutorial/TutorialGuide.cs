// 튜토리얼 진행. 오른쪽 위 패널에 단계와 할 일 체크 줄을 보이고, 화살표, 메모지, 강조로 지금 할 일을 안내한다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using TMPro;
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
        [Tooltip("오른쪽 위 튜토리얼 패널. PC를 쓰는 동안 숨긴다.")]
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descText;
        [Tooltip("할 일 줄의 본. 꺼 둔 채로 두고 복제한다. 자식 \"칸/체크\"(체크 표시)와 \"글\"(TMP)을 가진다.")]
        [SerializeField] private GameObject rowTemplate;
        [SerializeField] private Color rowColor = new Color(0.17f, 0.13f, 0.09f);
        [SerializeField] private Color doneRowColor = new Color(0.62f, 0.56f, 0.48f);
        [Tooltip("할 일 줄의 개수(0/1) 색. 아직 못 했을 때.")]
        [SerializeField] private Color pendingCountColor = new Color(0.78f, 0.25f, 0.2f);
        [Tooltip("할 일 줄의 개수(1/1) 색. 다 했을 때.")]
        [SerializeField] private Color doneCountColor = new Color(0.25f, 0.6f, 0.3f);

        [Header("1단계. 재료 구매")]
        [SerializeField] private List<PurchaseGoal> buyGoals = new List<PurchaseGoal>();
        [Tooltip("PC 모니터 위에 붙인 메모지. 1단계 동안만 보인다.")]
        [SerializeField] private GameObject pcMemo;
        [SerializeField] private TMP_Text pcMemoText;
        [Tooltip("화살표가 가리킬 PC 자리.")]
        [SerializeField] private Transform pcTarget;

        private Stage stage;
        private readonly Dictionary<ShopItemData, int> bought = new Dictionary<ShopItemData, int>();
        private readonly List<GameObject> rows = new List<GameObject>();

        private void Awake()
        {
            rowTemplate.SetActive(false);
            window.Purchased += OnPurchased;
        }

        private void OnDestroy()
        {
            if (window != null) window.Purchased -= OnPurchased;
        }

        private void Start() => Begin(Stage.Buy);

        private void Update()
        {
            var pcOn = desktop.IsOn;
            panel.SetActive(!pcOn);
            marker.SetVisible(!pcOn);
        }

        private void Begin(Stage next)
        {
            stage = next;
            switch (stage)
            {
                case Stage.Buy:
                    titleText.text = Loc.Get("tutorial.buy.title");
                    descText.text = Loc.Get("tutorial.buy.desc");
                    pcMemoText.text = Loc.Get("tutorial.pcMemo");
                    pcMemo.SetActive(true);
                    marker.Show(pcTarget, Loc.Get("tutorial.buy.marker"));
                    break;
                case Stage.Done:
                    titleText.text = Loc.Get("tutorial.done.title");
                    descText.text = Loc.Get("tutorial.done.desc");
                    pcMemo.SetActive(false);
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
            // Destroy는 프레임 끝에 지우므로 먼저 꺼서 배치에서 바로 빠지게 한다.
            foreach (var row in rows)
            {
                row.SetActive(false);
                Destroy(row);
            }
            rows.Clear();
            var left = new Dictionary<ShopItemData, int>();
            if (stage == Stage.Buy)
            {
                foreach (var goal in buyGoals)
                {
                    var have = Mathf.Min(Bought(goal.item), goal.count);
                    var done = have >= goal.count;
                    var color = "#" + ColorUtility.ToHtmlStringRGB(done ? doneCountColor : pendingCountColor);
                    AddRow(Loc.Get("tutorial.goal", goal.item.DisplayName, have, goal.count, color), done);
                    if (!done) left[goal.item] = goal.count - have;
                }
            }
            desktop.SetHighlights(left);
        }

        private void AddRow(string text, bool done)
        {
            var row = Instantiate(rowTemplate, rowTemplate.transform.parent);
            row.SetActive(true);
            row.transform.Find("칸/체크").gameObject.SetActive(done);
            var label = row.transform.Find("글").GetComponent<TMP_Text>();
            label.text = text;
            label.color = done ? doneRowColor : rowColor;
            rows.Add(row);
        }
    }
}
