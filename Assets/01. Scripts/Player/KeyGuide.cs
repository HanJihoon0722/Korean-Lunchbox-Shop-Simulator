// 화면 오른쪽 아래에 늘 떠 있는 단축키 안내 (B 건설 모드, Esc 메뉴 열기). 설명 패널과 같은 칩을 흐리게 보인다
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

        private bool built;

        // InfoPanel.Awake가 칩 본을 꺼 둔 뒤에 만들어야 해서 Start에서 만든다.
        private void Start()
        {
            var map = actions.FindActionMap("Player", true);
            panel.MakeChip(chipRow, new ActionHint(map.FindAction("InteriorMode", true), Loc.Get("guide.build")));
            panel.MakeChip(chipRow, new ActionHint(map.FindAction("CloseMenu", true), Loc.Get("guide.menu")));
            built = true;
        }

        // 커서를 풀었거나 건설 모드(위 띠가 안내한다)일 때는 숨긴다.
        private void LateUpdate()
        {
            if (!built) return;
            var show = controller.IsActive && !interactor.InteriorMode;
            if (chipRow.gameObject.activeSelf != show) chipRow.gameObject.SetActive(show);
        }
    }
}
