// 거리에서(배달 기사는 세운 스쿠터에서) 카운터 줄 자리까지 걸어와 주문하고, 줄을 따라 앞으로 나오며, 봉투를 받거나 시간이 다 되면 걸어 나가는 손님
using System;
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Street;
using UnityEngine;

namespace Dosirak.Orders
{
    // 손님 한 명이 떠날 때의 결과.
    public enum ServeResult
    {
        // 주문한 메뉴가 모두 든 봉투를 받았다. 더 든 것은 상관없다.
        Success,
        // 주문은 다 받았지만 식은 메뉴가 있었다. 돈은 낸다.
        Cold,
        // 주문을 다 담지 않은 봉투를 받았다. 봉투는 가져가고 돈은 내지 않는다.
        Wrong,
        // 기다리는 시간이 다 되어 그냥 떠났다. 돈은 내지 않는다.
        TimedOut,
    }

    public class OrderCustomer : MonoBehaviour, IItemReceiver
    {
        private static readonly int MovingParam = Animator.StringToHash("Moving");
        private static readonly int WalkRateParam = Animator.StringToHash("WalkRate");

        // 순서가 뜻을 가진다. Waiting까지는 줄에 서 있거나 자리로 걸어가는 중이다.
        private enum Phase { Arriving, Turning, Waiting, Lingering, TurningAway, Leaving, Riding }

        private CustomerFlowData flow;
        private Animator animator;
        // 이 사람의 걸음새. 스쿠터를 타는 기사는 없다.
        private WalkStyle style;
        private Vector3 counterPosition;
        private Quaternion counterFacing;
        private Vector3 exitPosition;
        private Phase phase;
        private float speed;
        // 지금 걷는 곡선(2차 베지어). 시작, 휘는 쪽 조절점, 끝.
        private Vector3 pathStart, pathBend, pathEnd;
        private float pathT, pathLength;
        // 나갈 때 뒤돌기에서 돌아야 할 전체 각도. 걷기 시작 뒤에도 진행 방향을 볼 때까지 빠르게 돈다.
        private float turnAwayAngle;
        private bool quickTurn;
        // 다 받은 뒤 돌아서기까지 남은 시간.
        private float lingerLeft;
        // 상판에서 봉투를 집는 중인지와, 봉투를 든 손.
        private bool reaching;
        private BagHand hand;
        // 단체 손님이 건네받은 봉투들. 오른손부터 번갈아 든다.
        private readonly List<BagHand> groupHands = new List<BagHand>();
        // 봉투 앞으로 자리를 옮겼는지. 줄이 줄어도 그 자리에서 봉투를 집는다.
        private bool stepped;
        private TakeoutBag readyBag;
        // 다 된 봉투가 배달 칸에 놓여, 기사가 일찍 출발하기까지 남은 시간(초). 0보다 작으면 세지 않는다.
        private float earlyLeft = -1f;
        // 배달 기사의 스쿠터 길. 스쿠터가 없는 씬의 기사와 손님은 비어 있다.
        private RiderTrip trip;
        private Camera hiddenFrom;
        // 스쿠터에서 내려 걷기 시작했는지.
        private bool walkedIn;
        // 처음 줄 자리에 선 뒤부터 참. 그때부터 남은 시간이 흐른다.
        private bool counting;
        private readonly List<MenuData> order = new List<MenuData>();
        // 단체 주문에서 이미 건넨 메뉴와, 그중 식은 것이 있었는지.
        private readonly List<MenuData> handed = new List<MenuData>();
        private bool handedCold;

