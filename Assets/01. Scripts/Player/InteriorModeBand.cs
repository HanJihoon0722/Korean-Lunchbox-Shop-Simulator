// 건설 모드 동안 화면 위 가운데에 모드 이름과 나가기, 그리드 키 안내를 보이는 띠. 들어가면 공사장 표지판처럼 위에서 떨어져 흔들린다
using System.Collections.Generic;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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

        [Header("표지판")]
        [Tooltip("숨어 있을 때 화면 위로 올라가 있는 높이.")]
        [SerializeField] private float hideHeight = 280f;
        [Tooltip("떨어져 멎기까지와, 나갈 때 올라가기까지 걸리는 시간(초).")]
        [SerializeField] private float dropSeconds = 0.45f;
        [SerializeField] private float liftSeconds = 0.18f;
        [Tooltip("떨어진 뒤 매달린 곳을 중심으로 흔들리는 각도, 1초에 흔들리는 횟수, 잦아드는 빠르기.")]
        [SerializeField] private float swingAngle = 3.5f;
        [SerializeField] private float swingsPerSecond = 1.3f;
        [SerializeField] private float swingDamping = 2f;
        [Tooltip("옆으로 흐르는 빗금 띠와 1초에 흐르는 칸 수.")]
        [SerializeField] private RawImage[] stripes = new RawImage[0];
        [SerializeField] private float stripeSpeed = 0.6f;
        [Tooltip("번갈아 깜빡이는 경광등 불빛과 한 번 깜빡이는 시간(초).")]
        [SerializeField] private Graphic[] beacons = new Graphic[0];
        [SerializeField] private float blinkSeconds = 1.1f;

        private InputAction interiorToggle;
        private InputAction gridToggle;
        private InputAction closeMenu;
        private readonly List<GameObject> chips = new List<GameObject>();
        private string shown;
        private RectTransform sign;
        private Vector2 signHome;
        // 표지판이 내려온 정도(0~1)와 다 내려온 뒤 흐른 시간(초).
        private float dropped;
        private float swung;

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            interiorToggle = map.FindAction("InteriorMode", true);
            gridToggle = map.FindAction("GridToggle", true);
            closeMenu = map.FindAction("CloseMenu", true);
            sign = (RectTransform)band.transform;
            signHome = sign.anchoredPosition;
            band.SetActive(false);
            if (border != null) border.SetActive(false);
        }

        private void LateUpdate()
        {
            var on = interactor.InteriorMode;
            MoveSign(on);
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

        // 들어가면 가속하며 떨어져 한 번 튀고 흔들리다 멎고, 나가면 빠르게 올라가 사라진다.
        private void MoveSign(bool on)
        {
            if (!on && dropped <= 0f)
            {
                if (band.activeSelf) band.SetActive(false);
                return;
            }
            if (!band.activeSelf)
            {
                band.SetActive(true);
                swung = 0f;
            }
            dropped = Mathf.MoveTowards(dropped, on ? 1f : 0f, Time.deltaTime / (on ? dropSeconds : liftSeconds));
            swung += Time.deltaTime;
            sign.anchoredPosition = signHome + Vector2.up * (hideHeight * (1f - (on ? Bounce(dropped) : dropped)));
            var swing = swingAngle * Mathf.Exp(-swingDamping * swung) * Mathf.Sin(swung * swingsPerSecond * 2f * Mathf.PI);
            sign.localRotation = Quaternion.Euler(0f, 0f, swing);

            foreach (var stripe in stripes)
            {
                var size = stripe.rectTransform.rect.size;
                stripe.uvRect = new Rect(Mathf.Repeat(-Time.time * stripeSpeed, 1f), 0f, size.x / size.y, 1f);
            }
            for (var i = 0; i < beacons.Length; i++)
            {
                var color = beacons[i].color;
                color.a = Mathf.Pow(Mathf.Max(0f, Mathf.Sin((swung / blinkSeconds + (float)i / beacons.Length) * 2f * Mathf.PI)), 0.6f);
                beacons[i].color = color;
            }
        }

        // 0에서 1까지 떨어지고, 닿은 뒤 조금 튀어 올랐다 멎는다.
        private static float Bounce(float t)
        {
            if (t < 0.6f) return t * t / 0.36f;
            var u = (t - 0.8f) / 0.2f;
            return 1f - 0.07f * (1f - u * u);
        }
    }
}
