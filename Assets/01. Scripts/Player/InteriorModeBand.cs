// 인테리어 모드 동안 화면 위 가운데에 모드 이름과 나가기, 그리드 키 안내를 보이는 띠
using System.Collections.Generic;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dosirak.Player
{
    public class InteriorModeBand : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private FixtureCarrier carrier;
        [SerializeField] private InfoPanel panel;
        [SerializeField] private GameObject band;
        [Tooltip("키 안내 칩을 넣을 가로 묶음.")]
        [SerializeField] private Transform chipRow;

        private InputAction interiorToggle;
        private InputAction gridToggle;
        private InputAction closeMenu;
        private readonly List<GameObject> chips = new List<GameObject>();
        private string shown;

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            interiorToggle = map.FindAction("InteriorMode", true);
            gridToggle = map.FindAction("GridToggle", true);
            closeMenu = map.FindAction("CloseMenu", true);
            band.SetActive(false);
        }

        private void LateUpdate()
        {
            var on = interactor.InteriorMode;
            if (band.activeSelf != on) band.SetActive(on);
            // 든 동안에는 Esc가 취소라 나가기 안내를 뺀다.
            var key = $"{interactor.GridOn}{carrier.IsCarrying}";
            if (!on || shown == key) return;
            shown = key;
            foreach (var chip in chips) Destroy(chip);
            chips.Clear();
            if (!carrier.IsCarrying) chips.Add(panel.MakeChip(chipRow, new ActionHint(interiorToggle, Loc.Get("interior.exit"), alt: closeMenu)));
            chips.Add(panel.MakeChip(chipRow, new ActionHint(gridToggle, interactor.GridOn ? Loc.Get("grid.off") : Loc.Get("grid.on"))));
        }
    }
}
