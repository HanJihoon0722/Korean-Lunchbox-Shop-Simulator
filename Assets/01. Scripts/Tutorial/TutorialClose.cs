// 튜토리얼 10단계(마감과 퇴근)의 진행을 살핀다. 블라인드를 내리고, 건설 모드로 냉장고를 똑바로 놓고, 남은 냉장 재료를 냉장고에 넣고, 튀김기를 끄고, 뒷마당 봉고 차량으로 퇴근하게 안내하고, 다음 날이 되면 튜토리얼을 끝낸다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Orders;
using Dosirak.Placement;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dosirak.Tutorial
{
    public class TutorialClose : TutorialTask
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private Settlement settlement;
        [SerializeField] private ShopVan van;
        [Tooltip("냉장고 밖에 남은 냉장 재료를 찾아 줄 폐기 규칙.")]
        [SerializeField] private Spoilage spoilage;
        [Tooltip("벽을 보고 있어 똑바로 놓게 할 냉장고. 앞(+Z)에 문이 있다. 냉장 재료를 든 동안에도 화살표가 가리킨다.")]
        [SerializeField] private Movable fridge;
        [Tooltip("켜 둔 채 퇴근하면 불이 나는 튀김기.")]
        [SerializeField] private FryerOil fryer;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private FixtureCarrier carrier;
        [Tooltip("안내 글에 보일 건설 모드 키를 읽을 액션.")]
        [SerializeField] private InputActionAsset actions;
        [Tooltip("냉장고 문 앞이 이만큼(m) 비어 있으면 똑바로 놓은 것으로 본다.")]
        [SerializeField] private float doorClearance = 0.6f;
        [Tooltip("단계를 스킵할 때 냉장고를 놓을 자리와 방향(도).")]
        [SerializeField] private Vector3 skipFridgePosition;
        [SerializeField] private float skipFridgeYaw = 270f;
        [Tooltip("화살표가 가리킬 블라인드.")]
        [SerializeField] private Transform blind;
        [Tooltip("블라인드와 차량 원점에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float blindHeight = -0.35f;
        [SerializeField] private float vanHeight = 2f;
        [SerializeField] private float fridgeHeight = 1.5f;
        [Tooltip("튀김기 전원 자리에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float powerHeight = 0.05f;
        [SerializeField] private float boxHeight = 0.25f;
        [Tooltip("단계를 스킵할 때 냉장 재료를 넣을 냉장고 칸(월드 좌표, 바닥 높이가 놓는 면).")]
        [SerializeField] private Bounds[] skipFridgeAreas = new Bounds[0];

        private readonly Goal[] goals = new Goal[5];
        private readonly List<GameObject> chilled = new List<GameObject>();
        private int startDay;
        private bool fridgePlaced;

        public override bool Finished => day.Day > startDay;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = One("tutorial.close.row.blind", Finished || day.CanLeave);
                goals[1] = KeyGoal(actions, "tutorial.close.row.turn", "InteriorMode", fridgePlaced);
                goals[2] = One("tutorial.close.row.fridge", chilled.Count == 0);
                goals[3] = One("tutorial.close.row.fryer", !fryer.PowerOn);
                goals[4] = One("tutorial.close.row.leave", Finished);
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
            fridgePlaced = FridgePlaced();
            spoilage.FindChilledOutside(chilled);
            // 정산 창 위에는 화살표를 띄우지 않는다.
            if (Finished || settlement.Busy) return;
            // 건설 모드에 들어가는 것은 패널 줄이 알려 주므로, 들어간 뒤에만 냉장고를 가리킨다.
            if (day.CanLeave && !fridgePlaced)
            {
                if (interactor.InteriorMode && !carrier.IsCarrying) Mark(fridge.transform, Loc.Get("tutorial.close.turn"), fridgeHeight);
            }
            else if (day.CanLeave && chilled.Count > 0) GuideFridge();
            else if (day.CanLeave && fryer.PowerOn) Mark(fryer.PowerSpot, Loc.Get("tutorial.close.row.fryer"), powerHeight);
            else if (day.CanLeave) Mark(van.transform, Loc.Get("tutorial.close.leave"), vanHeight);
            else Mark(blind, Loc.Get(day.BlindUp ? "tutorial.close.row.blind" : "tutorial.open.blind"), blindHeight);
        }

        // 냉장고 문 앞이 벽이나 다른 기구에 막히지 않았는지. 물건과 택배 상자, 플레이어는 막은 것으로 보지 않는다.
        private bool FridgePlaced()
        {
            if (carrier.Carried == fridge) return false;
            var box = fridge.LocalBox;
            var t = fridge.transform;
            // 옆과 위아래에 딱 붙은 것은 세지 않게 조금 줄인다.
            var half = new Vector3(box.extents.x * 0.9f, box.extents.y * 0.8f, doorClearance * 0.5f);
            var center = t.position + t.rotation * new Vector3(box.center.x, box.center.y, box.max.z + doorClearance * 0.5f);
            foreach (var hit in Physics.OverlapBox(center, half, t.rotation, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform.IsChildOf(t) || Held(hit) || hit.GetComponentInParent<Item>() != null || hit.GetComponentInParent<CardboardBox>() != null) continue;
                return false;
            }
            return true;
        }

        // 손에 든 냉장 재료가 있으면 냉장고를, 없으면 가져올 것을 가리킨다.
        private void GuideFridge()
        {
            var text = Loc.Get("tutorial.close.fridge");
            if (chilled.Exists(c => Held(c.transform)))
            {
                Mark(fridge.transform, text, fridgeHeight);
                return;
            }
            Mark(chilled[0].transform, text, chilled[0].TryGetComponent<CardboardBox>(out _) ? boxHeight : itemHeight);
            SetFetch(chilled[0]);
        }

        // 튀김기를 끄고, 냉장고를 똑바로 놓고, 냉장 재료를 빈 칸에 넣고 바로 다음 날로 넘긴다.
        public override void Complete()
        {
            if (day.BlindUp) day.ToggleBlind();
            if (fryer.PowerOn) fryer.Use();
            if (!FridgePlaced()) fridge.transform.SetPositionAndRotation(skipFridgePosition, Quaternion.Euler(0f, skipFridgeYaw, 0f));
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