        public IReadOnlyList<MenuData> Order => order;
        // 그날 몇 번째 손님인지. 주문 내역 화면에 주문 번호로 보인다.
        public int Number { get; set; }
        public float WaitSeconds { get; private set; }
        public float TimeLeft { get; private set; }
        // 켜져 있으면 기다리는 시간이 흐르지 않는다. 튜토리얼 손님은 처음 만드는 사람을 끝까지 기다린다.
        public bool Patient { get; set; }
        // 처음 선 뒤부터 떠나기 전까지. 앞 자리로 걸어 나오는 중에도 참이다.
        public bool IsWaiting => counting && phase <= Phase.Waiting;
        // 줄 자리에 서서 카운터를 보고 있을 때만 참. 이때만 봉투를 집는다.
        public bool IsStanding => phase == Phase.Waiting;
        // 지금 서 있거나 걸어가는 줄 자리.
        public Transform Spot { get; private set; }
        public event Action OrderChanged;
        public event Action<OrderCustomer> Left;
        // 서 있는 줄.
        public CounterLane Lane { get; set; }
        // 배달 칸 상판에 놓인 이 기사의 봉투. 없으면 null이다. 줄이 매 프레임 알려 준다.
        public TakeoutBag ReadyBag
        {
            get => readyBag;
            set
            {
                readyBag = value;
                if (value == null) stepped = false;
            }
        }
        // 다 걸어 나갔을 때 사라지는 대신 부를 일. 행인이었던 손님은 가던 길로 돌아간다.
        public Action<OrderCustomer> WalkOn { get; set; }
        // 떠나기 시작하는 순간. 줄에서 빠진다.
        public event Action<OrderCustomer> Departing;
        // 주문을 다 받아 값을 낼 때 주문한 메뉴마다.
        public event Action<MenuData> Served;
        // 결과가 정해지는 순간(봉투를 받았거나 시간이 다 됐을 때) 한 번.
        public event Action<OrderCustomer, ServeResult> Finished;
        public ServeResult Result { get; private set; }
        // 포스기로 받은 배달 주문의 기사. Number는 영수증 번호다.
        public bool IsDelivery { get; private set; }
        // 배달 주문을 받은 앱. 주문 내역 칸 색에 쓴다.
        public DeliveryApp App { get; set; }
        // 수락한 뒤 가게에 나타나기까지 남은 시간. 그동안은 등장 자리에 숨어 있고 시간도 흐르지 않는다.
        public float DispatchLeft { get; private set; }
        // 켜져 있으면 배차 시간이 흐르지 않는다. 튜토리얼 기사는 봉투를 픽업대에 올려야 나타난다.
        public bool HoldDispatch { get; set; }
        public bool IsDispatching => DispatchLeft > 0f;
        // 수락한 배달 주문의 기사가 아직 배달 칸 자리에 서지 않았다(배차 중이거나 걸어오는 중). 주문 내역에 "배차 중"으로 보인다.
        public bool RiderOnTheWay => IsDelivery && !counting && phase <= Phase.Waiting;

        // 전화로 받은 단체 주문. 봉투를 상판에서 집어 가지 않고, 플레이어가 봉투를 들고 손님을 클릭해 하나씩 건넨다.
        public bool IsGroup { get; private set; }
        // 찾으러 오기로 한 시각(게임 분).
        public float PickupMinutes { get; private set; }
        // 단체 손님이 아직 카운터에 서지 않았다. 주문 내역에 찾으러 올 시각으로 보인다.
        public bool GroupOnTheWay => IsGroup && !counting && phase <= Phase.Waiting;
        // 주문이 아직 끝나지 않았다(오는 중이거나 기다리는 중).
        public bool IsOpen => phase <= Phase.Waiting;

        // 단체 손님으로 시작한다. DispatchNow를 부를 때까지 숨어 있다.
        public void BeginGroup(CustomerFlowData data, List<MenuData> menus, Transform exit, float pickupMinutes)
        {
            Begin(data, menus, exit);
            IsGroup = true;
            PickupMinutes = pickupMinutes;
            WaitSeconds = flow.GroupWaitSeconds;
            TimeLeft = WaitSeconds;
            DispatchLeft = Mathf.Epsilon;
            HoldDispatch = true;
            SetShown(false);
        }

        // 주문한 메뉴가 하나라도 든 봉투만 받는다. 배달 영수증을 붙인 봉투는 기사 것이라 받지 않는다.
        public bool CanReceive(Item item)
        {
            if (!IsGroup || !IsStanding || !item.TryGetComponent<TakeoutBag>(out var bag) || bag.Receipt != null) return false;
            foreach (var food in bag.Foods)
                if (TakeoutBag.TryGetMenu(food, out var menu, out _, out _) && order.Contains(menu)) return true;
            return false;
        }

