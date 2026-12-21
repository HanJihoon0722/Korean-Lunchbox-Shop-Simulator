// 카운터 포스기. 영업 중 배달 앱 주문이 소리와 함께 화면 가운데 팝업으로 뜨고, 다가가 수락하면 배달 기사를 부르고 영수증을 뽑는다. 거절하면 버리고, 수락 시간을 넘기면 놓쳐 별점이 깎인다
using System;
using System.Collections;
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Player;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    // 배달 앱 하나. 주문이 들어올 때 이 중 하나를 무작위로 고른다.
    [Serializable]
    public struct DeliveryApp
    {
        [SerializeField] private LocalizedString nameText;
        [Tooltip("팝업 머리 띠 색.")]
        [SerializeField] private Color color;
        [Tooltip("주문이 들어올 때 받을 때까지 되풀이하는 소리.")]
        [SerializeField] private AudioClip ring;
        [Tooltip("소리가 한 번 끝나고 다시 울리기까지 쉬는 시간(초).")]
        [SerializeField] private float ringGap;
        [Tooltip("주문 내역 모니터에서 이 앱 배달 칸의 종이 색.")]
        [SerializeField] private Color boardPaper;
        [Tooltip("주문 내역 모니터에서 이 앱 배달 칸의 번호 글자색.")]
        [SerializeField] private Color boardNumber;
        [Tooltip("주문 내역 모니터에서 이 앱 배달 칸의 번호 밑 줄 색.")]
        [SerializeField] private Color boardLine;

        public string DisplayName => Loc.Get(nameText);
        public Color Color => color;
        public AudioClip Ring => ring;
        public float RingGap => ringGap;
        public Color BoardPaper => boardPaper;
        public Color BoardNumber => boardNumber;
        public Color BoardLine => boardLine;
    }

    public class PosTerminal : MonoBehaviour, IInteractable
    {
        private enum State { Off, ZoomIn, Viewing, ZoomOut }

        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private Camera cam;
        [SerializeField] private CustomerFlowData flow;
        [SerializeField] private BusinessDay day;
        [SerializeField] private CustomerSpawner spawner;
        [SerializeField] private ShopReputation reputation;
        [SerializeField] private RewardPopup rewardPopup;
        [SerializeField] private LocalizedString useLabel = new LocalizedString(Loc.UiTable, "pos.use");
        [Header("배달 앱")]
        [SerializeField] private List<DeliveryApp> apps = new List<DeliveryApp>();
        [SerializeField] private AudioSource ringer;
        [Header("화면")]
        [Tooltip("화면 위 캔버스의 클릭 판정. 다가가 있는 동안에만 켠다.")]
        [SerializeField] private GraphicRaycaster raycaster;
        [SerializeField] private GameObject popup;
        [SerializeField] private Image header;
        [SerializeField] private TMP_Text appText;
        [SerializeField] private TMP_Text titleText;
        [Tooltip("메뉴 줄 견본. 자식에 Icon(그림)과 Name(글자)이 있다.")]
        [SerializeField] private GameObject lineTemplate;
        [SerializeField] private TMP_Text timeText;
        [Tooltip("남은 수락 시간 막대(Filled 그림).")]
        [SerializeField] private Image timeBar;
        [SerializeField] private Button acceptButton;
        [SerializeField] private Button rejectButton;
        [Header("시점")]
        [Tooltip("화면 가운데. 앞(z)이 화면 안쪽을 본다.")]
        [SerializeField] private Transform viewAnchor;
        [Tooltip("화면의 가로, 세로(m).")]
        [SerializeField] private Vector2 screenSize = new Vector2(0.285f, 0.205f);
        [Tooltip("다가간 뒤 화면이 게임 화면에서 차지하는 비율.")]
        [SerializeField] private float fill = 0.85f;
        [SerializeField] private float zoomSeconds = 0.6f;
        [Header("영수증")]
        [SerializeField] private Item receiptPrefab;
        [Tooltip("영수증이 나와 놓이는 자리(상판 윗면). 영수증은 이 자리의 방향(좌우로 조금 흩트림)으로 놓인다.")]
        [SerializeField] private Transform receiptOut;
        [Tooltip("나온 영수증을 흩트리는 거리(m)와 각도(도). 여러 장이면 겹쳐 쌓인다.")]
        [SerializeField] private float receiptScatter = 0.02f;
        [SerializeField] private float receiptYawJitter = 12f;
        [Tooltip("놓친 주문의 별점 떠오르기를 띄우는 자리.")]
        [SerializeField] private Transform popupAnchor;

        private InputAction closeMenu;
        private InputAction back;
        private State state;
        private float timer;
        private Vector3 homePosition;
        private Quaternion homeRotation;
        private Vector3 localPosition;
        private Quaternion localRotation;
        private Vector3 viewPosition;
        private Quaternion viewRotation;

        // 지금 화면에 떠 있는 주문. 한 번에 하나만 뜬다.
        private bool ringing;
        private DeliveryApp app;
        private readonly List<MenuData> menus = new List<MenuData>();
        private float acceptLeft;
        private readonly List<GameObject> lines = new List<GameObject>();
        private readonly List<Item> receipts = new List<Item>();
        private Coroutine loop;
        private Coroutine ringLoop;

        public string UseLabel => Loc.Get(useLabel);
        public bool IsViewing => state == State.Viewing;
        public bool Ringing => ringing;

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            closeMenu = map.FindAction("CloseMenu", true);
            back = map.FindAction("Whole", true);
            raycaster.enabled = false;
            lineTemplate.SetActive(false);
            popup.SetActive(false);
            acceptButton.onClick.AddListener(Accept);
            rejectButton.onClick.AddListener(Reject);
        }

        private void OnEnable()
        {
            day.Opened += OnOpened;
            day.DayStarted += OnDayStarted;
        }

        private void OnDisable()
        {
            day.Opened -= OnOpened;
            day.DayStarted -= OnDayStarted;
        }

        private void OnOpened()
        {
            if (loop != null) StopCoroutine(loop);
            loop = StartCoroutine(OrderLoop());
        }

        // 다음 날이면 뜬 주문을 지우고 주문 차례를 멈춘다.
        private void OnDayStarted()
        {
            if (loop != null) StopCoroutine(loop);
            loop = null;
            Close();
        }

        // 첫 주문까지 기다린 뒤, 주문이 끝날(수락, 거절, 놓침) 때마다 간격을 뽑아 기다린다. 받지 않는 중이거나 배달 칸이 꽉 찼으면 더 기다린다.
        private IEnumerator OrderLoop()
        {
            var wait = flow.DeliveryFirstDelay;
            while (true)
            {
                yield return new WaitForSeconds(wait);
                while (!day.Accepting || ringing || !spawner.RiderRoom) yield return null;
                Ring();
                while (ringing) yield return null;
                wait = UnityEngine.Random.Range(flow.DeliveryInterval.x, flow.DeliveryInterval.y);
            }
        }

        // 새 주문을 띄운다. 개발자 패널도 이것을 부른다. 이미 떠 있거나 배달 칸이 꽉 찼으면 띄우지 않는다.
        public bool Ring()
        {
            if (ringing || apps.Count == 0 || !spawner.RiderRoom) return false;
            app = apps[UnityEngine.Random.Range(0, apps.Count)];
            menus.Clear();
            menus.AddRange(flow.RollOrder());
            if (menus.Count == 0) return false;
            ringing = true;
            acceptLeft = flow.AcceptSeconds;
            header.color = app.Color;
            appText.text = app.DisplayName;
            titleText.text = Loc.Get("pos.newOrder");
            acceptButton.GetComponentInChildren<TMP_Text>().text = Loc.Get("pos.accept");
            rejectButton.GetComponentInChildren<TMP_Text>().text = Loc.Get("pos.reject");
            foreach (var line in lines) Destroy(line);
            lines.Clear();
            foreach (var menu in menus)
            {
                var line = Instantiate(lineTemplate, lineTemplate.transform.parent);
                line.SetActive(true);
                var icon = line.transform.Find("Icon").GetComponent<RawImage>();
                icon.texture = menu.Icon;
                icon.enabled = menu.Icon != null;
                line.transform.Find("Name").GetComponent<TMP_Text>().text = menu.DisplayName;
                lines.Add(line);
            }
            popup.SetActive(true);
            if (ringer != null && app.Ring != null) ringLoop = StartCoroutine(RingLoop(app));
            RefreshTime();
            return true;
        }

        // 주문이 떠 있는 동안 소리를 한 번 끝까지 울리고 ringGap초 쉰 뒤 다시 울린다.
        private IEnumerator RingLoop(DeliveryApp ringApp)
        {
            ringer.loop = false;
            ringer.clip = ringApp.Ring;
            while (ringing)
            {
                ringer.Play();
                yield return new WaitForSeconds(ringApp.Ring.length + ringApp.RingGap);
            }
            ringLoop = null;
        }

        private void Accept()
        {
            if (!ringing) return;
            var rider = spawner.SpawnRider(menus, UnityEngine.Random.Range(flow.DispatchSeconds.x, flow.DispatchSeconds.y));
            if (rider != null)
            {
                rider.App = app;
                PrintReceipt(rider.Number);
            }
            Close();
        }

        private void Reject()
        {
            if (!ringing) return;
            Close();
        }

        // 수락 시간을 넘겼다. 별점이 깎이고 포스기 자리에 깎인 별점이 떠오른다.
        private void Miss()
        {
            Close();
            if (reputation == null) return;
            reputation.RecordMissed();
            if (rewardPopup != null) rewardPopup.ShowAt(popupAnchor != null ? popupAnchor.position : transform.position, 0);
        }

        private void Close()
        {
            ringing = false;
            popup.SetActive(false);
            // 울리던 소리는 끊지 않고 끝까지 울린다. 다음 소리만 울리지 않는다.
            if (ringLoop != null)
            {
                StopCoroutine(ringLoop);
                ringLoop = null;
            }
            if (state == State.Viewing) Leave();
        }

        // 받침 앞 영수증 자리에 새 영수증을 놓는다. 앞서 나온 영수증이 그 자리에 남아 있으면 그 위에 겹쳐 놓는다.
        private void PrintReceipt(int number)
        {
            if (receiptPrefab == null || receiptOut == null) return;
            receipts.RemoveAll(r => r == null || r.InHand || r.transform.parent != null);
            var item = Instantiate(receiptPrefab);
            item.name = item.Data != null ? item.Data.name : "영수증";
            item.GetComponent<DeliveryReceipt>().Fill(number, app.DisplayName, menus);
            var offset = UnityEngine.Random.insideUnitCircle * receiptScatter;
            var position = receiptOut.position + receiptOut.right * offset.x + receiptOut.forward * offset.y + Vector3.up * (0.0008f * receipts.Count);
            var rotation = Quaternion.Euler(0f, receiptOut.eulerAngles.y + UnityEngine.Random.Range(-receiptYawJitter, receiptYawJitter), 0f);
            item.PlaceAt(new Pose(position, rotation));
            receipts.Add(item);
        }

        private void RefreshTime()
        {
            var ratio = flow.AcceptSeconds > 0f ? acceptLeft / flow.AcceptSeconds : 0f;
            timeBar.fillAmount = ratio;
            timeText.text = Loc.Get("pos.timeLeft", Mathf.CeilToInt(acceptLeft));
        }

        public void Use()
        {
            if (state != State.Off) return;
            controller.MenuOpen = true;
            var t = cam.transform;
            localPosition = t.localPosition;
            localRotation = t.localRotation;
            homePosition = t.position;
            homeRotation = t.rotation;
            viewRotation = viewAnchor.rotation;
            viewPosition = viewAnchor.position - viewAnchor.forward * ViewDistance();
            Begin(State.ZoomIn);
        }

        private void Update()
        {
            if (ringing)
            {
                acceptLeft -= Time.deltaTime;
                if (acceptLeft <= 0f) Miss();
                else RefreshTime();
            }
            switch (state)
            {
                case State.ZoomIn:
                    if (!Move(homePosition, homeRotation, viewPosition, viewRotation)) break;
                    raycaster.enabled = true;
                    state = State.Viewing;
                    break;
                case State.Viewing:
                    if (closeMenu.WasPressedThisFrame() || back.WasPressedThisFrame()) Leave();
                    break;
                case State.ZoomOut:
                    if (!Move(viewPosition, viewRotation, homePosition, homeRotation)) break;
                    cam.transform.localPosition = localPosition;
                    cam.transform.localRotation = localRotation;
                    controller.Frozen = false;
                    state = State.Off;
                    break;
            }
        }

        // 커서는 곧바로 잠그고, 시선이 다 돌아올 때까지 조작만 멈춘다.
        private void Leave()
        {
            raycaster.enabled = false;
            controller.Frozen = true;
            controller.MenuOpen = false;
            Begin(State.ZoomOut);
        }

        private float ViewDistance()
        {
            var halfV = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var halfH = halfV * cam.aspect;
            return Mathf.Max(screenSize.y * 0.5f / halfV, screenSize.x * 0.5f / halfH) / fill;
        }

        private void Begin(State next)
        {
            state = next;
            timer = 0f;
        }

        private bool Move(Vector3 fromPosition, Quaternion fromRotation, Vector3 toPosition, Quaternion toRotation)
        {
            timer += zoomSeconds > 0f ? Time.deltaTime / zoomSeconds : 1f;
            var s = Mathf.SmoothStep(0f, 1f, timer);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(fromPosition, toPosition, s), Quaternion.Slerp(fromRotation, toRotation, s));
            return timer >= 1f;
        }
    }
}
