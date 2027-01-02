// 튜토리얼 진행. 오른쪽 위 패널과 PC 바탕화면 오른쪽 패널에 단계와 할 일 체크 줄을 보이고, 화살표와 강조로 지금 할 일을 안내한다. 5단계까지는 영업을 열 수 없고, 건너뛰기 키를 길게 누르면 끝낸다
using System.Collections.Generic;
using Dosirak.Audio;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Orders;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

namespace Dosirak.Tutorial
{
    public class TutorialGuide : MonoBehaviour
    {
        [System.Serializable]
        private class PurchaseGoal
        {
            public ShopItemData item;
            public int count = 1;
        }

        private enum Stage { Sign, Buy, Carry, Fry, Rice, Well, Open, Bowl, Pack, Deliver, Close, Done, Skipped }

        [SerializeField] private PcDesktop desktop;
        [SerializeField] private ShopWindow window;
        [SerializeField] private TutorialMarker marker;
        [Tooltip("5단계까지 영업을 열지 못하게 막을 영업 하루.")]
        [SerializeField] private BusinessDay day;

        [Header("건너뛰기")]
        [SerializeField] private InputActionAsset actions;
        [Tooltip("건너뛰기 안내 글. HUD 패널 맨 아래 오른쪽 줄이다. 키 이름은 액션 바인딩에서 읽는다.")]
        [SerializeField] private TMP_Text skipText;
        [Tooltip("건너뛰기 글의 키 글자 뒤에 까는 키 모양 배경. 패널 안에서 레이아웃을 무시하고 글 바로 앞 형제로 둔다.")]
        [SerializeField] private RectTransform keyBackground;
        [Tooltip("키 글자 양옆에 띄울 거리(캔버스 단위). 키 배경이 옆 글자에 닿지 않게 한다.")]
        [SerializeField] private float keyGap = 9f;
        [Tooltip("건너뛰기 키를 누르는 동안 차는 원형 게이지(Filled Radial). 조준점 가운데에 하나, 키 배경 둘레에 하나다.")]
        [SerializeField] private Image aimGauge;
        [SerializeField] private Image textGauge;
        [Tooltip("건너뛰기 키를 이만큼(초) 누르고 있으면 튜토리얼을 다 마친 것으로 치고 퇴근한다.")]
        [SerializeField] private float skipHoldSeconds = 1.5f;
        [Tooltip("건너뛰면 그 자리에서 바로 정산하고, 남은 단계는 다음 날로 넘어가는 검은 화면 뒤에서 끝낸다.")]
        [SerializeField] private PlayerController controller;
        [SerializeField] private Settlement settlement;
        [SerializeField] private ShopVan van;
        [SerializeField] private DayLedger ledger;
        [SerializeField] private ShopReputation reputation;

        [Header("패널")]
        [Tooltip("화면 오른쪽 위 패널. PC를 쓰는 동안 페이드로 숨긴다.")]
        [SerializeField] private TutorialPanelView hudPanel;
        [Tooltip("PC 바탕화면 오른쪽의 같은 패널. 바탕화면에 늘 붙어 있다. 앱 창이 열리면 창이 그 위를 덮는다.")]
        [SerializeField] private TutorialPanelView desktopPanel;
        [Tooltip("할 일 줄의 개수(0/1) 색. 아직 못 했을 때.")]
        [SerializeField] private Color pendingCountColor = new Color(0.78f, 0.25f, 0.2f);
        [Tooltip("할 일 줄의 개수(1/1) 색. 다 했을 때.")]
        [SerializeField] private Color doneCountColor = new Color(0.25f, 0.6f, 0.3f);

        [Header("0단계. 내 가게 간판 걸기")]
        [SerializeField] private TutorialSign sign;

        [Header("1단계. 재료 구매")]
        [SerializeField] private List<PurchaseGoal> buyGoals = new List<PurchaseGoal>();
        [Tooltip("화살표가 가리킬 PC 자리.")]
        [SerializeField] private Transform pcTarget;

        [Header("2단계. 택배 상자 옮기기")]
        [Tooltip("손에 든 것을 알아볼 플레이어 루트.")]
        [SerializeField] private Transform player;
        [SerializeField] private DeliveryZone delivery;
        [Tooltip("옮길 상자에 벽을 뚫고 보이는 외곽선을 그린다.")]
        [SerializeField] private TutorialOutline outline;
        [Tooltip("상자를 옮겨 놓을 주방 안(월드 좌표). 상자나 내용물을 든 사람, 또는 놓인 상자나 내용물이 이 안에 들어오면 옮긴 것으로 본다.")]
        [SerializeField] private Bounds kitchenArea;
        [Tooltip("상자 바닥에서 화살표 기준 높이까지(m). 상자 위에 뜨게 한다.")]
        [SerializeField] private float boxMarkerHeight = 0.25f;

