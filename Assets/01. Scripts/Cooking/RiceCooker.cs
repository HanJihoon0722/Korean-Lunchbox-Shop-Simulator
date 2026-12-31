// 밥솥. 뚜껑을 왼쪽 클릭으로 열고 닫고, 뚜껑이 열려 있으면 내솥을 받아 끼우고, 몸체를 누르거나 E로 밥을 짓는다. 짓는 동안 앞면 표시등이 켜진다. 양옆 거치대에 주걱을 꽂아 두고 맨손으로 몸체를 누르면 든다
using System;
using System.Collections;
using Dosirak.Audio;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine.Localization;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class RiceCooker : MonoBehaviour, IMachineInput, IInteractable, IInfoSource
    {
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.riceCooker");
        [Tooltip("뚜껑. 원점이 경첩이다.")]
        [SerializeField] private Transform lid;
        [SerializeField] private Collider lidCollider;
        [Tooltip("뚜껑이 열리는 각도(도). 경첩 로컬 X축으로 돈다. 음수면 앞쪽이 들린다.")]
        [SerializeField] private float lidOpenAngle = -95f;
        [Tooltip("뚜껑이 다 열리거나 닫히는 데 걸리는 시간(초).")]
        [SerializeField] private float lidSeconds = 0.35f;
        [Tooltip("내솥이 놓이는 자리. 내솥 바닥 가운데가 이 점에 온다.")]
        [SerializeField] private Transform socket;
        [SerializeField] private Item startingPot;
        [Tooltip("손에 들고 있어도 밥 짓기 패널을 누를 수 있는 것(주걱). 뚜껑은 무엇을 들고 있든 열고 닫는다.")]
        [SerializeField] private ItemData[] lidTools;
        [Tooltip("밥 짓는 데 걸리는 시간(초).")]
        [SerializeField] private float cookSeconds = 12f;
        [Header("소리")]
        [SerializeField] private SoundData lidOpenSound;
        [SerializeField] private SoundData lidCloseSound;
        [Tooltip("닫는 소리를 뚜껑이 다 닫히기 이만큼(초) 전에 튼다. 소리 파일에서 부딪히는 순간까지의 시간에 맞춘다.")]
        [SerializeField] private float closeSoundLead = 0.05f;
        [SerializeField] private SoundData startSound;
        [SerializeField] private SoundData doneSound;
        [Tooltip("밥이 다 됐을 때 알림음을 울리는 횟수와, 한 번 울리고 다음에 울리기까지의 시간(초).")]
        [SerializeField] private int doneRings = 3;
        [SerializeField] private float doneInterval = 1.3f;
        [Tooltip("밥을 짓는 동안 이어지는 끓는 소리.")]
        [SerializeField] private SoundLoop cookLoop;
        [Header("표시등. 밥을 짓는 동안 켜진다")]
        [SerializeField] private MeshRenderer lampRenderer;
        [SerializeField] private int lampMaterialIndex = 3;
        [SerializeField] private Color lampOnBase = new Color(0.9f, 0.04f, 0.03f);
        [Tooltip("켜졌을 때 스스로 내는 빛(HDR). 꺼지면 원래 재질 색(어두운 빨강)이다.")]
        [ColorUsage(false, true)]
        [SerializeField] private Color lampOnGlow = new Color(1.6f, 0.04f, 0.02f);

        [Header("주걱 거치대")]
        [Tooltip("밥솥 양옆의 주걱 거치대.")]
        [SerializeField] private PaddleHolder[] paddleHolders;

        private Quaternion lidClosed;
        // 0이면 닫힘, 1이면 열림.
        private float lidTimer;
        private Item pot;
        // 0보다 크면 밥 짓는 중이고, 남은 시간(초)이다.
        private float cookLeft;
        private Material lamp;
        private Color lampOffBase;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        public bool LidOpen { get; private set; }
        public bool Cooking => cookLeft > 0f;
        public string LidLabel => LidOpen ? Loc.Get("lid.close") : Loc.Get("lid.open");
        // 뚜껑이 열려 있을 때만 안의 내솥에 쌀을 넣는다.
        public RicePot Pot => LidOpen && pot != null ? pot.GetComponent<RicePot>() : null;

        public bool IsLid(Collider c) => c == lidCollider;

        // 맨손이나 주걱을 든 채로 패널을 누른다.
        public bool CanUseWith(Item held) => held == null || (lidTools != null && Array.IndexOf(lidTools, held.Data) >= 0);

        // 거치대에 꽂힌 주걱. 맨손으로 몸체를 누르면 이것을 든다. 없으면 null.
        public Item DockedPaddle
        {
            get
            {
                foreach (var holder in paddleHolders)
                    if (holder.Paddle != null) return holder.Paddle;
                return null;
            }
        }

        // 든 주걱을 꽂을 빈 거치대. 둘 다 비었으면 손에서 가까운 쪽이다.
        private PaddleHolder FreeHolder(Item paddle)
        {
            PaddleHolder best = null;
            var bestDistance = float.MaxValue;
            foreach (var holder in paddleHolders)
            {
                if (!holder.CanReceive(paddle)) continue;
                var distance = (holder.transform.position - paddle.transform.position).sqrMagnitude;
                if (distance >= bestDistance) continue;
                best = holder;
                bestDistance = distance;
            }
            return best;
        }

        // 짓는 동안은 뚜껑이 열리지 않는다.
        public bool CanToggleLid => !Cooking;

        // 물을 받은 내솥이 끼워져 있고 뚜껑이 닫혀 있어야 짓는다.
        public bool CanCook => !Cooking && !LidOpen && pot != null && pot.GetComponent<RicePot>().ReadyToCook;

        // E. 왼쪽 클릭과 달리 내려놓기와 겹치지 않아 무엇을 들고 있든 된다.
        public string UseLabel => CanCook ? Loc.Get("hint.cookRice") : "";

        public void Use() => StartCook();

        public void StartCook()
        {
            cookLeft = cookSeconds;
            RefreshLamp();
            if (startSound != null) startSound.Play(transform.position);
        }

        // 남은 밥 짓는 시간(초). 저장할 때 읽고, 이어할 때 되돌린다.
        public float CookLeft => cookLeft;

        public void RestoreCook(float seconds)
        {
            cookLeft = seconds;
            RefreshLamp();
        }

        private void RefreshLamp()
        {
            if (lamp == null) return;
            lamp.SetColor(BaseColor, Cooking ? lampOnBase : lampOffBase);
            lamp.SetColor(EmissionColor, Cooking ? lampOnGlow : Color.black);
        }

        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get(nameText);
            var rice = pot != null ? pot.GetComponent<RicePot>() : null;
            // 짓는 동안은 0%에서 올라가는 진행률, 다 지으면 보온 중.
            if (Cooking) sheet.Note = Loc.Get("rice.cooking", Mathf.FloorToInt((1f - cookLeft / cookSeconds) * 100f));
            else if (rice != null && rice.Cooked) sheet.Note = Loc.Get("rice.keepWarm");
            else if (rice != null) rice.Describe(sheet);
        }

        private IEnumerator RingDone()
        {
            for (var i = 0; i < doneRings; i++)
            {
                doneSound.Play(transform.position);
                yield return new WaitForSeconds(doneInterval);
            }
        }

        public void ToggleLid()
        {
            LidOpen = !LidOpen;
            if (LidOpen && lidOpenSound != null) lidOpenSound.Play(transform.position);
            if (LidOpen && pot != null) pot.GetComponent<RicePot>().Puff();
        }

        private void Awake()
        {
            lidClosed = lid.localRotation;
            if (lampRenderer == null) return;
            var materials = lampRenderer.sharedMaterials;
            lamp = new Material(materials[lampMaterialIndex]) { name = materials[lampMaterialIndex].name + " (밥 짓기)" };
            lamp.EnableKeyword("_EMISSION");
            lampOffBase = lamp.GetColor(BaseColor);
            materials[lampMaterialIndex] = lamp;
            lampRenderer.sharedMaterials = materials;
            RefreshLamp();
        }

        private void OnDestroy()
        {
            if (lamp != null) Destroy(lamp);
        }

        // Item.Awake가 끝난 뒤에 넣어야 해서 Start에서 처리한다.
        private void Start()
        {
            if (startingPot != null) Receive(startingPot);
        }

        private void Update()
        {
            if (pot != null && pot.transform.parent != socket)
            {
                pot.GetComponent<RicePot>().Covered = false;
                pot = null;
            }
            // 뚜껑이 닫혀 있으면 안의 내솥을 집지 못하고, 김도 갇힌다.
            if (pot != null)
            {
                pot.SetHittable(LidOpen);
                pot.GetComponent<RicePot>().Covered = !LidOpen;
            }
            if (cookLoop != null) cookLoop.Amount = Cooking ? 1f : 0f;
            if (Cooking)
            {
                cookLeft -= Time.deltaTime;
                if (cookLeft <= 0f)
                {
                    cookLeft = 0f;
                    RefreshLamp();
                    if (doneSound != null) StartCoroutine(RingDone());
                    if (pot != null) pot.GetComponent<RicePot>().Cook();
                }
            }
            var target = LidOpen ? 1f : 0f;
            if (Mathf.Approximately(lidTimer, target)) return;
            var step = lidSeconds > 0f ? Time.deltaTime / lidSeconds : 1f;
            var before = lidTimer * lidSeconds;
            lidTimer = Mathf.MoveTowards(lidTimer, target, step);
            if (!LidOpen && before > closeSoundLead && lidTimer * lidSeconds <= closeSoundLead && lidCloseSound != null) lidCloseSound.Play(transform.position);
            lid.localRotation = lidClosed * Quaternion.Euler(lidOpenAngle * Mathf.SmoothStep(0f, 1f, lidTimer), 0f, 0f);
        }

        // 방금 꺼낸 자기 내솥은 Update 전이라도 다시 받는다. 빈 주걱은 거치대로 보낸다.
        public bool CanReceive(Item item) =>
            item.TryGetComponent<RicePot>(out _)
                ? LidOpen && (pot == null || (pot == item && item.transform.parent != socket))
                : FreeHolder(item) != null;

        public void Receive(Item item)
        {
            if (FreeHolder(item) is PaddleHolder holder)
            {
                holder.Receive(item);
                return;
            }
            pot = item;
            item.PutInto(socket, Vector3.zero, LidOpen);
        }

        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            if (FreeHolder(item) is PaddleHolder holder) return holder.TryGetPreviewPose(item, out pose);
            pose = new Pose(socket.position, socket.rotation);
            return true;
        }

        // 내솥은 직접 집으므로 꺼내기는 없다.
        public bool CanUnload => false;

        public Item Docked => pot != null && pot.transform.parent == socket ? pot : null;

        public Item Unload() => null;
    }
}
