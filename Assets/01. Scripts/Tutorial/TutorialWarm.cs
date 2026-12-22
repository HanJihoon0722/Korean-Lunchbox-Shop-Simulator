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

        private readonly Goal[] goals = new Goal[3];
        private bool bought, placed, warmed;

        public override bool Finished => warmed;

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
            WarmerSlot warmer = null;
            warmed = false;
            foreach (var slot in FindObjectsByType<WarmerSlot>(FindObjectsInactive.Exclude))
            {
                if (HasFried(slot.Contents)) warmed = true;
                if (warmer == null || (slot.Contents == null && warmer.Contents != null)) warmer = slot;
            }
            DeliveryBox parcel = null;
            foreach (var box in FindObjectsByType<DeliveryBox>(FindObjectsInactive.Exclude))
                if (box.Item == warmerItem) parcel = box;
            PieceContainer tray = null, badTray = null;
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                KeepFromFreezing(item);
                if (item.Data != trayItem.BagKind || !item.TryGetComponent<PieceContainer>(out var c) || !HasFried(c)) continue;
                if (c.HasFrozen || !c.AllGood) badTray = c;
                else if (tray == null || Held(c)) tray = c;
            }
            bought = warmer != null || parcel != null || Ordered(warmerItem);
            placed = warmer != null && !Held(warmer) && kitchenArea.Contains(warmer.transform.position);
            if (!warmed) Guide(warmer, parcel, tray, badTray);
        }

        private void Guide(WarmerSlot warmer, DeliveryBox parcel, PieceContainer tray, PieceContainer badTray)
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
