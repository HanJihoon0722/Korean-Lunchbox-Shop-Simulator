// 카운터 끝 유선 전화기. 그날 단체 전화가 오면 띠릉띠릉 울리며 떠서 떨리고, 받으면 통화 화면(CallScreen)에서 주문을 듣고 수락과 거절을 고르게 하며, 수락한 예약을 메모지에 적고 찾으러 오는 손님을 부른다
using System.Collections;
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    public class GroupPhone : MonoBehaviour, IInteractable, IInfoSource
    {
        private enum State { Idle, Ringing, Talking }

        [System.Serializable]
        private struct Caller
        {
            public GameObject body;
            public Texture2D silhouette;
        }

        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.phone");
        [SerializeField] private CustomerFlowData flow;
        [SerializeField] private BusinessDay day;
        [SerializeField] private CustomerSpawner spawner;

        [Header("벨")]
        [SerializeField] private AudioSource ringer;
        [Tooltip("벨이 한 번 울리고 다시 울리기까지 쉬는 시간(초).")]
        [SerializeField] private float ringGap = 1.1f;
        [Tooltip("떠서 떨리는 몸(몸체, 수화기, 줄을 모두 담은 오브젝트).")]
        [SerializeField] private Transform body;
        [Tooltip("벨이 울리는 동안 떠오르는 높이(m).")]
        [SerializeField] private float hopHeight = 0.035f;
        [Tooltip("벨이 울리는 동안 좌우로 도는 각도(도)와 1초에 떨리는 횟수.")]
        [SerializeField] private float shakeAngle = 5f;
        [SerializeField] private float shakeRate = 14f;
        [Tooltip("떠오르고 가라앉는 빠르기(1/초).")]
        [SerializeField] private float hopSpeed = 14f;

        [Header("수화기")]
        [SerializeField] private Transform handset;
        [Tooltip("받는 동안 수화기가 가 있는 자리.")]
        [SerializeField] private Transform handsetUp;
        [SerializeField] private float liftSpeed = 9f;
        [Tooltip("놓여 있을 때 보이는 늘어진 줄.")]
        [SerializeField] private GameObject restCord;
        [Tooltip("받는 동안 보이는 당겨진 줄. 앞(z)으로 cordLength만큼 뻗은 모델이고, 두 끝에 맞춰 늘인다.")]
        [SerializeField] private Transform tautCord;
        [SerializeField] private float cordLength = 0.25f;
        [Tooltip("줄이 몸체에서 나오는 자리와 수화기에 꽂히는 자리.")]
        [SerializeField] private Transform cordBase;
        [SerializeField] private Transform cordPlug;

        [Header("통화")]
        [SerializeField] private CallScreen screen;
        [Tooltip("전화하는 손님. 받을 때마다 하나를 골라 통화 화면에는 검은 모습을 보이고, 찾으러 올 때는 그 손님이 온다.")]
        [SerializeField] private Caller[] callers;
        [Tooltip("주문하는 말의 문자열 키. 받을 때마다 하나를 고른다. {0}은 메뉴 이름, {1}은 개수다.")]
        [SerializeField] private string[] orderKeys = { "phone.order1", "phone.order2", "phone.order3" };

        [Header("예약 메모지")]
        [SerializeField] private GameObject memo;
        [SerializeField] private TMP_Text memoNumber;
        [SerializeField] private RawImage memoIcon;
        [SerializeField] private TMP_Text memoOrder;
        [SerializeField] private TMP_Text memoTime;

        private State state;
        // 지금 단체 전화 확률. 안 온 날마다 오르고, 오면 처음 값으로 돌아간다.
        private float chance;
        private bool everCalled;
        private float timeLeft;
        private float hop;
        private float lift;
        private float ringTime;
        private Vector3 restPosition;
        private Quaternion restRotation;
        private Coroutine loop;

        // 지금 통화 중이거나 받은 예약.
        private MenuData menu;
        private int count;
        private float pickupMinutes;
        private OrderCustomer guest;

        public bool Busy => state != State.Idle;
        public string UseLabel => state == State.Ringing ? Loc.Get("phone.answer") : "";

        private void Awake()
        {
            chance = flow.GroupChance;
            restPosition = handset.localPosition;
            restRotation = handset.localRotation;
            tautCord.gameObject.SetActive(false);
            memo.SetActive(false);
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

        // 영업을 시작할 때 그날 전화가 올지와 시각을 정한다. 처음 오는 날(groupFirstDay)에는 반드시 온다.
        private void OnOpened()
        {
            if (day.Day < flow.GroupFirstDay) return;
            if (everCalled && Random.value >= chance)
            {
                chance = Mathf.Min(1f, chance + flow.GroupChanceStep);
                return;
            }
            loop = StartCoroutine(CallLoop(flow.RollGroupCallMinutes()));
        }

        private void OnDayStarted()
        {
            if (loop != null) StopCoroutine(loop);
            loop = null;
            guest = null;
            HangUp();
        }

        // 정한 시각에 울린다. 못 받으면 얼마 뒤 한 번 더 울린다. 마지막 시각을 넘기면 울리지 않는다.
        private IEnumerator CallLoop(float minutes)
        {
            for (var tries = 0; tries < 2; tries++)
            {
                while (day.Minutes < minutes || !day.Accepting) yield return null;
                if (day.Minutes > flow.GroupLastCallMinutes || !Ring()) yield break;
                while (state == State.Ringing) yield return null;
                if (state == State.Talking) yield break;
                minutes = day.Minutes + flow.GroupRetryMinutes;
            }
        }

        // 전화를 울린다. 개발자 패널도 이것을 부른다. 통화 중이거나 아직 찾아가지 않은 예약이 있으면 울리지 않는다.
        public bool Ring()
        {
            if (Busy || guest != null || flow.GroupMenu == null || !spawner.GroupRoom) return false;
            everCalled = true;
            chance = flow.GroupChance;
            menu = flow.GroupMenu;
            count = flow.RollGroupCount();
            state = State.Ringing;
            timeLeft = flow.GroupRingSeconds;
            ringTime = float.PositiveInfinity;
            return true;
        }

        // 전화를 받는다. 통화하는 동안 게임이 멈추므로 찾으러 올 시각은 받은 때를 기준으로 정한다.
        public void Use()
        {
            if (state != State.Ringing) return;
            state = State.Talking;
            ringer.Stop();
            pickupMinutes = flow.RollGroupPickupMinutes(day.Minutes, day.MinutesPerSecond);
            var clock = BusinessDay.Clock(pickupMinutes);
            var caller = callers[Random.Range(0, callers.Length)];
            var talk = new[]
            {
                Guest("phone.hello"),
                Owner("phone.helloReply"),
                Guest(orderKeys[Random.Range(0, orderKeys.Length)], menu.DisplayName, count),
                Guest("phone.pickup", clock),
            };
            var accepted = new[] { Owner("phone.accept", clock), Guest("phone.acceptReply") };
            var rejected = new[] { Owner("phone.reject"), Guest("phone.rejectReply") };
            screen.Open(caller.silhouette, talk, accepted, rejected, accept => Answer(accept, caller.body));
        }

        private static CallScreen.Line Guest(string key, params object[] args) => new CallScreen.Line(true, Loc.Get(key, args));
        private static CallScreen.Line Owner(string key, params object[] args) => new CallScreen.Line(false, Loc.Get(key, args));

        // 거절해도 아무 일도 없다. 돈을 더 벌지 못할 뿐이다.
        private void Answer(bool accept, GameObject body)
        {
            HangUp();
            if (!accept) return;
            guest = spawner.SpawnGroup(body, menu, count, pickupMinutes);
            // 010 다음이 0이나 1로 시작하는 번호는 실제로 쓰이지 않는다.
            memoNumber.text = Loc.Get("phone.memoNumber", $"010-{Random.Range(200, 2000):0000}-{Random.Range(0, 10000):0000}");
            memoIcon.texture = menu.Icon;
        }

        private void HangUp()
        {
            state = State.Idle;
            ringer.Stop();
        }

        private void Update()
        {
            if (state == State.Ringing)
            {
                timeLeft -= Time.deltaTime;
                if (timeLeft <= 0f) HangUp();
            }
            MoveBody();
            MoveHandset();
            RefreshMemo();
        }

        // 벨소리가 나는 동안만 떠서 떨리고, 쉬는 동안에는 내려앉는다.
        private void MoveBody()
        {
            var sounding = false;
            if (state == State.Ringing)
            {
                ringTime += Time.deltaTime;
                if (ringTime >= ringer.clip.length + ringGap)
                {
                    ringTime = 0f;
                    ringer.Play();
                }
                sounding = ringTime < ringer.clip.length;
            }
            hop = Mathf.Lerp(hop, sounding ? 1f : 0f, 1f - Mathf.Exp(-hopSpeed * Time.unscaledDeltaTime));
            var shake = Mathf.Sin(Time.time * shakeRate * 2f * Mathf.PI) * shakeAngle * hop;
            body.localPosition = Vector3.up * (hopHeight * hop);
            body.localRotation = Quaternion.Euler(0f, shake, shake * 0.6f);
        }

        // 받으면 수화기를 들어 올리고 줄을 두 끝에 맞춰 당긴다. 통화 중에는 게임이 멈춰 있어 멈추지 않는 시간으로 잰다.
        private void MoveHandset()
        {
            lift = Mathf.Lerp(lift, state == State.Talking ? 1f : 0f, 1f - Mathf.Exp(-liftSpeed * Time.unscaledDeltaTime));
            if (state != State.Talking && lift < 0.02f) lift = 0f;
            handset.localPosition = Vector3.Lerp(restPosition, handsetUp.localPosition, lift);
            handset.localRotation = Quaternion.Slerp(restRotation, handsetUp.localRotation, lift);
            var lifted = lift > 0f;
            if (restCord.activeSelf == lifted) restCord.SetActive(!lifted);
            if (tautCord.gameObject.activeSelf != lifted) tautCord.gameObject.SetActive(lifted);
            if (!lifted) return;
            var along = cordPlug.position - cordBase.position;
            tautCord.SetPositionAndRotation(cordBase.position, Quaternion.LookRotation(along));
            tautCord.localScale = new Vector3(1f, 1f, along.magnitude / cordLength);
        }

        // 예약한 손님이 떠날 때까지 메모지를 붙여 두고 남은 개수를 맞춘다.
        private void RefreshMemo()
        {
            var open = guest != null && guest.IsOpen;
            if (memo.activeSelf != open) memo.SetActive(open);
            if (!open)
            {
                guest = null;
                return;
            }
            memoTime.text = Loc.Get("phone.memoPickup", BusinessDay.Clock(pickupMinutes));
            memoOrder.text = Loc.Get("phone.memoOrder", menu.DisplayName, guest.Order.Count);
        }

        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get(nameText);
            if (state == State.Ringing) sheet.Note = Loc.Get("phone.ringing");
            else if (guest != null)
            {
                sheet.AddRow(menu.Icon, menu.DisplayName, $"x{guest.Order.Count}");
                sheet.Note = Loc.Get("phone.memoTime", BusinessDay.Clock(pickupMinutes));
            }
        }
    }
}
