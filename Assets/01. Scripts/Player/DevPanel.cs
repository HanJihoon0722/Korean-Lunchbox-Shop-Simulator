// 에디터와 개발 빌드에서 ~로 여닫는 개발자 패널. 게임 언어를 바꾸고, 포장 손님과 배달 주문, 단체 전화를 바로 들이고, 스토리 단체를 다 싣고 배달할 건물로 바로 보내고, 하루를 모두 성공한 것으로 치고 넘기고, 튜토리얼 단계를 스킵하고, 게임 전체 속도(배속)를 바꾼다
using Dosirak.Cooking;
using Dosirak.Orders;
using Dosirak.Tutorial;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;

namespace Dosirak.Player
{
    public class DevPanel : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [Tooltip("IMGUI는 TMP 에셋을 쓸 수 없어 배민 주아체 TTF를 직접 받는다.")]
        [SerializeField] private Font font;
        [SerializeField] private int fontSize = 20;
        [Tooltip("이 화면 높이(1080p) 기준 크기로 그리고, 화면 높이에 맞춰 늘리거나 줄인다.")]
        [SerializeField] private float referenceHeight = 1080f;
        [SerializeField] private Rect area = new Rect(20f, 20f, 320f, 630f);
        [Tooltip("일반 손님 입장 버튼이 손님을 만드는 스포너.")]
        [SerializeField] private CustomerSpawner spawner;
        [Tooltip("배달 손님 입장 버튼이 주문을 띄우는 포스기.")]
        [SerializeField] private PosTerminal pos;
        [Tooltip("단체 전화 버튼이 울릴 전화기. 비우면(메인 씬) 버튼이 없다.")]
        [SerializeField] private GroupPhone phone;
        [Header("스토리 배달 스킵 (비우면 버튼이 없다)")]
        [SerializeField] private StoryGroup story;
        [SerializeField] private ShopVan van;
        [Tooltip("건물에 들고 갈 봉투.")]
        [SerializeField] private TakeoutBag bagPrefab;
        [Header("하루 스킵 (비우면 버튼이 없다)")]
        [SerializeField] private DaySkip daySkip;
        [Header("튜토리얼")]
        [Tooltip("단계 스킵 버튼이 넘길 튜토리얼. 비우면(메인 씬) 버튼이 없다.")]
        [SerializeField] private TutorialGuide tutorial;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private FixtureCarrier carrier;
        [Tooltip("배속 버튼 값. Time.timeScale에 그대로 넣어 시계, 조리, 손님, 물리까지 모두 빨라진다.")]
        [SerializeField] private float[] speeds = { 1f, 2f, 3f, 4f, 5f };

        // 언어 코드와 패널에 보일 이름. 개발자 도구라 번역하지 않고 한국어로 고정한다(배민 주아체에 중국어, 일본어 글자가 없다).
        private static readonly string[] Codes = { "ko", "en", "zh-Hans", "ja" };
        private static readonly string[] Labels = { "한국어", "영어", "중국어", "일본어" };

