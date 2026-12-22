// 튜토리얼 9단계(마감과 퇴근)의 진행을 살핀다. 블라인드를 내리고, 남은 냉장 재료를 냉장고에 넣고, 뒷마당 봉고 차량으로 퇴근하게 안내하고, 다음 날이 되면 튜토리얼을 끝낸다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Orders;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialClose : TutorialTask
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private Settlement settlement;
        [SerializeField] private ShopVan van;
        [Tooltip("냉장고 밖에 남은 냉장 재료를 찾아 줄 폐기 규칙.")]
        [SerializeField] private Spoilage spoilage;
        [Tooltip("냉장 재료를 든 동안 화살표가 가리킬 냉장고.")]
        [SerializeField] private Transform fridge;
        [Tooltip("화살표가 가리킬 블라인드.")]
        [SerializeField] private Transform blind;
        [Tooltip("블라인드와 차량 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float blindHeight = -0.35f;
        [SerializeField] private float vanHeight = 2f;
        [SerializeField] private float fridgeHeight = 1.5f;
        [SerializeField] private float boxHeight = 0.25f;
        [Tooltip("단계를 스킵할 때 냉장 재료를 넣을 냉장고 칸(월드 좌표, 바닥 높이가 놓는 면).")]
        [SerializeField] private Bounds[] skipFridgeAreas = new Bounds[0];

        private readonly Goal[] goals = new Goal[3];
        private readonly List<GameObject> chilled = new List<GameObject>();
        private int startDay;

        public override bool Finished => day.Day > startDay;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.close.row.blind", Finished || day.CanLeave);
                goals[1] = One("tutorial.close.row.fridge", chilled.Count == 0);
                goals[2] = One("tutorial.close.row.leave", Finished);
                return goals;
            }
        }

        public void Begin()
        {
            startDay = day.Day;
            settlement.SkipWarning = true;
        }

        // 튜토리얼이 끝났거나 건너뛰었을 때 부른다.
        public void End() => settlement.SkipWarning = false;

        public override void Check()
        {
            Mark(null, "", 0f);
            spoilage.FindChilledOutside(chilled);
            // 정산 창 위에는 화살표를 띄우지 않는다.
            if (Finished || settlement.Busy) return;
            if (day.CanLeave && chilled.Count > 0) GuideFridge();
            else if (day.CanLeave) Mark(van.transform, Loc.Get("tutorial.close.leave"), vanHeight);
            else Mark(blind, Loc.Get(day.BlindUp ? "tutorial.close.row.blind" : "tutorial.open.blind"), blindHeight);
        }

        // 손에 든 냉장 재료가 있으면 냉장고를, 없으면 가져올 것을 가리킨다.
        private void GuideFridge()
        {
            var text = Loc.Get("tutorial.close.fridge");
            if (chilled.Exists(c => Held(c.transform)))
            {
                Mark(fridge, text, fridgeHeight);
                return;
            }
            Mark(chilled[0].transform, text, chilled[0].TryGetComponent<CardboardBox>(out _) ? boxHeight : itemHeight);
            SetFetch(chilled[0]);
        }

        // 냉장 재료를 냉장고 빈 칸에 넣고 바로 다음 날로 넘긴다.
        public override void Complete()
        {
            if (day.BlindUp) day.ToggleBlind();
            spoilage.FindChilledOutside(chilled);
            foreach (var thing in chilled)
            {
                var isItem = thing.TryGetComponent<Item>(out var item);
                var size = isItem ? item.LocalBox.size : DeliveryZone.BoxSize(thing.transform);
                foreach (var area in skipFridgeAreas)
                {
                    if (!TryFindSpot(area, size, out var spot)) continue;
                    if (isItem) PutDown(item, area);
                    else thing.transform.SetPositionAndRotation(spot, Quaternion.identity);
                    break;
                }
            }
            if (day.CanLeave) settlement.LeaveNow(van);
        }
    }
}
