// 건설 모드 동안 화면 위 가운데에 모드 이름과 나가기, 그리드 키 안내를 보이는 띠. 들어가면 위에서 내려오고 나가면 올라간다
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
        [Tooltip("모드 동안 화면 둘레에 두르는 테두리. 비우면 없다.")]
        [SerializeField] private GameObject border;
        [Tooltip("키 안내 칩을 넣을 가로 묶음.")]
        [SerializeField] private Transform chipRow;

        [Tooltip("숨어 있을 때 화면 위로 올라가 있는 높이와, 내려오고 올라가는 시간(초).")]
        [SerializeField] private float hideHeight = 220f;
        [SerializeField] private float slideSeconds = 0.2f;

        private InputAction interiorToggle;
        private InputAction gridToggle;
        private InputAction closeMenu;
        private readonly List<GameObject> chips = new List<GameObject>();
        private string shown;
        private RectTransform bandRect;
        private Vector2 bandHome;
        // 띠가 내려온 정도(0~1).
        private float shownAmount;

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            interiorToggle = map.FindAction("InteriorMode", true);
            gridToggle = map.FindAction("GridToggle", true);
            closeMenu = map.FindAction("CloseMenu", true);
            bandRect = (RectTransform)band.transform;
            bandHome = bandRect.anchoredPosition;
            band.SetActive(false);
            if (border != null) border.SetActive(false);
        }

        private void LateUpdate()
        {
            var on = interactor.InteriorMode;
            Slide(on);
            if (border != null && border.activeSelf != on) border.SetActive(on);
            // 든 동안에는 Esc가 취소라 나가기 안내를 뺀다.
            var key = $"{interactor.GridOn}{carrier.IsCarrying}";
            if (!on || shown == key) return;
            shown = key;
            foreach (var chip in chips) Destroy(chip);
            chips.Clear();
            if (!carrier.IsCarrying) chips.Add(panel.MakeChip(chipRow, new ActionHint(interiorToggle, Loc.Get("interior.exit"), alt: closeMenu)));
            chips.Add(panel.MakeChip(chipRow, new ActionHint(gridToggle, interactor.GridOn ? Loc.Get("grid.off") : Loc.Get("grid.on"))));
        }

        private void Slide(bool on)
        {
            shownAmount = Mathf.MoveTowards(shownAmount, on ? 1f : 0f, Time.deltaTime / slideSeconds);
            var show = shownAmount > 0f;
            if (band.activeSelf != show) band.SetActive(show);
            bandRect.anchoredPosition = bandHome + Vector2.up * (hideHeight * (1f - Mathf.SmoothStep(0f, 1f, shownAmount)));
        }
    }
}
