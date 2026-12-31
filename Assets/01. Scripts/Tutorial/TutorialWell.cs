// 튜토리얼 5단계(작업대 홈 파기)의 진행을 살핀다. 건설 모드로 작업대에 홈을 파고, 하나 더 파서 다시 메워 보고, 공용 트레이를 꽂고, 지단 팩을 전부 옮겨 담을 때까지 다음 할 일을 정한다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Placement;
using Dosirak.Player;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dosirak.Tutorial
{
    public class TutorialWell : TutorialTask
    {
        [SerializeField] private ShopItemData trayItem;
        [SerializeField] private ShopItemData jidanItem;
        [SerializeField] private PlayerInteractor interactor;
        [Tooltip("안내 글에 보일 건설 모드 키와 홈 파기 키를 읽을 액션.")]
        [SerializeField] private InputActionAsset actions;
        [Tooltip("홈을 파라고 가리킬 작업대. 다른 곳에 파도 된다.")]
        [SerializeField] private TrayWellTop table;
        [Tooltip("지단 트레이를 꽂을 홈 자리와, 하나 더 팠다가 메워 볼 그 밑 자리(상판 메시 기준 x, z).")]
        [SerializeField] private Vector2 wellSpot = new Vector2(-0.26f, 0.2f);
        [SerializeField] private Vector2 refillSpot = new Vector2(-0.26f, -0.07f);
        [Tooltip("첫 홈을 다른 곳에 파서 밑 자리와 겹치면, 옆으로 이만큼(m)씩 옮긴 자리를 차례로 써 본다.")]
        [SerializeField] private float[] refillShifts = { 0.35f, 0.7f, -0.35f };
        [Tooltip("자리에 테두리를 그릴 홈 모양(렌더러 없는 MeshFilter를 자식으로 둔다). 지금 할 자리로 옮겨 다닌다.")]
        [SerializeField] private Transform spotMark;
        [Tooltip("홈을 파는 동안 자리에서 화살표 기준 높이까지(m). 위쪽 홈을 가리키는 것처럼 보이지 않게, 화살표가 기본으로 뜨는 만큼 낮춰 자리에 붙인다.")]
        [SerializeField] private float spotHeight = -0.14f;
        [Tooltip("단계를 스킵할 때 홈을 파 볼 자리(작업대 원점 기준 옆 거리, m). 앞의 것부터 빈자리를 찾는다.")]
        [SerializeField] private float[] skipOffsets = { 0f, -0.3f, 0.3f, -0.6f, 0.6f };

        private readonly Goal[] goals = new Goal[3];
        // 공용 트레이 홈. 지단이 든 트레이가 꽂힌 것이 먼저고, 다음은 빈 트레이, 빈 홈 순이다. 다른 재료가 든 홈은 빼고, 없으면 null이다.
        private TraySlot slot;

        // 홈에 꽂은 지단 트레이(아직 비어 있을 수 있다). 없으면 null이다.
        public PieceContainer JidanTray { get; private set; }
        // 재료를 다 옮겨 담은 홈 트레이. 지단 말고 다른 재료를 담아 꽂은 것도 센다. 홈에 재료를 담아 쓰는 법을 이미 아는 것이라 끝난 것으로 본다. 아직이면 null이다.
        public Transform FilledWell { get; private set; }

        // 홈을 하나 더 팠다가 메워 봤는지. holes는 지금 공용 트레이 홈 수, most는 가장 많았던 수다.
        private bool refilled;
        private int holes;
        private int most;
        // 하나 더 파라고 마지막으로 가리킨 자리.
        private Vector2 refillAt;

        private bool HasHole => slot != null || FilledWell != null;

        public override bool Finished => refilled && FilledWell != null;

        // 지금 건설 모드 키를 눌러야 하는지. 손에 든 것이 있으면 들어가지 못하므로 빈손일 때만이다.
        public bool NeedsBuildKey => (!HasHole || !refilled) && !interactor.InteriorMode && interactor.HandsEmpty;

        public override IReadOnlyList<Goal> Goals
        {
            get
            {
                goals[0] = KeyGoal(actions, "tutorial.bowl.row.well", "InteriorMode", HasHole);
                goals[1] = One("tutorial.well.row.refill", refilled);
                goals[2] = One("tutorial.bowl.row.moveJidan", FilledWell != null);
                return goals;
            }
        }

        public override void Check()
        {
            Mark(null, "", 0f);
            table.Spot = null;
            FindSlot();
            most = Mathf.Max(most, holes);
            if (most >= 2 && holes < most) refilled = true;
            if (Finished) return;
            if (!HasHole || !refilled)
            {
                // 건설 모드를 켜는 것은 패널 줄과 화면 오른쪽 아래 키 강조(NeedsBuildKey)가, 끄는 것은 화면 위 띠가 알려 주므로 화살표를 띄우지 않는다.
                if (interactor.InteriorMode) GuideCut();
                return;
            }
            if (interactor.InteriorMode || slot == null) return;
            if (JidanTray == null) GuideFetch(FindEmptyTray(), trayItem, slot.transform, "tutorial.bowl.takeTray", "tutorial.bowl.putWellTray");
            else GuideFetch(NextJidan(), jidanItem, JidanTray.transform, "tutorial.bowl.takeJidanBag", "tutorial.bowl.row.moveJidan");
        }

        // 정해 둔 자리에 테두리를 두르고 홈을 파게 한 뒤, 그 밑에 하나 더 파고 다시 메우게 한다.
        private void GuideCut()
        {
            var filling = HasHole && holes >= 2;
            if (!filling && HasHole) refillAt = FreeRefillSpot();
            var at = HasHole ? refillAt : wellSpot;
            var pose = table.PoseAt(at);
            if (filling)
            {
                var extra = ExtraHole(pose.position);
                if (extra != null) pose = new Pose(extra.position, extra.rotation);
            }
            else table.Spot = at;
            spotMark.SetPositionAndRotation(pose.position, pose.rotation);
            var text = !interactor.CuttingWell ? KeyText(actions, "tutorial.bowl.startWell", "Use")
                : Loc.Get(filling ? "tutorial.well.refill" : HasHole ? "tutorial.well.cutMore" : "tutorial.well.cut");
            Mark(spotMark, text, interactor.CuttingWell ? spotHeight : itemHeight);
            SetFetch(spotMark.gameObject);
        }

        private Vector2 FreeRefillSpot()
        {
            if (table.CanCut(refillSpot)) return refillSpot;
            foreach (var shift in refillShifts)
                if (table.CanCut(refillSpot + Vector2.right * shift)) return refillSpot + Vector2.right * shift;
            return refillSpot;
        }

        // 메우게 할 빈 홈. near에 가장 가까운 것이다.
        private Transform ExtraHole(Vector3 near)
        {
            Transform best = null;
            foreach (var s in FindObjectsByType<TraySlot>(FindObjectsInactive.Exclude))
            {
                if (s.TrayKind != trayItem.BagKind || s.HasTray) continue;
                if (best == null || Vector3.Distance(s.transform.position, near) < Vector3.Distance(best.position, near)) best = s.transform;
            }
            return best;
        }

        // 튜토리얼을 건너뛰면 정해 준 홈 자리를 거둔다.
        public void End() => table.Spot = null;

        private void FindSlot()
        {
            slot = null;
            JidanTray = null;
            FilledWell = null;
            holes = 0;
            foreach (var s in FindObjectsByType<TraySlot>(FindObjectsInactive.Exclude))
            {
                if (s.TrayKind != trayItem.BagKind) continue;
                holes++;
                var c = s.GetComponentInChildren<PieceContainer>();
                if (c != null && !ForJidan(c))
                {
                    FilledWell = c.transform;
                    continue;
                }
                if (slot != null && (c == null || (JidanTray != null && c.Count <= JidanTray.Count))) continue;
                slot = s;
                JidanTray = c;
            }
            if (JidanTray == null || JidanTray.Count == 0) return;
            if (JidanTray.Count >= JidanTray.Capacity || NextJidan() == null) FilledWell = JidanTray.transform;
        }

        private bool ForJidan(PieceContainer c) => c.Count == 0 || c.Kind == jidanItem.FillKind;

        // 아직 홈에 옮기지 않은 지단 하나. 손에 든 것이 먼저다. 이미 옮긴 것이 있으면 상자에 든 새 팩은 세지 않는다. 보울에 담긴 것은 늘 뺀다.
        private Item NextJidan()
        {
            Item best = null;
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                if (item.Data != jidanItem.FillKind || item.GetComponentInParent<TraySlot>() != null || item.GetComponentInParent<RiceBowl>() != null) continue;
                if (item.GetComponentInParent<CardboardBox>() != null && JidanTray != null && JidanTray.Count > 0) continue;
                if (best == null || Held(item)) best = item;
            }
            return best;
        }

        // 물건을 들고 있으면(팩째도 된다) 놓을 곳을, 아니면 가져올 물건을 가리킨다.
        private void GuideFetch(Item item, ShopItemData shopItem, Transform target, string takeKey, string putKey)
        {
            if (item == null) MarkBuy(shopItem);
            else if (Held(item)) Mark(target, Loc.Get(putKey), itemHeight);
            else
            {
                var place = Place(item);
                Mark(place.transform, Loc.Get(takeKey), itemHeight);
                SetFetch(place);
            }
        }

        // 홈에 꽂을 공용 트레이. 손에 든 것, 밖에 놓인 것, 상자 안의 것 순이다. 슬라이서에 꽂힌 것과 위에 다른 트레이가 겹친 것은 뺀다.
        private Item FindEmptyTray()
        {
            Item best = null;
            var bestScore = -1;
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                if (item.Data != trayItem.BagKind || !item.TryGetComponent<PieceContainer>(out var c) || !ForJidan(c)) continue;
                if (item.GetComponentInParent<ChickenSlicer>() != null || (item.TryGetComponent<TrayNest>(out var nest) && nest.HasUpper)) continue;
                var score = Held(item) ? 2 : item.GetComponentInParent<CardboardBox>() == null ? 1 : 0;
                if (score <= bestScore) continue;
                best = item;
                bestScore = score;
            }
            return best;
        }

        // 작업대에 홈을 파 공용 트레이를 꽂고, 가진 지단을 옮겨 담는다.
        public override void Complete()
        {
            Check();
            refilled = true;
            if (Finished) return;
            if (slot == null) CutWell();
            if (slot == null) return;
            if (JidanTray == null)
            {
                var tray = FindEmptyTray();
                if (tray == null) tray = ItemFactory.Create(trayItem.BagPrefab, trayItem.BagKind);
                slot.Receive(tray);
                JidanTray = tray.GetComponent<PieceContainer>();
            }
            for (var next = NextJidan(); next != null && JidanTray.CanReceive(next); next = NextJidan())
            {
                var holder = Holder(next);
                JidanTray.Receive(holder != null ? holder.TakeOne(null) : next);
            }
            if (JidanTray.Count == 0) JidanTray.Receive(ItemFactory.Create(jidanItem.PiecePrefab, jidanItem.FillKind));
        }

        // 작업대 위에서 곧장 내려다본 것처럼 겨눠, 팔 수 있는 첫 자리에 공용 트레이 홈을 판다. 정해 둔 자리가 먼저고, 그 작업대에 빈자리가 없으면 다른 작업대에 판다.
        private void CutWell()
        {
            const float above = 2f;
            table.Spot = null;
            var spot = new Ray(table.PoseAt(wellSpot).position + Vector3.up * above, Vector3.down);
            if (table.TryAim(spot, above * 2f, 0f, 0, out var first) && first.Valid && first.Hole < 0)
            {
                table.Apply(first);
                FindSlot();
                return;
            }
            var tops = new List<TrayWellTop> { table };
            tops.AddRange(FindObjectsByType<TrayWellTop>(FindObjectsInactive.Exclude));
            foreach (var top in tops)
            foreach (var offset in skipOffsets)
            {
                var t = top.transform;
                if (!top.TryAim(new Ray(t.position + t.right * offset + Vector3.up * above, Vector3.down), above * 2f, 0f, 0, out var aim) || !aim.Valid || aim.Hole >= 0) continue;
                top.Apply(aim);
                FindSlot();
                return;
            }
        }
    }
}
