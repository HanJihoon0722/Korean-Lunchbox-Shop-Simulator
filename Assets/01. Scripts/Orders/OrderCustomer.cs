// 등장 점에서 카운터까지 걸어와 주문하고, 봉투를 받거나 시간이 다 되면 걸어 나가는 손님
using System;
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Orders
{
    public class OrderCustomer : MonoBehaviour, IItemReceiver
    {
        private static readonly int MovingParam = Animator.StringToHash("Moving");

        private enum Phase { Arriving, Turning, Waiting, TurningAway, Leaving }

        private CustomerFlowData flow;
        private Animator animator;
        private Vector3 counterPosition;
        private Quaternion counterFacing;
        private Vector3 exitPosition;
        private Phase phase;
        private float speed;
        // 지금 걷는 곡선(2차 베지어). 시작, 휘는 쪽 조절점, 끝.
        private Vector3 pathStart, pathBend, pathEnd;
        private float pathT, pathLength;
        private readonly List<MenuData> order = new List<MenuData>();

        public IReadOnlyList<MenuData> Order => order;
        public float WaitSeconds { get; private set; }
        public float TimeLeft { get; private set; }
        public bool IsWaiting => phase == Phase.Waiting;
        public event Action OrderChanged;
        public event Action<OrderCustomer> Left;

        public void Begin(CustomerFlowData data, List<MenuData> menus, Transform counter, Transform exit)
        {
            flow = data;
            order.AddRange(menus);
            WaitSeconds = flow.WaitSeconds(order.Count);
            TimeLeft = WaitSeconds;
            counterPosition = counter.position;
            counterFacing = Quaternion.Euler(0f, counter.eulerAngles.y, 0f);
            exitPosition = exit.position;
            animator = GetComponentInChildren<Animator>();
            // 카운터 정면 바깥쪽에서 들어오도록 조절점을 카운터 자리 뒤쪽에 둔다.
            StartPath(transform.position, counterPosition - counterFacing * Vector3.forward * flow.ApproachDepth, counterPosition);
            phase = Phase.Arriving;
            SetMoving(true);
        }

        private void Update()
        {
            if (flow == null) return;
            switch (phase)
            {
                case Phase.Arriving:
                    if (WalkPath()) phase = Phase.Turning;
                    break;
                case Phase.Turning:
                    if (TurnTo(counterFacing))
                    {
                        phase = Phase.Waiting;
                        SetMoving(false);
                        OrderChanged?.Invoke();
                    }
                    break;
                case Phase.Waiting:
                    TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
                    if (TimeLeft <= 0f) Leave();
                    break;
                case Phase.TurningAway:
                    // 제자리에서 나갈 곡선 쪽으로 먼저 돈 뒤 걷는다.
                    var away = pathBend - transform.position;
                    away.y = 0f;
                    if (away.sqrMagnitude < 1e-6f || TurnTo(Quaternion.LookRotation(away))) phase = Phase.Leaving;
                    break;
                case Phase.Leaving:
                    if (WalkPath())
                    {
                        Left?.Invoke(this);
                        Destroy(gameObject);
                    }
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
            var left = (1f - pathT) * pathLength;
            if (left <= flow.ArriveDistance || pathLength <= 0f)
            {
                transform.position = pathEnd;
                return true;
            }
            var slow = flow.SlowDownDistance > 0f ? Mathf.Clamp01(left / flow.SlowDownDistance) : 1f;
            speed = flow.WalkSpeed * Mathf.Lerp(flow.SlowestSpeedRatio, 1f, slow);
            pathT = Mathf.Min(1f, pathT + speed * Time.deltaTime / pathLength);
            var next = PathPoint(pathT);
            var step = next - transform.position;
            step.y = 0f;
            if (step.sqrMagnitude > 1e-8f) TurnTo(Quaternion.LookRotation(step));
            transform.position = next;
            return false;
        }

        // 목표 방향으로 돈다. 다 돌면 참.
        private bool TurnTo(Quaternion facing)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, flow.TurnSpeed * Time.deltaTime);
            return Quaternion.Angle(transform.rotation, facing) < 0.5f;
        }

        private void Leave()
        {
            phase = Phase.TurningAway;
            // 카운터에서 뒤로 물러나듯 바깥쪽으로 휘어 나간다.
            StartPath(transform.position, counterPosition - counterFacing * Vector3.forward * flow.ApproachDepth, exitPosition);
            SetMoving(true);
            OrderChanged?.Invoke();
        }

        private void SetMoving(bool moving)
        {
            if (animator != null && animator.runtimeAnimatorController != null) animator.SetBool(MovingParam, moving);
        }

        // 봉투 안 완성 메뉴 중 주문에 남은 것과 맞는 것이 하나라도 있으면 받는다.
        public bool CanReceive(Item item)
        {
            if (!IsWaiting || !item.TryGetComponent<TakeoutBag>(out var bag)) return false;
            var left = new List<MenuData>(order);
            foreach (var food in bag.Foods)
                if (food != null && food.TryGetComponent<RiceBowl>(out var bowl) && bowl.Menu != null && left.Remove(bowl.Menu)) return true;
            return false;
        }

        public void Receive(Item item)
        {
            if (!item.TryGetComponent<TakeoutBag>(out var bag)) return;
            foreach (var food in bag.Foods)
                if (food != null && food.TryGetComponent<RiceBowl>(out var bowl) && bowl.Menu != null) order.Remove(bowl.Menu);
            Destroy(item.gameObject);
            if (order.Count == 0) Leave();
            else OrderChanged?.Invoke();
        }
    }
}
