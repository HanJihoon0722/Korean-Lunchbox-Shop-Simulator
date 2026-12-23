// 손님 머리 위에서 플레이어를 바라보며 주문 메뉴(아이콘, 이름)와 남은 시간(원형 게이지, 분:초)을 보여 주는 월드 패널
using System.Collections.Generic;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    public class OrderPanel : MonoBehaviour
    {
        private static readonly int GuiZTestMode = Shader.PropertyToID("unity_GUIZTestMode");
        // 원래 재질마다 벽 위로 그리는 사본 하나. 패널끼리 함께 쓴다.
        private static readonly Dictionary<Material, Material> OverWall = new Dictionary<Material, Material>();

        [Tooltip("메뉴 칸(아이콘, 이름) 견본. 주문 수만큼 복제해 가로로 늘어놓는다.")]
        [SerializeField] private GameObject cellTemplate;
        [SerializeField] private Image timeGauge;
        [SerializeField] private TMP_Text timeText;
        [Tooltip("남은 시간 비율에 따른 게이지 색.")]
        [SerializeField] private TimeColors timeColors = new TimeColors();

        private readonly List<GameObject> cells = new List<GameObject>();
        private OrderCustomer customer;
        private Transform view;

        public void Bind(OrderCustomer target)
        {
            customer = target;
            customer.OrderChanged += Rebuild;
            DrawOverWalls();
            cellTemplate.SetActive(false);
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (customer != null) customer.OrderChanged -= Rebuild;
        }

        private void LateUpdate()
        {
            if (customer == null) return;
            if (view == null && Camera.main != null) view = Camera.main.transform;
            if (view != null) transform.rotation = Quaternion.LookRotation(transform.position - view.position);

            var ratio = customer.WaitSeconds > 0f ? customer.TimeLeft / customer.WaitSeconds : 0f;
            timeGauge.fillAmount = ratio;
            timeGauge.color = timeColors.Pick(ratio);
            var seconds = Mathf.CeilToInt(customer.TimeLeft);
            timeText.text = $"{seconds / 60}:{seconds % 60:00}";
        }

        // 창 위 벽이나 블라인드에 가리지 않게 깊이 검사 없이 그린다. 칸 견본도 바꿔 두어 복제한 칸이 그대로 물려받는다.
        private void DrawOverWalls()
        {
            foreach (var graphic in GetComponentsInChildren<Graphic>(true))
            {
                if (graphic is TMP_Text text) text.fontSharedMaterial = OverWallCopy(text.fontSharedMaterial);
                else graphic.material = OverWallCopy(graphic.materialForRendering);
            }
        }

        private static Material OverWallCopy(Material source)
        {
            if (source == null) return null;
            // 도메인을 다시 읽지 않고 플레이를 다시 시작하면 지난번 사본이 지워진 채 남아 있으므로 새로 만든다.
            if (!OverWall.TryGetValue(source, out var copy) || copy == null)
            {
                copy = new Material(source) { name = source.name + " (벽 위)" };
                copy.SetInt(GuiZTestMode, (int)CompareFunction.Always);
                OverWall[source] = copy;
            }
            return copy;
        }

        // 주문이 바뀌면 칸을 다시 만든다. 기다리는 동안에만 보인다.
        private void Rebuild()
        {
            foreach (var cell in cells) Destroy(cell);
            cells.Clear();
            var show = customer.IsWaiting && customer.Order.Count > 0;
            gameObject.SetActive(show);
            if (!show) return;
            // 단체 주문은 개수가 많아 칸 하나에 남은 개수로 모아 보인다.
            for (var i = 0; i < (customer.IsGroup ? 1 : customer.Order.Count); i++)
            {
                var menu = customer.Order[i];
                var cell = Instantiate(cellTemplate, cellTemplate.transform.parent);
                cell.SetActive(true);
                var icon = cell.transform.Find("Icon").GetComponent<RawImage>();
                icon.texture = menu.Icon;
                icon.enabled = menu.Icon != null;
                cell.transform.Find("Name").GetComponent<TMP_Text>().text = customer.IsGroup ? Loc.Get("orderBoard.groupMenu", menu.DisplayName, customer.Order.Count) : menu.DisplayName;
                cells.Add(cell);
            }
        }
    }
}
