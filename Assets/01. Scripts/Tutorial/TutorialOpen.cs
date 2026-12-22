// 튜토리얼 6단계(가게 열기)의 진행을 살핀다. 블라인드를 올리게 하고, 치킨마요 하나를 시키는 손님 한 명만 들여 주문할 때까지 안내한다. 건넬 때까지 그 손님을 기억한다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Orders;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialOpen : TutorialTask
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private CustomerSpawner spawner;
        [Tooltip("손님이 시킬 메뉴.")]
        [SerializeField] private MenuData menu;
        [Tooltip("영업을 시작한 뒤 손님이 걸어오기 시작할 때까지(게임 분).")]
        [SerializeField] private float guestMinutes = 10f;
        [Tooltip("화살표가 가리킬 블라인드와, 손님을 기다리는 동안 가리킬 카운터.")]
        [SerializeField] private Transform blind;
        [SerializeField] private Transform counter;
        [Tooltip("블라인드와 카운터 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float blindHeight = -0.9f;
        [SerializeField] private float counterHeight = 0.2f;

        private readonly Goal[] goals = new Goal[2];

        public MenuData Menu => menu;
        // 지금 와 있는 튜토리얼 손님. 돌아갔거나 아직 안 왔으면 null이다.
        public OrderCustomer Guest { get; private set; }
        // 주문한 메뉴가 든 봉투를 건넸는지. 식었어도 건넨 것으로 본다.
        public bool Served { get; private set; }

        public override bool Finished => Served || (Guest != null && Guest.IsWaiting);

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.open.row.blind", day.BlindUp || Guest != null);
                goals[1] = One("tutorial.open.row.order", Finished);
                return goals;
            }
        }

        // 단계를 시작할 때 부른다. 이때부터 영업을 열면 이 손님 한 명만 온다.
        public void Begin()
        {
            spawner.SetOnlyGuest(menu, guestMinutes);
            spawner.Spawned += OnSpawned;
        }

        // 튜토리얼이 끝났거나 건너뛰었을 때 부른다. 건너뛰었으면 남은 하루의 손님 계획을 평소처럼 채운다. 끝까지 했으면 그날은 손님이 더 오지 않는다.
        public void End(bool skipped)
        {
            spawner.Spawned -= OnSpawned;
            spawner.SetOnlyGuest(null, 0f);
            if (Guest != null) Guest.Patient = false;
            if (skipped && day.Started) spawner.PlanRest();
        }

        private void OnDestroy()
        {
            if (spawner != null) spawner.Spawned -= OnSpawned;
        }

        // 개발자 패널로 들인 다른 메뉴 손님은 세지 않는다.
        private void OnSpawned(OrderCustomer customer)
        {
            if (Guest != null || Served || customer.IsDelivery || customer.Order.Count != 1 || customer.Order[0] != menu) return;
            Guest = customer;
            customer.Patient = true;
            customer.Finished += OnFinished;
        }

        // 빈 봉투처럼 잘못 건네면 손님이 그냥 가져가므로, 새 손님을 바로 들여 다시 해 보게 한다.
        private void OnFinished(OrderCustomer customer, ServeResult result)
        {
            Guest = null;
            if (result == ServeResult.Success || result == ServeResult.Cold) Served = true;
            else spawner.SpawnOnlyGuest();
        }

        public override void Check()
        {
            if (Finished) Mark(null, "", 0f);
            else if (Guest == null && !day.BlindUp) Mark(blind, Loc.Get("tutorial.open.blind"), blindHeight);
            else Mark(counter, Loc.Get("tutorial.open.wait"), counterHeight);
        }

        // 영업을 시작하고 손님을 카운터 앞에 바로 세운다.
        public override void Complete()
        {
            if (Finished) return;
            if (!day.BlindUp) day.ToggleBlind();
            if (Guest == null) spawner.SpawnOnlyGuest();
            if (Guest != null) Guest.ArriveNow();
        }
    }
}
