// 카운터 끝 유선 전화기. 그날 단체 전화가 오면 띠릉띠릉 울리며 떠서 떨리고, 받으면 통화 화면(CallScreen)에서 주문을 듣고 수락과 거절을 고르게 하며, 수락한 예약을 메모지에 적고 찾으러 오는 손님을 부른다
using System.Collections;
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Player;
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

        private const int ShotLayer = 31;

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
        [Tooltip("스토리 단체 주문. 전화가 올 차례면 그날은 일반 단체 전화 대신 이 전화가 온다. 비우면 일반 단체 전화만 온다.")]
        [SerializeField] private StoryGroup story;
        [Tooltip("스토리 전화를 못 받았을 때 다시 울리기까지의 게임 분. 받을 때까지 되풀이한다.")]
        [SerializeField] private float storyRetryMinutes = 20f;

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
        [Tooltip("받는 동안 수화기를 드는 자리. x, y는 화면에서의 자리(왼쪽 아래 0, 오른쪽 위 1)이고 z는 눈에서 떨어진 거리(m)다.")]
        [SerializeField] private Vector3 holdSpot = new Vector3(0.17f, 0.62f, 0.5f);
        [Tooltip("받는 동안 카메라 기준으로 수화기를 돌리는 각도.")]
        [SerializeField] private Vector3 holdAngles = new Vector3(75f, 68f, 182f);
        [Tooltip("수화기를 그 자리까지 들거나 내려놓는 데 걸리는 시간(초)과, 가는 길에 위로 휘는 높이(m).")]
        [SerializeField] private float liftSeconds = 0.45f;
        [SerializeField] private float liftArc = 0.12f;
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
        [Tooltip("손님 말투의 수. 말투마다 phone.order, phone.acceptReply, phone.rejectReply 뒤에 1부터 번호를 붙인 문자열이 있다.")]
        [SerializeField] private int guestStyles = 8;
        [Tooltip("사장 말의 수. phone.hello, phone.accept, phone.reject 뒤에 1부터 번호를 붙인 문자열이 있다.")]
        [SerializeField] private int ownerLines = 3;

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
        // 그날 일반 단체 전화를 이미 받았는지(수락과 거절 모두).
        private bool calledToday;
        private float timeLeft;
        private float hop;
        private float lift;
        private float ringTime;
        private Vector3 restPosition;
        private Quaternion restRotation;
        private Coroutine loop;
        // 받는 동안 HeldItem 층으로 옮긴 수화기 조각과 원래 층. 화면 앞의 다른 물건에 잘리지 않게 한다.
        private Transform[] handsetParts;
        private int handsetLayer;
        // 통화 화면에 겹쳐 보일 수화기 그림. 통화 중에는 게임과 시점이 멈춰 있어 한 번만 찍는다.
        private RenderTexture handsetShot;

        // 지금 통화 중이거나 받은 예약.
        private MenuData menu;
        private int count;
        private float pickupMinutes;
        private OrderCustomer guest;
        // 지금 울리거나 통화 중인 스토리 단체. 일반 단체 전화면 null이다.
        private StoryOrderData calling;
        // 지난 통화의 손님 말투. 같은 말투가 잇달아 나오지 않게 한다.
        private int lastStyle;

        public bool Busy => state != State.Idle;
        public string UseLabel => state == State.Ringing ? Loc.Get("phone.answer") : "";

        private void Awake()
        {
            chance = flow.GroupChance;
            restPosition = handset.localPosition;
            restRotation = handset.localRotation;
            handsetParts = handset.GetComponentsInChildren<Transform>(true);
            handsetLayer = handset.gameObject.layer;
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
            if (story != null && story.Due != null)
            {
                loop = StartCoroutine(StoryLoop(flow.RollGroupCallMinutes()));
                return;
            }
            if (day.Day < flow.GroupFirstDay) return;
            if (everCalled && Random.value >= chance)
            {
                chance = Mathf.Min(1f, chance + flow.GroupChanceStep);
                return;
            }
            loop = StartCoroutine(CallLoop(flow.RollGroupCallMinutes()));
        }

        // 개발자 패널의 하루 스킵. 그날 올 전화를 받은 것으로 친다. 스토리 전화면 수락만 하고, 일반 단체면 그 주문의 메뉴와 개수를 돌려준다. 없으면 개수가 0이다.
        public (MenuData menu, int count) SkipCall()
        {
            if (story != null && story.Due != null)
            {
                story.Accept(story.Due);
                return default;
            }
            // 이미 받은 예약은 손님으로 기다리고 있다. 영업을 시작한 뒤에는 그날 전화가 올지가 정해져 있다.
            if (guest != null || calledToday || day.Day < flow.GroupFirstDay || (story != null && story.Active != null)) return default;
            if (!day.Started) OnOpened();
            if (loop == null) return default;
            everCalled = true;
            chance = flow.GroupChance;
            return (flow.GroupMenu, flow.RollGroupCount());
        }

        private void OnDayStarted()
        {
            if (loop != null) StopCoroutine(loop);
            loop = null;
            guest = null;
            calledToday = false;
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

        // 스토리 단체 전화는 놓치면 안 되므로 받을 때까지 되풀이해 울린다. 그날 끝내 못 받으면 다음 날 다시 온다.
        private IEnumerator StoryLoop(float minutes)
        {
            while (story.Due != null)
            {
                while (day.Minutes < minutes || !day.Accepting) yield return null;
                RingStory();
                while (state == State.Ringing) yield return null;
                if (state == State.Talking) yield break;
                minutes = day.Minutes + storyRetryMinutes;
            }
        }

        // 다음 스토리 단체 전화를 울린다. 개발자 패널도 이것을 부른다.
        public bool RingStory()
        {
            if (Busy || guest != null || story == null || story.Next == null) return false;
            calling = story.Next;
            StartRinging();
            return true;
        }

        private void StartRinging()
        {
            state = State.Ringing;
            timeLeft = flow.GroupRingSeconds;
            ringTime = float.PositiveInfinity;
        }

        // 전화를 울린다. 개발자 패널도 이것을 부른다. 통화 중이거나 아직 찾아가지 않은 예약이 있으면 울리지 않는다.
        public bool Ring()
        {
            if (Busy || guest != null || flow.GroupMenu == null || !spawner.GroupRoom || (story != null && story.Active != null)) return false;
            calling = null;
            everCalled = true;
            chance = flow.GroupChance;
            menu = flow.GroupMenu;
            count = flow.RollGroupCount();
            StartRinging();
            return true;
        }

        // 전화를 받는다. 통화하는 동안 게임이 멈추므로 찾으러 올 시각은 받은 때를 기준으로 정한다.
        public void Use()
        {
            if (state != State.Ringing) return;
            state = State.Talking;
            ringer.Stop();
            if (calling != null)
            {
                screen.Open(calling.Portrait, story.Lines(calling.Talk), null, null, _ => AnswerStory(), calling.SpeakerKey);
                return;
            }
            calledToday = true;
            pickupMinutes = flow.RollGroupPickupMinutes(day.Minutes, day.MinutesPerSecond);
            var hour = Mathf.FloorToInt(pickupMinutes / 60f);
            var minute = Mathf.RoundToInt(pickupMinutes % 60f);
            var clock = minute == 0 ? Loc.Get("phone.hour", hour) : Loc.Get("phone.hourMinute", hour, minute);
            var caller = callers[Random.Range(0, callers.Length)];
            var style = Random.Range(1, guestStyles + 1);
            if (style == lastStyle) style = style % guestStyles + 1;
            lastStyle = style;
            var talk = new[]
            {
                new CallScreen.Line(false, OwnerLine("phone.hello")),
                new CallScreen.Line(true, Loc.Get("phone.order" + style, clock, menu.DisplayName, count)),
            };
            var accepted = new[]
            {
                new CallScreen.Line(false, OwnerLine("phone.accept", clock)),
                new CallScreen.Line(true, Loc.Get("phone.acceptReply" + style)),
            };
            var rejected = new[]
            {
                new CallScreen.Line(false, OwnerLine("phone.reject")),
                new CallScreen.Line(true, Loc.Get("phone.rejectReply" + style)),
            };
            screen.Open(caller.silhouette, talk, accepted, rejected, accept => Answer(accept, caller.body));
        }

        private string OwnerLine(string key, params object[] args) => Loc.Get(key + Random.Range(1, ownerLines + 1), args);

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

        // 스토리 전화는 거절이 없다. 다 들으면 받은 것이다.
        private void AnswerStory()
        {
            HangUp();
            story.Accept(calling);
            WriteStoryMemo(calling);
        }

        private void WriteStoryMemo(StoryOrderData order)
        {
            memoNumber.text = Loc.Get("phone.memoAddress", Loc.Get(order.AddressKey));
            memoIcon.texture = order.Menu.Icon;
        }

        // 지금 단체 전화 확률과 한 번이라도 왔는지. 저장할 때 읽는다.
        public float Chance => chance;
        public bool EverCalled => everCalled;

        // 저장한 전화 확률을 되돌리고, 받아 둔 스토리 주문이 있으면 메모지를 다시 적는다.
        public void Restore(float savedChance, bool called)
        {
            chance = savedChance;
            everCalled = called;
            if (story != null && story.Active != null) WriteStoryMemo(story.Active);
        }

        private void HangUp()
        {
            state = State.Idle;
            ringer.Stop();
            if (handsetShot == null) return;
            handsetShot.Release();
            Destroy(handsetShot);
            handsetShot = null;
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

        // 받으면 수화기를 화면 왼쪽으로 가져가고 줄을 두 끝에 맞춰 당긴다. 통화 중에는 게임이 멈춰 있어 멈추지 않는 시간으로 잰다.
        private void MoveHandset()
        {
            lift = Mathf.MoveTowards(lift, state == State.Talking ? 1f : 0f, Time.unscaledDeltaTime / liftSeconds);
            handset.localPosition = restPosition;
            handset.localRotation = restRotation;
            if (lift > 0f)
            {
                var cam = Camera.main;
                var way = Mathf.SmoothStep(0f, 1f, lift);
                handset.position = Vector3.Lerp(handset.position, cam.ViewportToWorldPoint(holdSpot), way) + Vector3.up * (Mathf.Sin(way * Mathf.PI) * liftArc);
                handset.rotation = Quaternion.Slerp(handset.rotation, cam.transform.rotation * Quaternion.Euler(holdAngles), way);
            }
            if (lift >= 1f && handsetShot == null) ShootHandset();
            var lifted = lift > 0f;
            if (restCord.activeSelf == lifted)
            {
                restCord.SetActive(!lifted);
                var layer = lifted ? LayerMask.NameToLayer(FixtureCarrier.HeldLayer) : handsetLayer;
                foreach (var part in handsetParts) part.gameObject.layer = layer;
            }
            if (tautCord.gameObject.activeSelf != lifted) tautCord.gameObject.SetActive(lifted);
            if (!lifted) return;
            var along = cordPlug.position - cordBase.position;
            tautCord.SetPositionAndRotation(cordBase.position, Quaternion.LookRotation(along));
            tautCord.localScale = new Vector3(1f, 1f, along.magnitude / cordLength);
        }

        // 수화기만 화면과 같은 시점으로 투명한 그림에 찍어 통화 화면에 넘긴다.
        private void ShootHandset()
        {
            var view = Camera.main;
            handsetShot = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var cam = new GameObject("수화기 카메라").AddComponent<Camera>();
            cam.enabled = false;
            cam.transform.SetPositionAndRotation(view.transform.position, view.transform.rotation);
            cam.fieldOfView = view.fieldOfView;
            cam.nearClipPlane = view.nearClipPlane;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.clear;
            // 손에 든 다른 물건이 같이 찍히지 않게 찍는 동안만 수화기를 아무도 쓰지 않는 마지막 층에 둔다.
            cam.cullingMask = 1 << ShotLayer;
            cam.targetTexture = handsetShot;
            var held = handset.gameObject.layer;
            foreach (var part in handsetParts) part.gameObject.layer = ShotLayer;
            cam.Render();
            foreach (var part in handsetParts) part.gameObject.layer = held;
            cam.targetTexture = null;
            Destroy(cam.gameObject);
            screen.ShowHandset(handsetShot, holdSpot);
        }

        // 예약한 손님이 떠날 때까지 메모지를 붙여 두고 남은 개수를 맞춘다.
        private void RefreshMemo()
        {
            if (story != null && story.Active != null)
            {
                var order = story.Active;
                if (!memo.activeSelf) memo.SetActive(true);
                memoTime.text = Loc.Get(story.IsDeliveryDay ? "phone.memoToday" : "phone.memoTomorrow", story.ArriveClock);
                memoOrder.text = Loc.Get("phone.memoOrder", order.Menu.DisplayName, order.Count);
                return;
            }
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
            else if (story != null && story.Active != null)
            {
                sheet.AddRow(story.Active.Menu.Icon, story.Active.Menu.DisplayName, $"x{story.Active.Count}");
                sheet.Note = Loc.Get(story.IsDeliveryDay ? "phone.today" : "phone.tomorrow", story.ArriveClock);
            }
            else if (guest != null)
            {
                sheet.AddRow(menu.Icon, menu.DisplayName, $"x{guest.Order.Count}");
                sheet.Note = Loc.Get("phone.memoTime", BusinessDay.Clock(pickupMinutes));
            }
        }
    }
}
