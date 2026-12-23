// 튜토리얼 0단계(내 가게 간판 걸기). 간판에 이름을 적게 한 뒤, 뒷문으로 가게에 들어가도록 뒷문에 화살표를 띄운다
using System.Collections.Generic;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public class TutorialSign : TutorialTask
    {
        [SerializeField] private PlayerController controller;
        [SerializeField] private ShopSign sign;
        [Tooltip("이름을 적은 뒤 화살표가 가리킬 뒷문.")]
        [SerializeField] private Transform door;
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
            if (sign.Named) Mark(door, Loc.Get("tutorial.sign.door"), 0f);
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