        private InputAction toggle;
        private InputAction closeMenu;
        private bool open;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            toggle = map.FindAction("DevPanel", true);
            closeMenu = map.FindAction("CloseMenu", true);
            // 출시 빌드에서는 열리지 않는다. 에디터는 늘 개발 빌드로 친다.
            if (!Debug.isDebugBuild) enabled = false;
        }

        private void OnDisable()
        {
            if (open) SetOpen(false);
        }

        // 패널이 사라져도 배속이 남지 않게 되돌린다.
        private void OnDestroy() => Time.timeScale = 1f;

        private void Update()
        {
            if (open)
            {
                if (toggle.WasPressedThisFrame() || closeMenu.WasPressedThisFrame()) SetOpen(false);
            }
            // 구매 창처럼 다른 메뉴가 열려 있으면 열지 않는다. 닫을 때 그 메뉴의 커서 상태를 건드리지 않기 위해서다.
            else if (toggle.WasPressedThisFrame() && !controller.MenuOpen) SetOpen(true);
        }

        private void SetOpen(bool value)
        {
            open = value;
            controller.MenuOpen = value;
        }

        private void OnGUI()
        {
            if (!open) return;
            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label) { font = font, fontSize = fontSize };
                buttonStyle = new GUIStyle(GUI.skin.button) { font = font, fontSize = fontSize };
            }

            var scale = Screen.height / referenceHeight;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            GUILayout.BeginArea(area, GUI.skin.box);
            GUILayout.Label("개발자 패널 (~로 닫기)", labelStyle);
            GUILayout.Space(8f);
            GUILayout.Label("언어", labelStyle);
            var current = LocalizationSettings.SelectedLocale;
            for (var i = 0; i < Codes.Length; i++)
            {
                var selected = current != null && current.Identifier.Code == Codes[i];
                if (GUILayout.Button(selected ? $"{Labels[i]} (지금)" : Labels[i], buttonStyle) && !selected)
                    LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(Codes[i]);
            }
            GUILayout.Space(8f);
            GUILayout.Label("손님", labelStyle);
            if (GUILayout.Button("일반 손님 입장", buttonStyle) && spawner != null) spawner.SpawnNow();
            if (GUILayout.Button(pos != null && pos.Ringing ? "배달 손님 입장 (주문이 떠 있음)" : "배달 손님 입장", buttonStyle) && pos != null) pos.Ring();
            if (phone != null && GUILayout.Button(phone.Busy ? "단체 전화 울리기 (통화 중)" : "단체 전화 울리기", buttonStyle)) phone.Ring();
            if (phone != null && GUILayout.Button(phone.Busy ? "스토리 단체 전화 (통화 중)" : "스토리 단체 전화", buttonStyle)) phone.RingStory();
            if (story != null) DrawStorySkip();
            if (daySkip != null) DrawDaySkip();
            GUILayout.Space(8f);
            GUILayout.Label("배속", labelStyle);
            GUILayout.BeginHorizontal();
            foreach (var speed in speeds)
            {
                var selected = Mathf.Approximately(Time.timeScale, speed);
                if (GUILayout.Button(selected ? $"[{speed:0.#}x]" : $"{speed:0.#}x", buttonStyle)) Time.timeScale = speed;
            }
            GUILayout.EndHorizontal();
            if (tutorial != null && tutorial.Running) DrawTutorial();
            GUILayout.EndArea();
        }

        // 도시락을 만들어 싣지 않고 도착 장면부터 본다. 전화 중이거나 손에 든 것이 있으면 막는다.
        private void DrawStorySkip()
        {
            var ready = story.CanSkip && !phone.Busy;
            GUI.enabled = ready;
            if (GUILayout.Button(ready ? "스토리 배달 스킵 (다 싣고 출발)" : "스토리 배달 스킵 (지금은 안 됨)", buttonStyle))
            {
                SetOpen(false);
                var bag = Instantiate(bagPrefab);
                bag.Puff();
                story.SkipToVenue(van, bag.GetComponent<Item>());
            }
            GUI.enabled = true;
        }

        // 그날 주문을 모두 해낸 것으로 치고 다음 날로 넘어간다. 첫날은 튜토리얼을 끝까지 넘긴다.
        private void DrawDaySkip()
        {
            var ready = daySkip.Ready && !carrier.IsCarrying;
            GUI.enabled = ready;
            if (GUILayout.Button(ready ? $"{daySkip.Day}일차 스킵 (주문 모두 성공)" : "하루 스킵 (지금은 안 됨)", buttonStyle))
            {
                SetOpen(false);
                if (tutorial != null && tutorial.Running) tutorial.SkipThrough(TutorialGuide.LastStep);
                else daySkip.Skip();
            }
            GUI.enabled = true;
        }

        // 누른 단계까지 끝낸 상태로 만든다. 손에 든 것이 있으면 그 물건을 옮기다 꼬이므로 막는다.
        private void DrawTutorial()
        {
            var now = tutorial.CurrentStep;
            var handsFull = carrier.IsCarrying || interactor.HeldWhole != null || interactor.HeldPieces.Count > 0;
            GUILayout.Space(8f);
            GUILayout.Label(handsFull ? "튜토리얼 스킵 (손을 비워야 한다)" : $"튜토리얼 스킵 (지금 {now}단계)", labelStyle);
            const int perRow = 4;
            GUILayout.BeginHorizontal();
            for (var step = 0; step <= TutorialGuide.LastStep; step++)
            {
                if (step > 0 && step % perRow == 0)
                {
                    GUILayout.EndHorizontal();
                    GUILayout.BeginHorizontal();
                }
                GUI.enabled = step >= now && !handsFull;
                if (GUILayout.Button($"{step}단계", buttonStyle)) tutorial.SkipThrough(step);
            }
            GUI.enabled = true;
            GUILayout.EndHorizontal();
        }
    }
}