        [Tooltip("워머까지 주방에 들인 뒤 정해진 자리에 놓게 한다. 워머를 든 동안 이 자리에 딱 맞춰진다.")]
        [SerializeField] private ShopItemData warmerItem;
        [SerializeField] private Placement.SnapSpot warmerSpot;
        [SerializeField] private FixtureCarrier carrier;
        [Tooltip("워머 자리와 놓인 워머 바닥에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float warmerMarkerHeight = 0.6f;

        [Header("3단계. 치킨 튀기기")]
        [SerializeField] private TutorialFry fry;
        [Tooltip("튀긴 뒤 워머에 넣기까지. 3단계 전체를 맡는다.")]
        [SerializeField] private TutorialWarm warm;
        [Tooltip("튀김이 식는다고 트레이 위에, 워머는 식지 않는다고 워머 위에 잠깐 알리는 패널.")]
        [SerializeField] private TutorialNotice notice;
        [Tooltip("튀김이 식는다고 알리는 동안 튀김 트레이의 설명과 온도계를 보여 줄 설명 패널.")]
        [SerializeField] private InfoPanel infoPanel;
        [Tooltip("그동안 온도계 옆에서 온도계를 가리키는 화살표. 꺼 둔다. 옆으로 흔들리는 거리(캔버스 단위)와 1초에 흔들리는 횟수.")]
        [SerializeField] private RectTransform thermoArrow;
        [SerializeField] private float thermoArrowBob = 9f;
        [SerializeField] private float thermoArrowSpeed = 1.5f;
        [Tooltip("트레이와 워머 원점에서 알림 패널 밑까지의 높이(m).")]
        [SerializeField] private float trayNoticeHeight = 0.2f;
        [Tooltip("튀김이 식는다는 알림의 높이(m). 함께 띄우는 설명 패널의 제목을 가리지 않게 더 높다.")]
        [SerializeField] private float heatNoticeHeight = 0.34f;
        [SerializeField] private float warmerNoticeHeight = 0.65f;

        [Header("4단계. 밥하기")]
        [SerializeField] private TutorialRice rice;

        [Header("5단계. 작업대 홈 파기")]
        [SerializeField] private TutorialWell well;
        [Tooltip("화면 오른쪽 아래 키 안내와, 건설 모드 키만 밝게 남기고 화면을 덮을 덮개. 덮개는 꺼 둔다.")]
        [SerializeField] private KeyGuide keyGuide;
        [SerializeField] private SpotlightOverlay keyDim;
        [Tooltip("키 안내 칩에 두를 강조 테두리 본(PC 화면의 것과 같다).")]
        [SerializeField] private GameObject highlightTemplate;
        [Tooltip("화면 전체에서 키 안내 칩까지 어둠이 좁혀지는 시간(초).")]
        [SerializeField] private float keyDimSeconds = 0.8f;

        [Header("6단계. 가게 열기, 7단계. 치킨마요 만들기, 8단계. 포장해서 건네기")]
        [SerializeField] private TutorialOpen open;
        [SerializeField] private TutorialBowl bowl;
        [SerializeField] private TutorialPack pack;

        [Header("9단계. 배달 주문")]
        [SerializeField] private TutorialDeliver deliver;
        [Tooltip("봉투를 올린 픽업대에서 알림 패널 밑까지의 높이(m).")]
        [SerializeField] private float pickupNoticeHeight = 0.45f;
        [Tooltip("픽업대 위 알림 하나를 띄워 두는 시간(초). 두 개가 이어서 떠서 다른 알림보다 짧다.")]
        [SerializeField] private float pickupNoticeSeconds = 2f;

        [Header("10단계. 마감과 퇴근")]
        [SerializeField] private TutorialClose close;

        [Header("쓰레기 버리기")]
        [SerializeField] private PlayerInteractor interactor;
        [Tooltip("쓰레기(다 쓴 봉지)를 들고 있는 동안 화살표가 가리킬 쓰레기통. 처음 버릴 때까지만 가리킨다.")]
        [SerializeField] private Transform trashBin;
        [Tooltip("쓰레기통 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float trashHeight = 0.85f;

        [Header("시험용 단계 스킵 (개발자 패널)")]
        [Tooltip("2단계를 스킵할 때 상자를 늘어놓을 주방 바닥(월드 좌표).")]
        [SerializeField] private Bounds skipBoxArea;

        // 도착한 튜토리얼 택배 하나. 한 번 주방에 들어오면 다시 나가도 옮긴 것으로 둔다.
        private class Parcel
        {
            public ShopItemData Item;
            public GameObject Box;
            // 상자에 들어 있던 물건(봉지, 트레이 등)이나 풀어서 나온 기구. 상자가 채워지기 전에는 비어 있다.
            public readonly List<GameObject> Contents = new List<GameObject>();
            // 지금 외곽선을 그린 것.
            public GameObject Outlined;
            public bool Moved;
        }

        private readonly List<Parcel> parcels = new List<Parcel>();
        private Transform markedBox;
        private string markedKey;
        // 상자에서 꺼낸 워머와, 정해진 자리에 놓았는지.
        private Placement.Movable warmer;
        private bool warmerSet;
        // 3단계부터 단계마다 하나씩 맡는 진행과, 지금 띄운 화살표, 외곽선, 할 일 상태.
        private TutorialTask task;
        private Transform taskMark;
        private string taskText;
        private GameObject taskFetch;
        private int taskState;
        private bool skipping;
        // 건너뛰기로 첫날을 통째로 끝내는 중이거나 끝냈는지.
        private bool skippedDay;
        // 건너뛴 뒤 영수증이 떠 있는 동안. 단계를 세지 않고 안내도 띄우지 않는다.
        private bool receiptUp;
        private readonly List<AudioSource> hushed = new List<AudioSource>();
        // 튀김이 식는다는 알림을 띄웠는지. 3단계에서 치킨을 트레이에 다 담으면 한 번만 띄운다.
        private bool coolNoticed;
        // 온도계에 두른 강조 테두리.
        private GameObject thermoFrame;
        private Vector2 thermoArrowHome;
        // 봉투를 픽업대에 올렸을 때 기사가 알아서 가져간다는 알림과 식지 않는다는 알림을 띄웠는지. 한 번만 띄운다.
        private bool pickupNoticed;
        // 지금 손에 든 쓰레기와, 한 번이라도 버렸는지.
        private Item heldTrash;
        private bool trashDone;
        // 건설 모드 키 안내 칩에 두른 테두리와, 어둠이 좁혀진 시간(초).
        private GameObject keyFrame;
        private float keyDimTime;
        private int shownPending;
        // 외곽선을 그린 워머 자리(워머를 든 동안)나, 주방에 들인 뒤의 워머 또는 그 상자.
        private GameObject warmerFetch;
        private Stage stage;
        private readonly Dictionary<ShopItemData, int> bought = new Dictionary<ShopItemData, int>();
        private InputAction skip;
        private float skipHeld;

        private void Awake()
        {
            window.Purchased += OnPurchased;
            delivery.Delivered += OnDelivered;
            skip = actions.FindActionMap("Player", true).FindAction("SkipTutorial", true);
            thermoArrowHome = thermoArrow.anchoredPosition;
        }

        private void OnDestroy()
        {
            if (window != null) window.Purchased -= OnPurchased;
            if (delivery != null) delivery.Delivered -= OnDelivered;
        }

        private void Start()
        {
            var key = skip.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
            skipText.text = Loc.Get("tutorial.skip", $"<space={keyGap}>{key}<space={keyGap}>");
            day.OpenLocked = true;
            day.LeaveLocked = true;
            ShowSkipGauge(0f);
            // 저장은 첫날을 마친 뒤에만 되므로, 이어하면 튜토리얼은 이미 끝난 것이다.
            Begin(Save.SaveSession.Loading != null ? Stage.Skipped : Stage.Sign);
        }

        private void Update()
        {
            if (stage >= Stage.Done || receiptUp) return;
            var pcOn = desktop.IsOn;
            hudPanel.SetShown(!pcOn && !skippedDay);
            if (stage <= Stage.Carry) RememberContents();
            if (stage == Stage.Carry) UpdateCarry();
            else if (task != null) UpdateTask();
            marker.SetVisible(!pcOn);
            // PC 화면을 가리지 않게 PC를 쓰는 동안은 외곽선도 숨긴다.
            outline.enabled = !pcOn;
            if (pcOn) notice.Hide();
            if (infoPanel.Forced != null && !notice.IsShowing) ShowHeat(null);
            if (thermoArrow.gameObject.activeSelf)
                thermoArrow.anchoredPosition = thermoArrowHome + Vector2.right * ((1f + Mathf.Sin(Time.unscaledTime * thermoArrowSpeed * Mathf.PI * 2f)) * thermoArrowBob);
            UpdateSkip();
            PlaceKeyBackground();
            ShowBuildKey();
        }

        // 건설 모드 키를 눌러야 할 때 키 안내 칩에 깜빡이는 테두리를 두르고, 칩과 튜토리얼 패널만 밝게 남기고 화면을 어둡게 덮는다.
        // 갑자기 어두워지지 않게, 화면 바깥에서 칩 쪽으로 어둠이 좁혀 들어간다.
        private void ShowBuildKey()
        {
            var chip = keyGuide.BuildChip;
            var show = stage == Stage.Well && well.NeedsBuildKey && !notice.IsShowing && chip != null && chip.gameObject.activeInHierarchy;
            if (keyDim.gameObject.activeSelf != show) keyDim.gameObject.SetActive(show);
            if (keyFrame != null && keyFrame.activeSelf != show) keyFrame.SetActive(show);
            if (!show)
            {
                keyDimTime = 0f;
                return;
            }
            if (keyFrame == null) keyFrame = ShopWindow.AddFrame(highlightTemplate, chip);
            keyDimTime += Time.unscaledDeltaTime;
            keyDim.Focus = Mathf.SmoothStep(0f, 1f, keyDimTime / keyDimSeconds);
            keyDim.SetHoles(new[] { (RectTransform)keyFrame.transform, (RectTransform)hudPanel.transform });
        }

        // 건너뛰기 키를 skipHoldSeconds 동안 누르고 있으면 첫날을 통째로 끝낸다. 누르는 동안 게이지가 차고, 떼면 처음부터 다시 센다.
        // PC나 메뉴를 쓰는 동안과 정산 중에는 받지 않는다.
        private void UpdateSkip()
        {
            if (skippedDay) return;
            skipHeld = skip.IsPressed() && controller.IsActive && !skipping ? skipHeld + Time.unscaledDeltaTime : 0f;
            ShowSkipGauge(skipHeld / skipHoldSeconds);
            if (skipHeld >= skipHoldSeconds) SkipDay();
        }

        // 서 있던 자리에서 바로 첫날 영수증을 띄운다. 남은 단계에서 쓰고 벌 돈과 별점은 지금 한꺼번에 셈하고,
        // 손님과 기사는 부르지 않는다. 물건을 놓고 치우는 일은 다음 날로 넘어가며 화면이 검게 덮인 동안 한다.
        private void SkipDay()
        {
            skippedDay = receiptUp = true;
            hudPanel.SetShown(false);
            ShowSkipGauge(0f);
            marker.Hide();
            outline.Clear();
            notice.Hide();
            ShowHeat(null);
            keyDim.gameObject.SetActive(false);
            if (keyFrame != null) keyFrame.SetActive(false);

            if (stage <= Stage.Buy)
            {
                foreach (var goal in buyGoals)
                    if (Bought(goal.item) < goal.count) window.Pay(goal.item, goal.count - Bought(goal.item));
            }
            else if (stage == Stage.Fry && warm.Missing != null) window.Pay(warm.Missing, 1);
            // 방문 손님과 배달 한 건씩이다.
            var sales = stage <= Stage.Pack ? 2 : stage == Stage.Deliver ? 1 : 0;
            for (var i = 0; i < sales; i++)
            {
                ledger.RecordSale(open.Menu);
                reputation.RecordSuccess(false);
            }
            settlement.BeginHere(van, FinishSkippedDay());
        }

        // 검은 화면 뒤에서 가게를 남은 단계를 마친 모습으로 만들고 마감한다. 다음 날이 되면 튜토리얼은 평소처럼 끝난다.
        private System.Collections.IEnumerator FinishSkippedDay()
        {
            const int tries = 5;
            receiptUp = false;
            foreach (var item in interactor.EmptyHands()) PutBack(item);
            // 없앤 낱개는 프레임이 끝나야 사라진다. 그 전에 튀기기 단계가 가져다 쓰지 않게 기다린다.
            yield return null;
            // 내솥에 물을 받는 중이면 다 받을 때까지 그 단계를 넘기지 못하므로 몇 번 더 해 본다.
            for (var i = 0; i < tries && stage <= Stage.Well; i++) yield return SkipSteps((int)Stage.Well);
            if (stage < Stage.Close) Begin(Stage.Close);
            close.Tidy();
            yield return null;
        }

        // 건너뛴 뒤 다음 날이 될 때까지 영수증과 클릭 소리만 남기고 모두 끈다. 몰아서 나는 구매, 주문, 조리 소리와 거리 소리, 음악이 들리지 않는다.
        // 그동안 새로 나는 소리도 첫 순간부터 들리지 않게, 프레임마다 모든 일이 끝난 뒤에 다시 찾는다.
        private void LateUpdate()
        {
            if (!skippedDay) return;
            if (stage < Stage.Done)
            {
                foreach (var source in FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude))
                {
                    if (source.mute || source.GetComponent<ReceiptShow>() != null || source.GetComponent<ClickSound>() != null) continue;
                    source.mute = true;
                    hushed.Add(source);
                }
                return;
            }
            foreach (var source in hushed)
                if (source != null) source.mute = false;
            hushed.Clear();
        }

        // 건너뛸 때 손에 들고 있던 것을 둔다. 낱개는 같은 것이 똑같이 익은 채로 든 용기에 도로 담고(없으면 없앤다), 튀김 바구니는 튀김기에, 나머지는 주방 바닥에 놓는다.
        private void PutBack(Item item)
        {
            if (item.IsPiece)
            {
                foreach (var c in FindObjectsByType<PieceContainer>(FindObjectsInactive.Exclude))
                {
                    if (c.Count == 0 || c.Last.Data != item.Data || c.Last.Doneness != item.Doneness || !(c.CanReturn(item) || c.CanReceive(item))) continue;
                    c.Receive(item);
                    return;
                }
                Destroy(item.gameObject);
                return;
            }
            foreach (var slot in FindObjectsByType<FryerSlot>(FindObjectsInactive.Exclude))
            {
                if (!slot.CanReceive(item)) continue;
                slot.Receive(item);
                return;
            }
            if (!TutorialTask.TryFindSpot(skipBoxArea, item.LocalBox.size, out var spot)) spot = player.position;
            item.PlaceAt(new Pose(spot, Quaternion.identity));
        }

        // 두 게이지를 progress(0~1)만큼 채운다. 0이면 숨긴다.
        private void ShowSkipGauge(float progress)
        {
            var show = progress > 0f;
            foreach (var gauge in new[] { aimGauge, textGauge })
            {
                if (gauge == null) continue;
                if (gauge.gameObject.activeSelf != show) gauge.gameObject.SetActive(show);
                gauge.fillAmount = Mathf.Clamp01(progress);
            }
        }

        // 키 배경을 건너뛰기 글의 첫 글자(키 이름) 가운데에 맞춘다. 키 배경은 글 바로 앞 형제라 글자 뒤에 그려진다.
        private void PlaceKeyBackground()
        {
            if (keyBackground == null || skipText.textInfo.characterCount == 0) return;
            var first = skipText.textInfo.characterInfo[0];
            keyBackground.position = skipText.transform.TransformPoint((first.bottomLeft + first.topRight) * 0.5f);
        }

        private void SetText(string title, string desc)
        {
            hudPanel.SetText(title, desc);
            desktopPanel.SetText(title, desc);
        }

        private void Begin(Stage next)
        {
            var openBegun = stage >= Stage.Open;
            stage = next;
            task = null;
            carrier.Spot = null;
            // 할 일 없이 시작하는 단계(구매, 택배)에도 앞 단계의 외곽선이 남지 않게 한다.
            outline.Clear();
            switch (stage)
            {
                case Stage.Sign:
                    SetText(Loc.Get("tutorial.sign.title"), Loc.Get("tutorial.sign.desc"));
                    BeginTask(sign);
                    break;
                case Stage.Buy:
                    SetText(Loc.Get("tutorial.buy.title"), Loc.Get("tutorial.buy.desc"));
                    marker.Show(pcTarget, Loc.Get("tutorial.buy.marker"));
                    break;
                case Stage.Carry:
                    SetText(Loc.Get("tutorial.carry.title"), Loc.Get("tutorial.carry.desc"));
                    marker.Hide();
                    break;
                case Stage.Fry:
                    SetText(Loc.Get("tutorial.fry.title"), Loc.Get("tutorial.fry.desc"));
                    BeginTask(warm);
                    break;
                case Stage.Rice:
                    SetText(Loc.Get("tutorial.rice.title"), Loc.Get("tutorial.rice.desc"));
                    BeginTask(rice);
                    notice.Show(warm.FilledWarmer, Loc.Get("tutorial.warm.keepNotice"), warmerNoticeHeight);
                    break;
                case Stage.Well:
                    SetText(Loc.Get("tutorial.well.title"), Loc.Get("tutorial.well.desc"));
                    BeginTask(well);
                    break;
                case Stage.Open:
                    SetText(Loc.Get("tutorial.open.title"), Loc.Get("tutorial.open.desc"));
                    day.OpenLocked = false;
                    open.Begin();
                    BeginTask(open);
                    // 홈을 왜 팠는지 방금 재료를 담은 홈 트레이 위에 알린다.
                    notice.Show(well.FilledWell, Loc.Get("tutorial.bowl.wellNotice"), trayNoticeHeight);
                    break;
                case Stage.Bowl:
                    SetText(Loc.Get("tutorial.bowl.title"), Loc.Get("tutorial.bowl.desc"));
                    BeginTask(bowl);
                    break;
                case Stage.Pack:
                    SetText(Loc.Get("tutorial.pack.title"), Loc.Get("tutorial.pack.desc"));
                    BeginTask(pack);
                    break;
                case Stage.Deliver:
                    SetText(Loc.Get("tutorial.deliver.title"), Loc.Get("tutorial.deliver.desc"));
                    deliver.Begin();
                    BeginTask(deliver);
                    break;
                case Stage.Close:
                    deliver.End();
                    day.LeaveLocked = false;
                    SetText(Loc.Get("tutorial.close.title"), Loc.Get("tutorial.close.desc"));
                    close.Begin();
                    BeginTask(close);
                    break;
                // 퇴근해 다음 날이 되면 끝난다(Done). 이어하면 처음부터 끝난 상태다(Skipped). 패널을 없애고 평소 영업으로 돌린다.
                case Stage.Done:
                case Stage.Skipped:
                    sign.NameIfEmpty();
                    if (openBegun)
                    {
                        open.End();
                        deliver.End();
                        close.End();
                    }
                    well.End();
                    notice.Hide();
                    ShowHeat(null);
                    ShowSkipGauge(0f);
                    keyDim.gameObject.SetActive(false);
                    if (keyFrame != null) keyFrame.SetActive(false);
                    marker.Hide();
                    hudPanel.SetShown(false);
                    desktopPanel.SetShown(false, true);
                    day.OpenLocked = false;
                    day.LeaveLocked = false;
                    break;
            }
            ShowRows();
        }

        public bool Running => stage < Stage.Done;
        // 지금 단계 번호(0부터).
        public int CurrentStep => (int)stage;
        public const int LastStep = (int)Stage.Done - 1;

        // 지금 단계부터 step단계까지 차례로 끝낸 상태로 만든다(개발자 패널).
        public void SkipThrough(int step)
        {
            if (!skipping) StartCoroutine(SkipSteps(step));
        }

        private System.Collections.IEnumerator SkipSteps(int step)
        {
            skipping = true;
            while (Running && CurrentStep <= step)
            {
                var before = stage;
                CompleteStage();
                // 상자의 내용물은 다음 프레임에 채워진다. 단계는 평소처럼 스스로 넘어가고, 1초가 지나도 못 넘어가면 그만둔다.
                yield return null;
                for (var wait = 0f; stage == before && wait < 1f; wait += Time.unscaledDeltaTime) yield return null;
                if (stage == before)
                {
                    Debug.LogWarning($"튜토리얼 {CurrentStep}단계를 스킵하지 못했다.");
                    break;
                }
            }
            skipping = false;
        }

        private void CompleteStage()
        {
            switch (stage)
            {
                case Stage.Sign:
                    sign.Complete();
                    break;
                case Stage.Buy:
                    // 마지막 상품을 사는 순간 2단계로 넘어간다.
                    foreach (var goal in buyGoals)
                        if (Bought(goal.item) < goal.count) window.BuyNow(goal.item, goal.count - Bought(goal.item), skippedDay);
                    delivery.ArriveNow();
                    break;
                case Stage.Carry:
                    delivery.ArriveNow();
                    foreach (var p in parcels)
                    {
                        if (p.Moved) continue;
                        // 남은 것이 상자에 있으면 상자째, 꺼내 두었으면 하나씩 옮긴다.
                        for (var next = Pending(p); next != null; next = next == p.Box ? null : Pending(p))
                            if (!MoveToKitchen(next)) break;
                    }
                    PlaceWarmer();
                    break;
                case Stage.Fry:
                    if (warm.Missing != null) window.BuyNow(warm.Missing, 1, skippedDay);
                    delivery.ArriveNow();
                    warm.Complete();
                    break;
                case Stage.Rice:
                    rice.Complete();
                    break;
                case Stage.Well:
                    well.Complete();
                    break;
                case Stage.Open:
                    open.Complete();
                    break;
                case Stage.Bowl:
                    bowl.Complete();
                    break;
                case Stage.Pack:
                    pack.Complete();
                    break;
                case Stage.Deliver:
                    deliver.Complete();
                    break;
                case Stage.Close:
                    close.Complete();
                    break;
            }
        }

        private void OnPurchased(ShopItemData item, int count)
        {
            if (stage != Stage.Buy) return;
            bought[item] = Bought(item) + count;
            if (buyGoals.TrueForAll(g => Bought(g.item) >= g.count)) Begin(Stage.Carry);
            else ShowRows();
        }

        // 1단계에서 살 상품의 상자만 센다. 1단계가 끝나기 전에 먼저 도착한 상자도 기억해 두고, 2단계에 들어가면 강조한다.
        private void OnDelivered(ShopItemData item, GameObject box)
        {
            if (stage != Stage.Buy && stage != Stage.Carry) return;
            if (!buyGoals.Exists(g => g.item == item)) return;
            var parcel = new Parcel { Item = item, Box = box };
            if (box.TryGetComponent<DeliveryBox>(out var fixtureBox)) fixtureBox.Unpacked += fixture =>
            {
                parcel.Contents.Add(fixture.gameObject);
                if (item == warmerItem) warmer = fixture;
            };
            parcels.Add(parcel);
        }

        // 상자가 채워지면(도착한 다음 프레임) 든 물건을 기억한다. 봉지 안 낱개는 뺀다.
        private void RememberContents()
        {
            foreach (var p in parcels)
            {
                if (p.Contents.Count > 0 || p.Box == null || !p.Box.TryGetComponent<CardboardBox>(out _)) continue;
                foreach (var item in p.Box.GetComponentsInChildren<Item>(true))
                    if (!item.IsPiece) p.Contents.Add(item.gameObject);
            }
        }

        // 주방 안에 있는지. 손에 든 것은 든 사람의 위치로 본다. 벽 너머로 내민 것을 들어온 것으로 세지 않는다. 버리거나 써서 없어진 것은 옮긴 것으로 본다.
        private bool InKitchen(GameObject thing)
        {
            if (thing == null) return true;
            return kitchenArea.Contains(Held(thing) ? player.position : thing.transform.position);
        }

        private bool Held(GameObject thing) => thing.transform.root == player;

        // 이 택배에서 아직 옮기지 않은 것. 상자에 남은 것이 있으면 상자, 꺼내 두었으면 그 물건이다. 상자째 옮기든 내용물만 옮기든 모두 주방에 들어오면 null이다.
        private GameObject Pending(Parcel p)
        {
            if (p.Contents.Count == 0) return InKitchen(p.Box) ? null : p.Box;
            GameObject loose = null;
            foreach (var thing in p.Contents)
            {
                if (InKitchen(thing)) continue;
                if (p.Box != null && thing.transform.IsChildOf(p.Box.transform)) return p.Box;
                if (loose == null || Held(thing)) loose = thing;
            }
            return loose;
        }

        // 단계 스킵용. 상자나 꺼내 둔 물건, 기구를 주방 바닥 빈자리로 옮긴다.
        private bool MoveToKitchen(GameObject thing)
        {
            var bare = thing.TryGetComponent<Item>(out var item);
            var fixture = thing.GetComponent<Placement.Movable>();
            var loose = bare || (fixture != null && !thing.TryGetComponent<CardboardBox>(out _) && !thing.TryGetComponent<DeliveryBox>(out _));
            var box = bare ? item.LocalBox : loose ? fixture.LocalBox : default;
            if (!TutorialTask.TryFindSpot(skipBoxArea, loose ? box.size : DeliveryZone.BoxSize(thing.transform), out var spot)) return false;
            if (loose) spot -= new Vector3(box.center.x, box.min.y, box.center.z);
            if (!bare)
            {
                thing.transform.SetPositionAndRotation(spot, Quaternion.identity);
                return true;
            }
            // 물건은 들어 옮긴다. 위에 쌓인 것도 함께 온다.
            item.Hold(transform);
            item.PlaceAt(new Pose(spot, Quaternion.identity));
            return true;
        }

        // 단계 스킵용. 워머 상자를 풀어 정해진 자리에 놓는다.
        private void PlaceWarmer()
        {
            if (warmer == null)
            {
                var parcel = parcels.Find(p => p.Item == warmerItem);
                if (parcel != null && parcel.Box != null && parcel.Box.TryGetComponent<DeliveryBox>(out var box)) box.Unpack();
            }
            if (warmer != null) warmer.transform.SetPositionAndRotation(warmerSpot.transform.position, warmerSpot.transform.rotation);
        }

        // 주방에 들어온 택배를 체크하고, 남은 것 하나에 화살표를 띄운다. 모두 옮기고 워머를 정해진 자리에 놓으면 다음 단계로 넘어간다.
        private void UpdateCarry()
        {
            var changed = false;
            Transform next = null;
            var held = false;
            foreach (var p in parcels)
            {
                if (p.Moved) continue;
                var left = Pending(p);
                if (left != p.Outlined || left == null)
                {
                    if (!ReferenceEquals(p.Outlined, null)) outline.Remove(p.Outlined);
                    if (left != null) outline.Add(left);
                    p.Outlined = left;
                }
                if (left == null)
                {
                    p.Moved = true;
                    changed = true;
                    continue;
                }
                held |= Held(left);
                if (next == null) next = left.transform;
            }
            var pending = 0;
            foreach (var goal in buyGoals) pending += delivery.PendingBoxes(goal.item);
            // 워머를 상자에서 꺼내 들면 다른 택배가 남아 있어도 놓을 자리를 가리킨다. 다 옮긴 뒤에는 워머 상자나 엉뚱한 곳에 놓은 워머를 가리킨다.
            var holding = warmer != null && Held(warmer.gameObject);
            carrier.Spot = holding ? warmerSpot : null;
            var set = warmer != null && !holding && warmerSpot.IsAt(warmer);
            changed |= set != warmerSet;
            warmerSet = set;
            var allMoved = pending == 0 && parcels.TrueForAll(p => p.Moved);
            if (allMoved && warmerSet)
            {
                Begin(Stage.Fry);
                return;
            }
            if (changed || pending != shownPending) ShowRows();
            shownPending = pending;

            // 옮기는 중에는 화살표를 숨긴다.
            if (held) next = null;
            var key = "tutorial.carry.marker";
            var height = boxMarkerHeight;
            GameObject fetch = null;
            if (holding)
            {
                next = warmerSpot.transform;
                // 자리에 둔 보이지 않는 워머 모양(MeshFilter)에 외곽선을 그려 놓을 곳을 알린다.
                fetch = warmerSpot.gameObject;
                key = "tutorial.carry.placeWarmer";
                height = warmerMarkerHeight;
            }
            else if (allMoved)
            {
                var box = warmer == null ? parcels.Find(p => p.Item == warmerItem)?.Box : null;
                fetch = warmer != null ? warmer.gameObject : box;
                if (fetch != null && Held(fetch)) fetch = null;
                next = fetch != null ? fetch.transform : null;
                key = warmer != null ? "tutorial.carry.moveWarmer" : "tutorial.warm.unpack";
                height = warmerMarkerHeight;
            }
            if (fetch != warmerFetch)
            {
                if (!ReferenceEquals(warmerFetch, null)) outline.Remove(warmerFetch);
                if (fetch != null) outline.Add(fetch);
                warmerFetch = fetch;
            }
            if (next == markedBox && key == markedKey) return;
            markedBox = next;
            markedKey = key;
            if (next != null) marker.Show(next, Loc.Get(key), height);
            else marker.Hide();
        }

        private void BeginTask(TutorialTask next)
        {
            task = next;
            taskMark = null;
            taskText = null;
            taskFetch = null;
            taskState = 0;
            marker.Hide();
            task.Check();
        }

        // 다음에 할 일이 바뀔 때만 화살표, 외곽선, 할 일 줄을 고친다. 알림을 띄운 동안은 화살표를 미룬다.
        private void UpdateTask()
        {
            if (!task.Tick()) return;
            if (task.Finished)
            {
                Begin(stage + 1);
                return;
            }
            if (stage == Stage.Fry && fry.Finished && !coolNoticed)
            {
                coolNoticed = true;
                ShowNotice(fry.FilledTray, "tutorial.warm.notice", heatNoticeHeight);
                ShowHeat(fry.FilledTray.GetComponent<Item>());
            }
            if (stage == Stage.Deliver && deliver.OnPickup && !pickupNoticed)
            {
                pickupNoticed = true;
                ShowNotice(deliver.Pickup, "tutorial.deliver.notice", pickupNoticeHeight, "tutorial.deliver.warmNotice", pickupNoticeSeconds);
            }
            // 쓰레기를 들고 있는 동안은 다음 할 일 대신 쓰레기통을 가리킨다. 들고 있던 것이 사라졌으면 버린 것이라 더 가리키지 않는다.
            if (!ReferenceEquals(heldTrash, null) && heldTrash == null) trashDone = true;
            heldTrash = !trashDone && interactor.HeldWhole is Item held && held.Data != null && held.Data.IsTrash ? held : null;
            var trash = heldTrash != null;
            var mark = trash ? trashBin : task.MarkTarget;
            var text = trash ? Loc.Get("tutorial.trash") : task.MarkText;
            var fetch = trash ? null : task.Fetch;
            if (!notice.IsShowing && (mark != taskMark || text != taskText))
            {
                taskMark = mark;
                taskText = text;
                if (taskMark != null) marker.Show(taskMark, taskText, trash ? trashHeight : task.MarkHeight);
                else marker.Hide();
            }
            if (!notice.IsShowing && fetch != taskFetch)
            {
                outline.Clear();
                taskFetch = fetch;
                if (taskFetch != null) outline.Add(taskFetch, task.PulseFetch);
            }
            var state = task.ToBuy != null ? task.ToBuy.GetHashCode() : 1;
            foreach (var goal in task.Goals) state = System.HashCode.Combine(state, goal.Have);
            if (state == taskState) return;
            taskState = state;
            ShowRows();
        }

        // 단계 도중의 알림. 떠 있는 동안 화살표와 외곽선을 지운다.
        private void ShowNotice(Transform target, string key, float height, string thenKey = null, float seconds = 0f)
        {
            notice.Show(target, Loc.Get(key), height, thenKey != null ? Loc.Get(thenKey) : null, seconds);
            marker.Hide();
            outline.Clear();
            taskMark = null;
            taskFetch = null;
        }

        // 조준하지 않아도 food의 설명 패널을 띄우고 온도계에 깜빡이는 테두리와 화살표를 붙인다. null이면 평소대로 돌린다.
        private void ShowHeat(Item food)
        {
            infoPanel.Forced = food;
            if (food != null && thermoFrame == null) thermoFrame = ShopWindow.AddFrame(highlightTemplate, infoPanel.Thermometer);
            if (thermoFrame != null) thermoFrame.SetActive(food != null);
            thermoArrow.gameObject.SetActive(food != null);
        }

        private int Bought(ShopItemData item) => bought.TryGetValue(item, out var n) ? n : 0;

        // 할 일 줄 하나. 개수가 차면 체크하고 개수 색을 바꾼다.
        // showCount가 꺼져 있으면 0/1 없이 할 일만 적는다. 워머 놓기, 기름 붓기처럼 개수와 상관없는 일이다.
        public TutorialPanelView.Row GoalRow(string label, int have, int count, bool showCount = true, bool key = false)
        {
            var done = have >= count;
            if (!showCount) return new TutorialPanelView.Row { Text = label, Done = done, Key = key };
            var color = "#" + ColorUtility.ToHtmlStringRGB(done ? doneCountColor : pendingCountColor);
            return new TutorialPanelView.Row { Text = Loc.Get("tutorial.goal", label, have, count, color), Done = done };
        }

        // 지금 단계의 할 일 줄을 다시 그리고, 아직 다 사지 않은 상품을 PC에서 강조한다.
        private void ShowRows()
        {
            var rows = new List<TutorialPanelView.Row>();
            var left = new Dictionary<ShopItemData, int>();
            if (stage == Stage.Buy)
            {
                foreach (var goal in buyGoals)
                {
                    var have = Mathf.Min(Bought(goal.item), goal.count);
                    rows.Add(GoalRow(goal.item.DisplayName, have, goal.count));
                    if (have < goal.count) left[goal.item] = goal.count - have;
                }
            }
            else if (stage == Stage.Carry)
            {
                foreach (var goal in buyGoals)
                {
                    var boxes = parcels.FindAll(p => p.Item == goal.item);
                    rows.Add(GoalRow(goal.item.ComesBare ? goal.item.DisplayName : Loc.Get("box.title", goal.item.DisplayName), boxes.FindAll(p => p.Moved).Count, boxes.Count + delivery.PendingBoxes(goal.item)));
                }
                rows.Add(GoalRow(Loc.Get("tutorial.carry.row.warmer"), warmerSet ? 1 : 0, 1, false));
            }
            else if (task != null)
            {
                foreach (var goal in task.Goals) rows.Add(GoalRow(goal.Label, goal.Have, goal.Count, goal.Count > 1, goal.Key));
                if (task.ToBuy != null) left[task.ToBuy] = 1;
            }
            hudPanel.SetRows(rows);
            // 줄은 본 뒤에 붙으므로 건너뛰기 글을 다시 맨 아래로 보내고, 키 배경을 그 바로 앞에 둔다.
            if (keyBackground != null) keyBackground.SetAsLastSibling();
            skipText.transform.SetAsLastSibling();
            desktopPanel.SetRows(rows);
            desktop.SetHighlights(left);
        }
    }
}