        // 단체 손님이 봉투 하나를 받는다. 든 만큼 남은 주문이 줄고, 다 받아야 값을 낸다.
        private void ReceiveGroup(TakeoutBag bag)
        {
            foreach (var food in bag.Foods)
            {
                if (!TakeoutBag.TryGetMenu(food, out var menu, out var temperature, out var hot) || !order.Remove(menu)) continue;
                handed.Add(menu);
                handedCold |= hot && temperature < flow.ColdLimit;
            }
            var bagHand = animator.gameObject.AddComponent<BagHand>();
            bagHand.Accept(bag, flow.BagGrab, groupHands.Count % 2 == 1, groupHands.Count >= 2 ? groupHands[groupHands.Count % 2] : null);
            groupHands.Add(bagHand);
            Destroy(bag.gameObject);
            if (order.Count > 0)
            {
                OrderChanged?.Invoke();
                return;
            }
            order.AddRange(handed);
            foreach (var menu in order) Served?.Invoke(menu);
            Finish(handedCold ? ServeResult.Cold : ServeResult.Success);
            order.Clear();
            phase = Phase.Lingering;
            lingerLeft = flow.LeaveDelay;
            OrderChanged?.Invoke();
        }

        // 주문을 정한다. 걸어갈 자리는 줄(CounterLane.Join)이 MoveTo로 정한다.
        public void Begin(CustomerFlowData data, List<MenuData> menus, Transform exit)
        {
            flow = data;
            order.AddRange(menus);
            WaitSeconds = flow.WaitSeconds(order.Count);
            TimeLeft = WaitSeconds;
            exitPosition = exit.position;
            animator = GetComponentInChildren<Animator>();
            style = GetComponentInChildren<WalkStyle>();
            phase = Phase.Arriving;
        }

        // 걸어 나갈 자리를 정한다.
        public void SetExit(Vector3 position) => exitPosition = position;

        // 자리를 옮겨 그곳에서부터 줄 자리로 걷게 한다.
        public void StartFrom(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
            // 봉투가 이미 나와 있으면 처음부터 그 봉투 앞으로 걸어간다.
            if (ReadyBag != null)
            {
                stepped = true;
                counterPosition = Lane.StandFor(this, ReadyBag.transform.position);
            }
            StartPath(position, counterPosition - counterFacing * Vector3.forward * flow.ApproachDepth, counterPosition);
            SetMoving(true);
        }

        // 배달 기사로 시작한다. dispatch초 동안 숨어 있다가 나타나 배달 칸 자리로 걸어간다. 기다리는 시간은 기사 기준이다.
        public void BeginDelivery(CustomerFlowData data, List<MenuData> menus, Transform exit, float dispatch)
        {
            Begin(data, menus, exit);
            IsDelivery = true;
            WaitSeconds = flow.RiderWaitSeconds(order.Count);
            TimeLeft = WaitSeconds;
            DispatchLeft = dispatch;
            trip = GetComponent<RiderTrip>();
            if (dispatch > 0f) SetShown(false);
        }

        // 배차 시간을 기다리지 않고 바로 나타나게 한다(튜토리얼). eye를 주면 길 끝이 아니라 그 카메라에 보이지 않는 가장 가까운 곳에서 나타난다.
        public void DispatchNow(Camera eye = null)
        {
            hiddenFrom = eye;
            HoldDispatch = false;
            DispatchLeft = Mathf.Min(DispatchLeft, Mathf.Epsilon);
        }

        // 배차 중에는 몸과 조준 캡슐을 숨긴다.
        private void SetShown(bool shown)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = shown;
            foreach (var c in GetComponents<Collider>()) c.enabled = shown;
        }

        // 줄 자리를 정하거나 바꾼다. 처음 걸어오는 중이면 카운터 정면 바깥쪽에서 들어오도록 조절점을 자리 뒤쪽에 둔다.
        // 이미 서 있던 손님은 지금 자리에서 새 자리까지 곧게 걸어간 뒤 다시 카운터 쪽으로 돈다.
        public void MoveTo(Transform spot)
        {
            if (spot == Spot || phase > Phase.Waiting) return;
            Spot = spot;
            if (stepped) return;
            counterPosition = spot.position;
            counterFacing = Quaternion.Euler(0f, spot.eulerAngles.y, 0f);
            var bend = counting ? (transform.position + counterPosition) * 0.5f : counterPosition - counterFacing * Vector3.forward * flow.ApproachDepth;
            StartPath(transform.position, bend, counterPosition);
            phase = Phase.Arriving;
            SetMoving(true);
            OrderChanged?.Invoke();
        }

