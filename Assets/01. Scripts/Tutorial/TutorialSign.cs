// 튜토리얼 0단계(내 가게 간판 걸기). 테두리와 화살표로 가리킨 간판에 이름을 적게 한 뒤, 뒷문으로 가게에 들어가도록 뒷문에 화살표를 띄운다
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
        [Tooltip("이름을 적기 전에 화살표가 가리킬 간판 윗변 가운데.")]
        [SerializeField] private Transform signMark;
        [Tooltip("이름을 적은 뒤 화살표가 가리킬 뒷문.")]
        [SerializeField] private Transform door;
        [Tooltip("이 안(월드 좌표)에 들어오면 가게에 들어온 것으로 본다.")]
        [SerializeField] private Bounds shopArea;
        [Tooltip("단계를 스킵할 때 플레이어가 설 가게 안 자리.")]
        [SerializeField] private Transform insidePoint;

        private readonly List<Goal> goals = new List<Goal>();

        // 간판은 뒷면이 뚫려 있어, 뒤에서 벽 너머로 테두리를 그리면 줄이 겹쳐 지저분하다.
        private bool InFront => Vector3.Dot(controller.transform.position - sign.transform.position, sign.ViewPoint.forward) < 0f;
        private bool Inside => shopArea.Contains(controller.transform.position);
        public override bool Finished => sign.Named && Inside;
        public override IReadOnlyList<Goal> Goals => goals;
        public override bool PulseFetch => true;

        public override void Check()
        {
            goals.Clear();
            goals.Add(One("tutorial.sign.row.name", sign.Named));
            goals.Add(One("tutorial.sign.row.enter", Finished));
            if (sign.Named) Mark(door, Loc.Get("tutorial.sign.door"), 0f);
            // 적는 동안에는 미리 보이는 글자를 가리지 않게 화살표와 테두리를 지운다.
            else if (sign.Editing) Mark(null, null, 0f);
            else
            {
                Mark(signMark, Loc.Get("tutorial.sign.mark"), 0f);
                if (InFront) SetFetch(sign.gameObject);
            }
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
