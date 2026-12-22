// 튜토리얼 4단계(튀김 보온하기)의 진행을 살핀다. 튀김 워머를 사서 주방에 놓고 튀김 트레이를 넣을 때까지 다음 할 일을 정한다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialWarm : TutorialTask
    {
        [SerializeField] private ShopItemData warmerItem;
        [SerializeField] private ShopItemData trayItem;
        [Tooltip("담을 튀김이 없어졌을 때 다시 튀기도록 안내를 맡길 3단계.")]
        [SerializeField] private TutorialFry fry;
        [Tooltip("워머를 든 동안 화살표가 가리킬 작업대.")]
        [SerializeField] private Transform placeTarget;
        [Tooltip("워머를 놓은 것으로 보는 주방 안(월드 좌표).")]
        [SerializeField] private Bounds kitchenArea;
        [Tooltip("이 단계 동안 튀김 온도가 이 아래(0~1)로 내려가지 않게 한다. 워머를 사 오는 사이 얼어붙어 처음부터 다시 튀기지 않게 한다.")]
        [SerializeField] private float minTemperature = 0.35f;
        [Tooltip("작업대와 워머, 워머 상자에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float placeHeight = 0.6f;
        [SerializeField] private float warmerHeight = 0.6f;

        [Tooltip("단계를 스킵할 때 워머를 놓을 작업대 윗면(월드 좌표, 바닥 높이가 윗면)과 워머 방향(도).")]
        [SerializeField] private Bounds skipWarmerArea;
        [SerializeField] private float skipWarmerYaw = 180f;

        private readonly Goal[] goals = new Goal[3];
        private bool bought, placed, warmed;
        private WarmerSlot warmer;
        private DeliveryBox parcel;
        private PieceContainer tray;

        // 아직 사지 않은 워머. 샀으면 null.
        public ShopItemData Missing => bought ? null : warmerItem;

        public override bool Finished => warmed;

        // 튀김 트레이를 넣은 워머. 넣은 뒤 그 위에 알림을 띄운다.
        public Transform FilledWarmer { get; private set; }

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = new Goal { Label = Loc.Get("tutorial.warm.row.buy"), Have = bought ? 1 : 0, Count = 1 };
                goals[1] = new Goal { Label = Loc.Get("tutorial.warm.row.place"), Have = placed ? 1 : 0, Count = 1 };
                goals[2] = new Goal { Label = Loc.Get("tutorial.warm.row.tray"), Have = warmed ? 1 : 0, Count = 1 };
                return goals;
            }
        }

        public override void Check()
        {
            Mark(null, "", 0f);
            warmer = null;
            warmed = false;
            foreach (var slot in FindObjectsByType<WarmerSlot>(FindObjectsInactive.Exclude))
            {
                if (HasFried(slot.Contents))
                {
                    warmed = true;
                    FilledWarmer = slot.GetComponentInParent<Placement.Movable>().transform;
                }
                if (warmer == null || (slot.Contents == null && warmer.Contents != null)) warmer = slot;
            }
            parcel = null;
            foreach (var box in FindObjectsByType<DeliveryBox>(FindObjectsInactive.Exclude))
                if (box.Item == warmerItem) parcel = box;
            tray = null;
            PieceContainer badTray = null;
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                KeepFromFreezing(item);
                if (item.Data != trayItem.BagKind || !item.TryGetComponent<PieceContainer>(out var c) || !HasFried(c)) continue;
                if (c.HasFrozen || !c.AllGood) badTray = c;
                else if (tray == null || Held(c)) tray = c;
            }
            bought = warmer != null || parcel != null || Ordered(warmerItem);
            placed = warmer != null && !Held(warmer) && kitchenArea.Contains(warmer.transform.position);
            if (!warmed) Guide(badTray);
        }

        // 도착한 워머 상자를 풀어 작업대에 놓고 튀김 트레이를 넣는다. 워머는 TutorialGuide가 먼저 사서 도착시킨다.
        public override void Complete()
        {
            Check();
            if (warmed) return;
            var fixture = warmer != null ? warmer.GetComponentInParent<Placement.Movable>() : parcel != null ? parcel.Unpack() : null;
            if (fixture == null) return;
            if (!placed)
            {
                // 바로 놓은 상자와 겹치지 않게 비켜 둔 뒤 자리를 찾는다. 앞뒤로 돌려도 바닥 크기는 같다.
                var box = fixture.LocalBox;
                var turn = Quaternion.Euler(0f, skipWarmerYaw, 0f);
                if (TryFindSpot(skipWarmerArea, box.size, out var spot)) fixture.transform.SetPositionAndRotation(spot - turn * new Vector3(box.center.x, box.min.y, box.center.z), turn);
            }
            if (tray == null)
            {
                fry.Complete();
                Check();
            }
            foreach (var slot in fixture.GetComponentsInChildren<WarmerSlot>())
            {
                if (tray == null || !slot.CanReceive(tray.GetComponent<Item>())) continue;
                slot.Receive(tray.GetComponent<Item>());
                break;
            }
        }

        private void Guide(PieceContainer badTray)
        {
            if (!bought) MarkBuy(warmerItem);
            else if (warmer == null)
            {
                if (parcel == null) return;
                Mark(parcel.transform, Loc.Get("tutorial.warm.unpack"), warmerHeight);
                SetFetch(parcel.gameObject);
            }
            else if (!placed)
            {
                var fixture = warmer.GetComponentInParent<Placement.Movable>().gameObject;
                Mark(Held(warmer) ? placeTarget : fixture.transform, Loc.Get("tutorial.warm.place"), Held(warmer) ? placeHeight : warmerHeight);
                SetFetch(fixture);
            }
            else if (tray != null && Held(tray)) Mark(warmer.transform, Loc.Get("tutorial.warm.put"), itemHeight);
            else if (tray != null)
            {
                Mark(tray.transform, Loc.Get("tutorial.warm.takeTray"), itemHeight);
                SetFetch(tray.gameObject);
            }
            else if (badTray != null) Mark(badTray.transform, Loc.Get("tutorial.warm.badTray"), itemHeight);
            else
            {
                fry.Check();
                MarkLike(fry);
            }
        }

        // 튀김이 하나라도 담겼는지. 온도가 없는 재료(계란지단)는 세지 않는다.
        private static bool HasFried(PieceContainer c) => c != null && c.Count > 0 && c.Last.Data.UsesTemperature;

        private void KeepFromFreezing(Item item)
        {
            if (item.IsCookable && item.CookSeconds > 0f && item.Temperature < minTemperature) item.Warm(minTemperature - item.Temperature);
        }
    }
}