        // 걸어오는 중이면 줄 자리에 바로 세운다(튜토리얼 단계 스킵). 다음 프레임에 주문한다.
        public void ArriveNow()
        {
            if (phase != Phase.Arriving || Spot == null) return;
            if (trip != null)
            {
                DispatchLeft = 0f;
                SetShown(true);
                trip.ArriveNow();
                walkedIn = true;
            }
            transform.SetPositionAndRotation(counterPosition, counterFacing);
            phase = Phase.Turning;
        }

        private void Update()
        {
            if (flow == null || Spot == null) return;
            if (DispatchLeft > 0f)
            {
                if (HoldDispatch) return;
                HurryRider();
                // 기사는 배차가 끝날 때 가게 앞에 닿도록 스쿠터로 달리는 시간만큼 먼저 나타난다.
                if (trip != null && !trip.Started && DispatchLeft <= trip.RideSeconds)
                {
                    SetShown(true);
                    trip.Begin(hiddenFrom);
                }
                DispatchLeft = Mathf.Max(0f, DispatchLeft - Time.deltaTime);
                if (DispatchLeft > 0f) return;
                if (trip == null) SetShown(true);
                OrderChanged?.Invoke();
            }
            if (trip != null && !walkedIn)
            {
                if (!trip.AtShop) return;
                walkedIn = true;
                StartFrom(transform.position, transform.rotation);
            }
            if (IsWaiting && !Patient && !(stepped && phase < Phase.Waiting))
            {
                TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
                if (TimeLeft <= 0f)
                {
                    Finish(ServeResult.TimedOut);
                    Leave();
                    return;
                }
            }
            switch (phase)
            {
                case Phase.Arriving:
                    if (WalkPath()) phase = Phase.Turning;
                    break;
                case Phase.Turning:
                    if (TurnTo(counterFacing))
                    {
                        // 앞 자리로 옮겨 다시 설 때는 울리지 않는다.
                        if (!counting && !IsDelivery && flow.ArriveSound != null) flow.ArriveSound.Play(transform.position);
                        counting = true;
                        phase = Phase.Waiting;
                        SetMoving(false);
                        OrderChanged?.Invoke();
                    }
                    break;
                case Phase.Lingering:
                    lingerLeft -= Time.deltaTime;
                    if (lingerLeft <= 0f && (hand == null || !hand.Busy)) Leave();
                    break;
                case Phase.TurningAway:
                    // 선 채로 나갈 곡선 쪽으로 재빨리 돌다가, 정해 둔 비율만큼 돌면 돌면서 걷기 시작한다.
                    var away = pathBend - transform.position;
                    away.y = 0f;
                    var facing = away.sqrMagnitude < 1e-6f ? transform.rotation : Quaternion.LookRotation(away);
                    TurnTo(facing, flow.TurnAwaySpeed);
                    var turnedRatio = turnAwayAngle > 0.5f ? 1f - Quaternion.Angle(transform.rotation, facing) / turnAwayAngle : 1f;
                    if (turnedRatio >= flow.WalkStartTurnRatio)
                    {
                        SetMoving(true);
                        quickTurn = true;
                        phase = Phase.Leaving;
                    }
                    break;
                case Phase.Leaving:
                    if (!WalkPath()) break;
                    if (trip != null)
                    {
                        phase = Phase.Riding;
                        trip.Leave();
                        break;
                    }
                    Left?.Invoke(this);
                    if (WalkOn != null) WalkOn(this);
                    else Destroy(gameObject);
                    break;
                case Phase.Riding:
                    if (!trip.Gone) break;
                    Left?.Invoke(this);
                    Destroy(gameObject);
                    break;
            }
        }

        private void StartPath(Vector3 start, Vector3 bend, Vector3 end)
        {
            pathStart = start;
            pathBend = new Vector3(bend.x, start.y, bend.z);
            pathEnd = new Vector3(end.x, start.y, end.z);
            pathT = 0f;
            pathLength = 0f;
            var last = start;
            for (var i = 1; i <= 16; i++)
            {
                var point = PathPoint(i / 16f);
                pathLength += Vector3.Distance(last, point);
                last = point;
            }
        }

        private Vector3 PathPoint(float t)
        {
            var u = 1f - t;
            return u * u * pathStart + 2f * u * t * pathBend + t * t * pathEnd;
        }

