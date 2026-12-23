// 튜토리얼 0단계(내 가게 간판 걸기). 간판에 이름을 적게 한 뒤, 골목과 뒷마당을 지나 뒷문으로 가게에 들어가도록 자리마다 화살표를 옮겨 준다
using System.Collections.Generic;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dosirak.Tutorial
{
    public class TutorialSign : TutorialTask
    {
        // 플레이어가 area에 있으면 target을 가리킨다.
        [System.Serializable]
        private class Leg
        {
            public Bounds area;
            public Transform target;
            public string textKey;
        }

        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private ShopSign sign;
        [Tooltip("간판 화살표가 가리킬 자리.")]
        [SerializeField] private Transform signTarget;
        [Tooltip("뒷문까지 가는 길. 위에서부터 플레이어가 있는 구역의 자리를 가리킨다.")]
        [SerializeField] private List<Leg> legs = new List<Leg>();
        [Tooltip("이 안(월드 좌표)에 들어오면 가게에 들어온 것으로 본다.")]
        [SerializeField] private Bounds shopArea;
        [Tooltip("단계를 스킵할 때 플레이어가 설 가게 안 자리.")]
        [SerializeField] private Transform insidePoint;

        private readonly List<Goal> goals = new List<Goal>();

        private bool Inside => shopArea.Contains(controller.transform.position);
        public override bool Finished => sign.Named && Inside;
        public override IReadOnlyList<Goal> Goals => goals;

        public override void Check()
        {
            goals.Clear();
            goals.Add(One("tutorial.sign.row.name", sign.Named));
            goals.Add(One("tutorial.sign.row.enter", Finished));
            if (!sign.Named)
            {
                Mark(signTarget, KeyText(actions, "tutorial.sign.marker", "Use"), 0f);
                return;
            }
            var at = controller.transform.position;
            var leg = legs.Find(l => l.area.Contains(at));
            if (leg != null) Mark(leg.target, Loc.Get(leg.textKey), 0f);
            else Mark(null, null, 0f);
        }

        public override void Complete()
        {
            NameIfEmpty();
            if (!Inside) controller.Teleport(insidePoint.position, insidePoint.eulerAngles.y);
        }

        // 이름을 적지 않고 튜토리얼을 건너뛰면 기본 이름을 건다.
        public void NameIfEmpty()
        {
            if (!sign.Named) sign.SetName(Loc.Get("sign.defaultName"));
        }
    }
}
