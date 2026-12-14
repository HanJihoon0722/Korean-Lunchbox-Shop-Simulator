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

        private enum Phase { Arriving, Turning, Waiting, Leaving }

        private CustomerFlowData flow;
        private Animator animator;
        private Vector3 counterPosition;
        private Quaternion counterFacing;
        private Vector3 exitPosition;
        private Phase phase;
        private float speed;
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
            phase = Phase.Arriving;
            SetMoving(true);
        }

        private void Update()
        {
            if (flow == null) return;
            switch (phase)
            {
                case Phase.Arriving:
                    if (WalkTo(counterPosition)) phase = Phase.Turning;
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
                case Phase.Leaving:
                    if (WalkTo(exitPosition))
                    {
                        Left?.Invoke(this);
                        Destroy(gameObject);
                    }
                    break;
            }
        }

        // 목표로 걸어간다. 진행 방향으로 돌며, 다 와 가면 걸음을 늦춘다. 도착하면 참.
        private bool WalkTo(Vector3 target)
        {
            var to = target - transform.position;
            to.y = 0f;
            var distance = to.magnitude;
            if (distance <= flow.ArriveDistance)
            {
                transform.position = new Vector3(target.x, transform.position.y, target.z);
                return true;
            }
            TurnTo(Quaternion.LookRotation(to));
            var slow = flow.SlowDownDistance > 0f ? Mathf.Clamp01(distance / flow.SlowDownDistance) : 1f;
            speed = flow.WalkSpeed * Mathf.Lerp(0.35f, 1f, slow);
            transform.position += to / distance * Mathf.Min(distance, speed * Time.deltaTime);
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
            phase = Phase.Leaving;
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