        // 곡선을 따라 걷는다. 진행 방향으로 돌며, 다 와 가면 걸음을 늦춘다. 끝에 닿으면 참.
        private bool WalkPath()
        {
            // 곡선의 매개변수는 길이와 비례하지 않아서, 그 자리 기울기로 남은 거리와 걸음을 잰다.
            var u = 1f - pathT;
            var tangent = 2f * u * (pathBend - pathStart) + 2f * pathT * (pathEnd - pathBend);
            var left = u * tangent.magnitude;
            if (left <= flow.ArriveDistance || pathLength <= 0f)
            {
                transform.position = pathEnd;
                return true;
            }
            // 가던 길로 이어 걷는 손님은 끝에서 걸음을 늦추지 않는다.
            var slow = flow.SlowDownDistance > 0f && !(phase == Phase.Leaving && WalkOn != null) ? Mathf.Clamp01(left / flow.SlowDownDistance) : 1f;
            speed = flow.WalkSpeed * (style != null ? style.Pace : 1f) * Mathf.Lerp(flow.SlowestSpeedRatio, 1f, slow);
            // 걷기 재생 빠르기를 실제 걸음에 맞춰 발이 바닥에서 미끄러지지 않게 한다.
            if (animator != null && animator.runtimeAnimatorController != null && flow.WalkClipSpeed > 0f) animator.SetFloat(WalkRateParam, speed / flow.WalkClipSpeed);
            pathT = Mathf.Min(1f, pathT + speed * Time.deltaTime / Mathf.Max(0.01f, tangent.magnitude));
            var next = PathPoint(pathT);
            var step = next - transform.position;
            step.y = 0f;
            // 뒤돌다 걷기 시작했으면 진행 방향을 볼 때까지 빠르게 마저 돈다.
            if (step.sqrMagnitude > 1e-8f && TurnTo(Quaternion.LookRotation(step), quickTurn ? flow.TurnAwaySpeed : flow.TurnSpeed)) quickTurn = false;
            transform.position = next;
            return false;
        }

        // 목표 방향으로 돈다. 다 돌면 참.
        private bool TurnTo(Quaternion facing) => TurnTo(facing, flow.TurnSpeed);

