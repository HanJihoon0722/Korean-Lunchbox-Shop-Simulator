// 화면 오른쪽 아래에 늘 떠 있는 단축키 안내 (B 건설 모드, Esc 메뉴 열기). 주문 모니터 앞에서는 모니터 조작(휠 넘기기, 나가기)을 보인다. 설명 패널과 같은 칩을 흐리게 보인다
using Dosirak.Orders;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dosirak.Player
{
    public class KeyGuide : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private InfoPanel panel;
        [Tooltip("칩을 넣을 가로 묶음. 오른쪽 아래에 붙인다.")]
        [SerializeField] private Transform chipRow;
        [Tooltip("주문 모니터 앞으로 다가가 있을 때 대신 보일 칩 묶음. chipRow와 같은 자리에 둔다.")]
        [SerializeField] private Transform monitorRow;
        [SerializeField] private OrderMonitor[] monitors;

        private bool built;

        // 건설 모드 칩. 튜토리얼이 이 키만 밝게 남기고 화면을 어둡게 할 때 쓴다.
        public RectTransform BuildChip { get; private set; }

        // InfoPanel.Awake가 칩 본을 꺼 둔 뒤에 만들어야 해서 Start에서 만든다.
        private void Start()
        {
            var map = actions.FindActionMap("Player", true);
            BuildChip = (RectTransform)panel.MakeChip(chipRow, new ActionHint(map.FindAction("InteriorMode", true), Loc.Get("guide.build"))).transform;
            panel.MakeChip(chipRow, new ActionHint(map.FindAction("CloseMenu", true), Loc.Get("guide.menu")));
            panel.MakeChip(monitorRow, new ActionHint(map.FindAction("ScrollScreen", true), Loc.Get("guide.scrollOrders")));
            panel.MakeChip(monitorRow, new ActionHint(map.FindAction("Use", true), Loc.Get("guide.leaveMonitor"), alt: map.FindAction("CloseMenu", true)));
            built = true;
        }

        // 커서를 풀었거나 건설 모드(위 띠가 안내한다)일 때는 숨긴다. 모니터 칩은 모니터 앞에 다가가 있을 때만 보인다.
        private void LateUpdate()
        {
            if (!built) return;
            var show = controller.IsActive && !interactor.InteriorMode;
            if (chipRow.gameObject.activeSelf != show) chipRow.gameObject.SetActive(show);
            // 알바하러 가 있는 동안에는 건설 모드에 들어갈 수 없어 그 안내를 뺀다.
            if (BuildChip.gameObject.activeSelf == interactor.InteriorLocked) BuildChip.gameObject.SetActive(!interactor.InteriorLocked);
            var viewing = false;
            foreach (var monitor in monitors)
                if (monitor != null && monitor.IsViewing) viewing = true;
            if (monitorRow.gameObject.activeSelf != viewing) monitorRow.gameObject.SetActive(viewing);
        }
    }
}
