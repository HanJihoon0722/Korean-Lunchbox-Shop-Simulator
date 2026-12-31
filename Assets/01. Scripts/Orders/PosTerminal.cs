// 카운터 포스기. 영업 중 배달 앱 주문이 소리와 함께 화면 가운데 팝업으로 뜨고, 에임으로 화면 버튼(PosButton)을 눌러 수락하면 배달 기사를 부르고 영수증을 뽑는다. 거절하면 버리고, 수락 시간을 넘기면 놓쳐 별점이 깎인다
using System;
using System.Collections;
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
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
        [Tooltip("번호 밑 줄 그림. 비우면 단색 줄이다. 루팡이츠는 여러 색 띠를 쓴다.")]
        [SerializeField] private Sprite boardLineSprite;

        public string DisplayName => Loc.Get(nameText);
        public Color Color => color;
        public AudioClip Ring => ring;
        public float RingGap => ringGap;
        public Color BoardPaper => boardPaper;
        public Color BoardNumber => boardNumber;
        public Color BoardLine => boardLine;
        public Sprite BoardLineSprite => boardLineSprite;
    }

    public class PosTerminal : MonoBehaviour
    {
        [SerializeField] private CustomerFlowData flow;
        [SerializeField] private BusinessDay day;
        [SerializeField] private CustomerSpawner spawner;
        [SerializeField] private ShopReputation reputation;
        [SerializeField] private RewardPopup rewardPopup;
        [Header("배달 앱")]
        [SerializeField] private List<DeliveryApp> apps = new List<DeliveryApp>();
        [SerializeField] private AudioSource ringer;
        [Header("화면")]
        [SerializeField] private GameObject popup;
        [SerializeField] private Image header;
        [SerializeField] private TMP_Text appText;
        [SerializeField] private TMP_Text titleText;
        [Tooltip("메뉴 줄 견본. 자식에 Icon(그림)과 Name(글자)이 있다.")]
        [SerializeField] private GameObject lineTemplate;
        [SerializeField] private TMP_Text timeText;
        [Tooltip("남은 수락 시간 막대. 바탕 안에서 왼쪽부터 남은 비율만큼 가로로 늘어난다(오른쪽 앵커를 비율로 옮긴다).")]
        [SerializeField] private Image timeBar;
        [SerializeField] private Button acceptButton;
        [SerializeField] private Button rejectButton;
        [Header("영수증")]
        [SerializeField] private Item receiptPrefab;
        [Tooltip("받침 앞면의 영수증 구멍. 파란 축(앞) 방향으로 종이가 밀려 나온다.")]
        [SerializeField] private Transform receiptSlot;
        [Tooltip("종이가 구멍에서 다 밀려 나오는 시간(초). 소리 길이에 맞춘다.")]
        [SerializeField] private float printSeconds = 1f;
        [Tooltip("다 나온 종이가 상판에 떨어지는 시간(초).")]
        [SerializeField] private float dropSeconds = 0.18f;
        [Tooltip("영수증이 나와 놓이는 자리(상판 윗면). 영수증은 이 자리의 방향(좌우로 조금 흩트림)으로 놓인다.")]
        [SerializeField] private Transform receiptOut;
        [Tooltip("영수증이 나올 때 나는 소리.")]
        [SerializeField] private SoundData printSound;
        [Tooltip("나온 영수증을 흩트리는 거리(m)와 각도(도). 여러 장이면 겹쳐 쌓인다.")]
        [SerializeField] private float receiptScatter = 0.02f;
        [SerializeField] private float receiptYawJitter = 12f;
        [Tooltip("놓친 주문의 별점 떠오르기를 띄우는 자리.")]
        [SerializeField] private Transform popupAnchor;

        // 지금 화면에 떠 있는 주문. 한 번에 하나만 뜬다.
        private bool ringing;
        private DeliveryApp app;
        private readonly List<MenuData> menus = new List<MenuData>();
        private float acceptLeft;
        private readonly List<GameObject> lines = new List<GameObject>();
        private readonly List<Item> receipts = new List<Item>();
        private Coroutine loop;
        private Coroutine ringLoop;

        public bool Ringing => ringing;
        // 화면에 뜬 주문의 메뉴.
        public IReadOnlyList<MenuData> Menus => menus;
        // 켜져 있으면 수락 시간이 흐르지 않는다. 튜토리얼 주문은 처음 받는 사람을 끝까지 기다린다.
        public bool Patient { get; set; }

        // 튜토리얼. 버려서 없어진 영수증을 다시 뽑는다. 마지막에 받은 주문의 앱과 메뉴를 쓴다.
        public void Reprint(int number) => PrintReceipt(number);

        private void Awake()
        {
            lineTemplate.SetActive(false);
            popup.SetActive(false);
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

        // 하루 계획의 배달 건이 시각이 되면 하나씩 띄운다. 주문이 떠 있거나 받지 않는 중이거나 배달 칸이 꽉 찼으면 미룬다.
        private IEnumerator OrderLoop()
        {
            while (true)
            {
                List<MenuData> planned = null;
                while (!day.Accepting || ringing || !spawner.RiderRoom || !spawner.TryTakeDelivery(out planned)) yield return null;
                Ring(planned);
                while (ringing) yield return null;
            }
        }

        // 새 주문을 띄운다. 개발자 패널도 이것을 부른다. 이미 떠 있거나 배달 칸이 꽉 찼으면 띄우지 않는다.
        public bool Ring() => Ring(flow.RollOrder(spawner.MenuLevel));

        // 정해진 메뉴로 주문을 띄운다. 하루 계획의 배달 건이 이것으로 뜬다.
        public bool Ring(List<MenuData> order)
        {
            if (ringing || apps.Count == 0 || !spawner.RiderRoom) return false;
            app = apps[UnityEngine.Random.Range(0, apps.Count)];
            menus.Clear();
            menus.AddRange(order);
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

        public void Accept()
        {
            if (!ringing) return;
            var rider = spawner.SpawnRider(menus, flow.RiderDispatchSeconds(menus.Count, day.SecondsLeft), apps.IndexOf(app));
            if (rider != null)
            {
                rider.App = app;
                PrintReceipt(rider.Number);
            }
            Close();
        }

        public void Reject()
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
        }

        // 새 영수증을 구멍에서 뽑아 받침 앞 영수증 자리에 놓는다. 앞서 나온 영수증이 그 자리에 남아 있으면 그 위에 겹쳐 놓는다.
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
            receipts.Add(item);
            if (printSound != null) printSound.Play(receiptSlot.position);
            StartCoroutine(Feed(item, new Pose(position, rotation)));
        }

        // 종이를 받침 속에 숨겨 두었다가 구멍으로 밀어내고, 다 나오면 상판(rest)에 떨어뜨린다. 그 전에는 집지 못한다.
        private IEnumerator Feed(Item item, Pose rest)
        {
            item.SetHittable(false);
            var half = item.LocalBox.extents.z;
            for (var t = 0f; t < 1f; t += Time.deltaTime / printSeconds)
            {
                item.transform.SetPositionAndRotation(receiptSlot.position + receiptSlot.forward * Mathf.Lerp(-half, half, t), receiptSlot.rotation);
                yield return null;
                if (Taken(item)) yield break;
            }
            var from = receiptSlot.position + receiptSlot.forward * half;
            for (var t = 0f; t < 1f; t += Time.deltaTime / dropSeconds)
            {
                var position = Vector3.Lerp(from, rest.position, t);
                position.y = Mathf.Lerp(from.y, rest.position.y, t * t);
                item.transform.SetPositionAndRotation(position, Quaternion.Slerp(receiptSlot.rotation, rest.rotation, t));
                yield return null;
                if (Taken(item)) yield break;
            }
            item.PlaceAt(rest);
        }

        // 나오는 도중에 없어졌거나(다음 날) 봉투에 붙었다(튜토리얼 건너뛰기).
        private static bool Taken(Item item) => item == null || item.InHand || item.transform.parent != null;

        private void RefreshTime()
        {
            var ratio = flow.AcceptSeconds > 0f ? acceptLeft / flow.AcceptSeconds : 0f;
            timeBar.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);
            timeText.text = Loc.Get("pos.timeLeft", Mathf.CeilToInt(acceptLeft));
        }

        private void Update()
        {
            if (ringing && !Patient)
            {
                acceptLeft -= Time.deltaTime;
                if (acceptLeft <= 0f) Miss();
                else RefreshTime();
            }
        }
    }
}