        private bool TurnTo(Quaternion facing, float degreesPerSecond)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, degreesPerSecond * Time.deltaTime);
            return Quaternion.Angle(transform.rotation, facing) < 0.5f;
        }

        private void Leave()
        {
            phase = Phase.TurningAway;
            quickTurn = false;
            if (trip != null) exitPosition = trip.ReturnSpot;
            // 카운터에서 뒤로 물러나듯 바깥쪽으로 휘어 나간다. 뒷사람을 뚫지 않도록 나가는 쪽으로 비켜 휜다.
            var side = counterFacing * Vector3.right;
            if (Vector3.Dot(exitPosition - transform.position, side) < 0f) side = -side;
            StartPath(transform.position, counterPosition - counterFacing * Vector3.forward * flow.ApproachDepth + side * flow.LeaveSideStep, exitPosition);
            var away = pathBend - transform.position;
            away.y = 0f;
            turnAwayAngle = away.sqrMagnitude < 1e-6f ? 0f : Quaternion.Angle(transform.rotation, Quaternion.LookRotation(away));
            Departing?.Invoke(this);
            OrderChanged?.Invoke();
        }

        // 문을 닫았을 때. 아직 줄 자리에 서지 않은 방문 손님이면 별점과 상관없이 주문을 거두고 걷던 그대로 지나간다.
        public void PassBy()
        {
            if (counting || IsDelivery || IsGroup || phase > Phase.Waiting) return;
            order.Clear();
            phase = Phase.Leaving;
            quickTurn = false;
            StartPath(transform.position, (transform.position + exitPosition) * 0.5f, exitPosition);
            SetMoving(true);
            Departing?.Invoke(this);
            OrderChanged?.Invoke();
        }

        private void SetMoving(bool moving)
        {
            if (animator != null && animator.runtimeAnimatorController != null) animator.SetBool(MovingParam, moving);
        }

        // 줄 맨 앞에 서 있을 때 CounterLane이 봉투 놓을 자리의 봉투를 넘긴다. 어떤 봉투든 받고, 주문을 다 담았는지는 받은 뒤에 판정한다.
        // 봉투 안에 주문한 메뉴가 모두 있으면 값을 내고, 그 메뉴 중 체온계 기준선(coldLimit) 아래로 식은 것이 있으면 식음이다.
        // 메뉴마다 가장 따뜻한 것을 주문에 맞춘다. 주문을 다 담지 않았으면 봉투만 가져가고 값을 내지 않는다.
        public void Receive(Item item)
        {
            if (!item.TryGetComponent<TakeoutBag>(out var bag)) return;
            if (IsGroup)
            {
                ReceiveGroup(bag);
                return;
            }
            var matched = Match(bag);
            PickUp(bag);
            Destroy(item.gameObject);
            if (matched.Count < order.Count) Finish(ServeResult.Wrong);
            else
            {
                foreach (var menu in order) Served?.Invoke(menu);
                Finish(matched.Exists(b => b.Hot && b.Temperature < flow.ColdLimit) ? ServeResult.Cold : ServeResult.Success);
            }
            order.Clear();
            // 받자마자 돌아서지 않고 잠깐 서 있다가 나간다.
            phase = Phase.Lingering;
            lingerLeft = flow.LeaveDelay;
            OrderChanged?.Invoke();
        }

        // 줄(lane)의 상판에 놓인 봉투를 손을 뻗어 집어 받는다.
        public void TakeFrom(Item item)
        {
            reaching = true;
            Receive(item);
            reaching = false;
        }

        // 봉투 안 음식을 주문에 맞춘 것. 주문보다 적으면 모자란 봉투다.
        private List<BaggedFood> Match(TakeoutBag bag)
        {
            var bowls = new List<BaggedFood>();
            foreach (var food in bag.Foods)
                if (TakeoutBag.TryGetMenu(food, out var foodMenu, out var temperature, out var hot)) bowls.Add(new BaggedFood { Menu = foodMenu, Temperature = temperature, Hot = hot });
            bowls.Sort((x, y) => y.Temperature.CompareTo(x.Temperature));
            var matched = new List<BaggedFood>();
            foreach (var menu in order)
            {
                var index = bowls.FindIndex(b => b.Menu == menu);
                if (index < 0) break;
                matched.Add(bowls[index]);
                bowls.RemoveAt(index);
            }
            return matched;
        }

        // 배차 중에 주문을 다 담은 봉투가 배달 칸에 놓이면, 잠시 뒤 기사가 스쿠터로 출발하게 배차를 앞당긴다. 봉투를 도로 들면 다시 센다.
        private void HurryRider()
        {
            if (!IsDelivery || (trip != null && trip.Started)) return;
            if (ReadyBag == null || Match(ReadyBag).Count < order.Count)
            {
                earlyLeft = -1f;
                return;
            }
            if (earlyLeft < 0f) earlyLeft = flow.EarlyRiderSeconds;
            earlyLeft = Mathf.Max(0f, earlyLeft - Time.deltaTime);
            if (earlyLeft <= 0f) DispatchLeft = Mathf.Min(DispatchLeft, trip != null ? trip.RideSeconds : Mathf.Epsilon);
        }

        // 선 자리에서 팔을 뻗어 at의 봉투를 집을 수 있는지. 한 번 봉투 앞으로 옮긴 뒤에는 늘 집는다.
        public bool CanReach(Vector3 at)
        {
            if (stepped) return true;
            var local = Quaternion.Inverse(counterFacing) * (at - transform.position);
            return new Vector2(local.x - 0.17f, local.z).magnitude <= flow.BagGrab.reachDistance;
        }

        // 봉투 앞 자리까지 걸어간다. 그동안은 남은 시간이 흐르지 않는다.
        public void StepTo(Vector3 position)
        {
            stepped = true;
            counterPosition = position;
            StartPath(transform.position, (transform.position + position) * 0.5f, position);
            phase = Phase.Arriving;
            SetMoving(true);
        }

        // 봉투 겉모습을 손에 넘긴다. 상판에서 받으면 팔을 뻗어 집고, 바로 받으면(단계 스킵) 이미 든 채다.
        private void PickUp(TakeoutBag bag)
        {
            hand = animator.gameObject.AddComponent<BagHand>();
            if (trip != null) trip.TakeBag(hand);
            if (reaching) hand.Take(bag, flow.BagGrab, transform);
            else hand.HoldNow(bag, flow.BagGrab);
        }

        // 봉투 안 완성 음식 하나(보울이나 사각 도시락)의 메뉴와 받은 순간 온도.
        private struct BaggedFood
        {
            public MenuData Menu;
            public float Temperature;
            public bool Hot;
        }

        private void Finish(ServeResult result)
        {
            Result = result;
            Finished?.Invoke(this, result);
        }
    }
}
