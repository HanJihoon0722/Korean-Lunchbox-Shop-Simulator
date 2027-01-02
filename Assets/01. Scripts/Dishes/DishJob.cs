// 설거지 알바의 진행. 할머니에게 말을 걸면 폐주방으로 옮기고, 접시를 꺼내 마우스로 닦아 반납구에 넣을 때마다 돈을 주고, 문으로 나가면 떠난 자리로 되돌린다
using System.Collections;
using System.Collections.Generic;
using Dosirak.Audio;
using Dosirak.Data;
using Dosirak.Orders;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Dosirak.Dishes
{
    public class DishJob : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private Camera cam;
        [SerializeField] private Settlement settlement;
        [SerializeField] private BusinessDay day;
        [SerializeField] private Wallet wallet;
        [SerializeField] private MoneyFloat moneyFloat;
        [Tooltip("깨끗한 접시 하나를 반납하고 받는 돈(원).")]
        [SerializeField] private int wage = 1000;

        [Header("할머니와 대화")]
        [Tooltip("아래에 대화 창을 띄우는 통화 화면.")]
        [SerializeField] private CallScreen talk;
        [Tooltip("말을 걸면 고개를 들어 쳐다보는 할머니.")]
        [SerializeField] private TalkLook boss;
        [Tooltip("말하는 동안의 시야각(도)과 다가가는 시간(초). 좁을수록 크게 보인다.")]
        [SerializeField] private float talkFov = 42f;
        [SerializeField] private float talkSeconds = 0.5f;
        [Tooltip("문자열 표에 있는 대화 벌 수. 키 뒤에 1부터 번호가 붙는다(dish.question1).")]
        [SerializeField] private int talkSets = 3;

        [Header("방")]
        [Tooltip("폐주방에서 서는 자리. 앞 방향을 바라본다.")]
        [SerializeField] private Transform entrance;
        [Tooltip("알바를 하는 동안에만 켜 두는 것(방의 빛, 소리).")]
        [SerializeField] private GameObject[] onlyWorking;
        [Tooltip("화면이 완전히 검은 시간(초).")]
        [SerializeField] private float blackSeconds = 0.6f;

        [Header("접시")]
        [SerializeField] private Dish dishPrefab;
        [Tooltip("접시가 들어 있다가 나오는 자리와, 꺼낼 수 있게 멈추는 자리.")]
        [SerializeField] private Transform feedFrom;
        [SerializeField] private Transform feedTo;
        [SerializeField] private float feedSeconds = 0.55f;
        [Tooltip("반납구 앞과 속.")]
        [SerializeField] private Transform returnFrom;
        [SerializeField] private Transform returnTo;
        [Tooltip("손에서 반납구 앞까지, 반납구 앞에서 속까지 가는 시간(초).")]
        [SerializeField] private Vector2 returnSeconds = new Vector2(0.22f, 0.16f);
        [Tooltip("반납구의 등. 받으면 초록, 더러운 접시면 빨강으로 켜진다.")]
        [SerializeField] private Renderer returnLamp;
        [ColorUsage(false, true)] [SerializeField] private Color okColor = new Color(0.3f, 2.4f, 0.5f);
        [ColorUsage(false, true)] [SerializeField] private Color noColor = new Color(3f, 0.25f, 0.15f);
        [SerializeField] private float lampSeconds = 0.7f;
        [Tooltip("접시를 드는 자리(HoldPoint)와, 거기서 본 접시의 자리와 기울기.")]
        [SerializeField] private Transform holdPoint;
        [SerializeField] private Vector3 holdPosition = new Vector3(-0.02f, 0.02f, 0f);
        [SerializeField] private Vector3 holdAngles = new Vector3(-62f, 0f, 0f);

        [Header("닦기")]
        [Tooltip("닦을 때 접시가 화면 높이에서 차지하는 비율과 옮겨 가는 시간(초).")]
        [SerializeField, Range(0.3f, 1f)] private float washSize = 0.74f;
        [SerializeField] private float washDistance = 0.34f;
        [SerializeField] private float moveSeconds = 0.35f;
        [SerializeField] private Transform spongePrefab;
        [Tooltip("스펀지가 닦는 반지름(m)과, 1m 문지를 때 옅어지는 정도.")]
        [SerializeField] private float spongeSize = 0.03f;
        [SerializeField] private float wipeRate = 3f;
        [Tooltip("이만큼 닦으면 나머지는 저절로 사라진다.")]
        [SerializeField, Range(0.5f, 1f)] private float enough = 0.95f;
        [SerializeField] private ParticleSystem foamPrefab;
        [Tooltip("남은 때가 사라지고 빛줄기가 지나가는 시간, 그 뒤 접시를 바라보는 시간(초).")]
        [SerializeField] private float shineSeconds = 0.38f;
        [SerializeField] private float admireSeconds = 0.35f;

        [Header("깨짐")]
        [Tooltip("접시가 닦다가 깨질 확률. 첫 접시는 깨지지 않고 두 번째 접시는 반드시 깨진다.")]
        [SerializeField, Range(0f, 1f)] private float breakChance = 0.05f;
        [Tooltip("깨질 접시가 깨지는 때(닦은 비율, 최소와 최대).")]
        [SerializeField] private Vector2 breakRange = new Vector2(0.35f, 0.7f);
        [SerializeField] private DishShards shardsPrefab;
        [Tooltip("조각이 떨어지는 것을 보는 시간과, 그 뒤 발소리가 나기까지(초).")]
        [SerializeField] private float breakSeconds = 1.1f;
        [SerializeField] private float scoldDelay = 0.9f;
        [SerializeField] private KitchenMood mood;

        [Header("화면")]
        [SerializeField] private GameObject washRoot;
        [SerializeField] private Button closeButton;

        [Header("소리")]
        [SerializeField] private SoundLoop scrubLoop;
        [SerializeField] private SoundData takeSound;
        [SerializeField] private SoundData feedSound;
        [SerializeField] private SoundData cleanSound;
        [SerializeField] private SoundData breakSound;
        [SerializeField] private SoundData suckSound;
        [SerializeField] private SoundData rejectSound;
        [SerializeField] private SoundData doorSound;

        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        private InputAction closeMenu;
        // 반드시 깨지는 접시의 차례.
        private const int SureBreak = 2;

        private InputAction point;
        private MaterialPropertyBlock lampBlock;
        private Dish waiting;
        private Dish held;
        private Pose left;
        private Coroutine lamp;
        private int lastSet;
        private bool washing;
        private bool closing;
        // 공급기에서 접시가 나오는 중이거나 반납구로 들어가는 중.
        private bool moving;

        // 폐주방에 있는 동안 참이다.
        public bool Working { get; private set; }
        // 화면이 바뀌거나 접시를 닦는 중이라 다른 것을 쓸 수 없는지.
        public bool Busy { get; private set; }
        // 접시를 깨서 누가 문을 두들기러 온 동안 참이다. 문으로 나갈 수 없다.
        public bool Scolding { get; private set; }
        // 지금까지 닦기 시작한 접시 수. 저장한다.
        public int DishesStarted { get; private set; }
        public Transform Entrance => entrance;

        public void Restore(int dishesStarted) => DishesStarted = dishesStarted;

        private void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            closeMenu = map.FindAction("CloseMenu", true);
            // 마우스 위치는 통화 화면과 같은 액션을 쓰되, 묶음은 그대로 두고 닦는 동안 이것만 켠다.
            point = actions.FindActionMap("Dialogue", true).FindAction("Point", true);
            closeButton.onClick.AddListener(() => closing = true);
            lampBlock = new MaterialPropertyBlock();
            washRoot.SetActive(false);
            foreach (var thing in onlyWorking) thing.SetActive(false);
        }

        private void OnEnable() => day.DayStarted += Forget;
        private void OnDisable() => day.DayStarted -= Forget;

        public bool CanUse(DishSpot.Kind kind)
        {
            if (Busy) return false;
            return kind switch
            {
                DishSpot.Kind.Boss => !Working && !settlement.Busy && interactor.HandsEmpty,
                DishSpot.Kind.Feeder => held == null && waiting != null && !moving,
                DishSpot.Kind.Sink => held != null && !held.Clean,
                _ => held != null && !moving,
            };
        }

        public void Use(DishSpot.Kind kind)
        {
            if (!CanUse(kind)) return;
            if (kind == DishSpot.Kind.Boss) Talk();
            else if (kind == DishSpot.Kind.Feeder) Take();
            else if (kind == DishSpot.Kind.Sink) StartCoroutine(Wash());
            else if (held.Clean) StartCoroutine(Return());
            else
            {
                rejectSound.Play(returnLamp.transform.position);
                Light(noColor);
            }
        }

        // 할머니 쪽으로 화면을 당기고 일하겠냐고 묻는다. 대화하는 동안 게임은 멈춘다.
        private void Talk()
        {
            Busy = true;
            var accept = false;
            var look = cam.transform.localRotation;
            var fov = cam.fieldOfView;
            // 묻고 답하는 말 한 벌(1부터). 바로 앞에 나온 벌은 빼고 고른다.
            var set = Random.Range(1, lastSet == 0 ? talkSets + 1 : talkSets);
            if (lastSet > 0 && set >= lastSet) set++;
            lastSet = set;
            var lines = new[]
            {
                new CallScreen.Line(true, Loc.Get("dish.question" + set)),
                new CallScreen.Line(new[] { Loc.Get("dish.yes" + set), Loc.Get("dish.no" + set) }, new IReadOnlyList<CallScreen.Line>[]
                {
                    new[] { new CallScreen.Line(true, Loc.Get("dish.yesReply" + set, Wallet.Format(wage)), () => accept = true) },
                    new[] { new CallScreen.Line(true, Loc.Get("dish.noReply" + set)) },
                }),
            };
            boss.Begin(cam.transform);
            talk.Open(null, lines, null, null, _ =>
            {
                boss.End();
                StartCoroutine(accept ? Begin(fov) : TurnBack(look, fov));
            }, onStage: true, nameKey: "dish.bossName");
            StartCoroutine(Turn(Quaternion.LookRotation(boss.Head.position - cam.transform.position), talkFov));
        }

        private IEnumerator Turn(Quaternion to, float fov)
        {
            var from = cam.transform.rotation;
            var wide = cam.fieldOfView;
            for (var t = 0f; ; t += Time.unscaledDeltaTime / talkSeconds)
            {
                var s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                cam.transform.rotation = Quaternion.Slerp(from, to, s);
                cam.fieldOfView = Mathf.Lerp(wide, fov, s);
                if (t >= 1f) yield break;
                yield return null;
            }
        }

        // 거절하면 보던 곳으로 시선을 되돌린 뒤 움직이게 한다.
        private IEnumerator TurnBack(Quaternion look, float fov)
        {
            controller.Frozen = true;
            yield return Turn(cam.transform.parent.rotation * look, fov);
            cam.transform.localRotation = look;
            controller.Frozen = false;
            Busy = false;
        }

        private IEnumerator Begin(float fov)
        {
            controller.Frozen = true;
            left = new Pose(controller.transform.position, controller.transform.rotation);
            yield return settlement.Fade(0f, 1f);
            Working = true;
            interactor.InteriorLocked = true;
            controller.Teleport(entrance.position, entrance.eulerAngles.y);
            cam.fieldOfView = fov;
            foreach (var thing in onlyWorking) thing.SetActive(true);
            AreaSound.Snap();
            yield return new WaitForSeconds(blackSeconds);
            StartCoroutine(Feed());
            yield return settlement.Fade(1f, 0f);
            controller.Frozen = false;
            Busy = false;
        }

        public void Quit()
        {
            if (Working && !Busy && !Scolding) StartCoroutine(Leave());
        }

        private IEnumerator Leave()
        {
            Busy = true;
            controller.Frozen = true;
            doorSound.Play(cam.transform.position);
            yield return settlement.Fade(0f, 1f);
            // 컨트롤러가 바닥에서 떠 있는 높이는 Teleport가 다시 더한다.
            controller.Teleport(left.position - Vector3.up * controller.GetComponent<CharacterController>().skinWidth, left.rotation.eulerAngles.y);
            Clear();
            AreaSound.Snap();
            yield return settlement.Fade(1f, 0f);
            controller.Frozen = false;
            Busy = false;
        }

        // 튜토리얼 건너뛰기처럼 폐주방에서 바로 다음 날이 되면 자리는 정산이 옮긴다.
        private void Forget()
        {
            if (!Working) return;
            StopAllCoroutines();
            if (washing) EndWash();
            Clear();
            moving = false;
            Busy = false;
            Scolding = false;
        }

        private void Clear()
        {
            Working = false;
            interactor.InteriorLocked = false;
            if (held != null) Destroy(held.gameObject);
            if (waiting != null) Destroy(waiting.gameObject);
            held = waiting = null;
            foreach (var thing in onlyWorking) thing.SetActive(false);
        }

        private IEnumerator Feed()
        {
            moving = true;
            waiting = Instantiate(dishPrefab, feedFrom.position, feedFrom.rotation * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            feedSound.Play(feedTo.position);
            yield return Glide(waiting.transform, null, new Pose(feedTo.position, waiting.transform.rotation), feedSeconds);
            moving = false;
        }

        private void Take()
        {
            held = waiting;
            waiting = null;
            takeSound.Play(held.transform.position);
            held.transform.SetParent(holdPoint, true);
            StartCoroutine(Glide(held.transform, holdPoint, HoldPose, 0.18f));
        }

        private Pose HoldPose => new Pose(holdPosition, Quaternion.Euler(holdAngles));

        private IEnumerator Return()
        {
            moving = true;
            var dish = held;
            held = null;
            dish.transform.SetParent(transform, true);
            yield return Glide(dish.transform, null, new Pose(returnFrom.position, returnFrom.rotation), returnSeconds.x);
            suckSound.Play(returnFrom.position);
            yield return Glide(dish.transform, null, new Pose(returnTo.position, returnTo.rotation), returnSeconds.y);
            Destroy(dish.gameObject);
            Light(okColor);
            wallet.Earn(wage);
            moneyFloat.Show(wage);
            yield return Feed();
        }

        // 접시를 눈앞에 크게 두고 마우스 자리의 스펀지로 문지른다. 클릭은 쓰지 않는다.
        private IEnumerator Wash()
        {
            Busy = washing = true;
            closing = false;
            controller.MenuOpen = true;
            point.Enable();
            var dish = held;
            if (dish.BreakAt <= 0f)
            {
                DishesStarted++;
                var breaks = DishesStarted == SureBreak || (DishesStarted > SureBreak && Random.value < breakChance);
                dish.BreakAt = breaks ? Random.Range(breakRange.x, breakRange.y) : 2f;
            }
            var eye = cam.transform;
            dish.transform.SetParent(holdPoint, true);
            // 접시 지름이 화면 높이의 washSize만큼 보이게 크기를 맞춘다. 접시의 위가 카메라를 본다.
            var scale = washSize * washDistance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / dish.Radius;
            var place = new Pose(eye.position + eye.forward * washDistance, Quaternion.LookRotation(eye.up, -eye.forward));
            var near = new Pose(holdPoint.InverseTransformPoint(place.position), Quaternion.Inverse(holdPoint.rotation) * place.rotation);
            yield return Glide(dish.transform, holdPoint, near, moveSeconds, scale);
            washRoot.SetActive(true);
            var sponge = Instantiate(spongePrefab, holdPoint);
            sponge.localScale = Vector3.one * scale;
            var foam = Instantiate(foamPrefab, holdPoint);
            var emission = foam.emission;
            Vector2? before = null;
            while (!closing && dish.Cleaned < enough && dish.Cleaned < dish.BreakAt)
            {
                if (closeMenu.WasPressedThisFrame()) break;
                var mouse = point.ReadValue<Vector2>();
                // 닫기 버튼 위에서는 스펀지 대신 커서를 보인다.
                var onButton = RectTransformUtility.RectangleContainsScreenPoint((RectTransform)closeButton.transform, mouse);
                Cursor.visible = onButton;
                sponge.gameObject.SetActive(!onButton);
                var ray = cam.ScreenPointToRay(mouse);
                new Plane(dish.transform.up, dish.transform.position).Raycast(ray, out var far);
                var hit = ray.GetPoint(far);
                var local = dish.transform.InverseTransformPoint(hit);
                var at = new Vector2(local.x, local.z);
                var over = !onButton && at.magnitude < dish.Radius + spongeSize;
                var step = before.HasValue && over ? (at - before.Value).magnitude : 0f;
                if (step > 0f) dish.Wipe(before.Value, at, spongeSize, wipeRate);
                sponge.position = hit + dish.transform.up * (0.012f * scale);
                sponge.rotation = dish.transform.rotation;
                foam.transform.position = hit + dish.transform.up * 0.01f;
                var speed = step / Mathf.Max(Time.deltaTime, 0.001f);
                emission.rateOverTimeMultiplier = Mathf.Clamp(speed * 60f, 0f, 40f);
                scrubLoop.Amount = Mathf.Clamp01(speed * 2.5f);
                before = at;
                yield return null;
            }
            scrubLoop.Amount = 0f;
            emission.rateOverTimeMultiplier = 0f;
            Destroy(sponge.gameObject);
            Destroy(foam.gameObject, 1f);
            closeButton.gameObject.SetActive(false);
            if (dish.Cleaned >= dish.BreakAt)
            {
                yield return Break(dish);
                yield break;
            }
            if (dish.Cleaned >= enough) yield return Sparkle(dish);
            EndWash();
            yield return Glide(dish.transform, holdPoint, HoldPose, moveSeconds, 1f);
            Busy = false;
        }

        // 접시가 조각나 떨어지고, 누가 문을 두들기러 왔다 간 뒤에 다음 접시가 나온다.
        private IEnumerator Break(Dish dish)
        {
            breakSound.Play(cam.transform.position);
            var shards = Instantiate(shardsPrefab, dish.transform.position, dish.transform.rotation, holdPoint);
            shards.transform.localScale = dish.transform.localScale;
            shards.Burst(dish.Look);
            dish.Hide();
            yield return new WaitForSeconds(breakSeconds);
            Destroy(shards.gameObject);
            Destroy(dish.gameObject);
            held = null;
            EndWash();
            Busy = false;
            Scolding = true;
            yield return new WaitForSeconds(scoldDelay);
            yield return mood.Scold(DishesStarted == SureBreak ? Nag() : null);
            Scolding = false;
            yield return Feed();
        }

        // 처음 깼을 때만 문밖의 사람이 할머니였음을 알 수 있게 한마디 한다. 말하는 동안 게임은 멈춘다.
        private IEnumerator Nag()
        {
            var done = false;
            talk.Open(null, new[] { new CallScreen.Line(true, Loc.Get("dish.nag1")), new CallScreen.Line(true, Loc.Get("dish.nag2")) }, null, null, _ => done = true, onStage: true, nameKey: "dish.bossName");
            while (!done) yield return null;
        }

        // 남은 때가 싹 사라지며 흰 빛줄기가 오른쪽 위에서 왼쪽 아래로 지나간다.
        private IEnumerator Sparkle(Dish dish)
        {
            cleanSound.Play(cam.transform.position);
            for (var t = 0f; t < shineSeconds + admireSeconds; t += Time.deltaTime)
            {
                var k = Mathf.Clamp01(t / shineSeconds);
                dish.Finish(1f - k);
                dish.Shine(Mathf.Lerp(1.25f, -1.25f, k));
                yield return null;
            }
            dish.Finish(0f);
            dish.Shine(2f);
        }

        private void EndWash()
        {
            washing = false;
            point.Disable();
            scrubLoop.Amount = 0f;
            closeButton.gameObject.SetActive(true);
            washRoot.SetActive(false);
            controller.MenuOpen = false;
        }

        // 부모(space)에서 본 to로 부드럽게 옮긴다. space가 없으면 월드 자리다.
        private static IEnumerator Glide(Transform thing, Transform space, Pose to, float seconds, float scale = 1f)
        {
            var from = space != null ? new Pose(thing.localPosition, thing.localRotation) : new Pose(thing.position, thing.rotation);
            var size = thing.localScale.x;
            for (var t = 0f; ; t += Time.deltaTime / seconds)
            {
                if (thing == null) yield break;
                var s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                var position = Vector3.Lerp(from.position, to.position, s);
                var rotation = Quaternion.Slerp(from.rotation, to.rotation, s);
                if (space != null) thing.SetLocalPositionAndRotation(position, rotation);
                else thing.SetPositionAndRotation(position, rotation);
                thing.localScale = Vector3.one * Mathf.Lerp(size, scale, s);
                if (t >= 1f) yield break;
                yield return null;
            }
        }

        private void Light(Color color)
        {
            if (lamp != null) StopCoroutine(lamp);
            lamp = StartCoroutine(Blink(color));
        }

        private IEnumerator Blink(Color color)
        {
            lampBlock.SetColor(EmissionId, color);
            returnLamp.SetPropertyBlock(lampBlock);
            yield return new WaitForSeconds(lampSeconds);
            returnLamp.SetPropertyBlock(null);
        }
    }
}
