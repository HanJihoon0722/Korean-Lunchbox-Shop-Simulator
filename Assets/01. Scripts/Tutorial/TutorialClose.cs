// 튜토리얼 10단계(마감과 퇴근)의 진행을 살핀다. 블라인드를 내리고 뒷마당 봉고 차량으로 퇴근하게 안내하고, 다음 날이 되면 튜토리얼을 끝낸다
using System.Collections.Generic;
using Dosirak.Orders;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialClose : TutorialTask
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private Settlement settlement;
        [SerializeField] private ShopVan van;
        [Tooltip("화살표가 가리킬 블라인드.")]
        [SerializeField] private Transform blind;
        [Tooltip("블라인드와 차량 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float blindHeight = -0.35f;
        [SerializeField] private float vanHeight = 2f;

        private readonly Goal[] goals = new Goal[2];
        private int startDay;

        public override bool Finished => day.Day > startDay;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.close.row.blind", Finished || day.CanLeave);
                goals[1] = One("tutorial.close.row.leave", Finished);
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
            // 정산 창 위에는 화살표를 띄우지 않는다.
            if (Finished || settlement.Busy) return;
            if (day.CanLeave) Mark(van.transform, Loc.Get("tutorial.close.leave"), vanHeight);
            else Mark(blind, Loc.Get(day.BlindUp ? "tutorial.close.row.blind" : "tutorial.open.blind"), blindHeight);
        }

        public override void Complete()
        {
            if (day.BlindUp) day.ToggleBlind();
            if (day.CanLeave) settlement.LeaveNow(van);
        }
    }
}
