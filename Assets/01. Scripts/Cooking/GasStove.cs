// 가스 화구 몸체. 불을 켜 둔 채 퇴근하면 다음 날 아침 튀김기처럼 불이 나고, 소화기로 끌 때까지 화구를 쓸 수 없다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.Localization;

namespace Dosirak.Cooking
{
    public class GasStove : MonoBehaviour, IInfoSource
    {
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.gasStove");
        [SerializeField] private StoveBurner[] burners;
        [Tooltip("켜 둔 채 퇴근하면 나는 불과 불이 나는 자리.")]
        [SerializeField] private FryerFire firePrefab;
        [SerializeField] private Transform firePoint;

        private FryerFire fire;

        public bool Burning => fire != null && fire.Burning;

        // 켜 둔 채 퇴근했으면 불이 난다. 화구는 이때 모두 꺼진다.
        public void BurnIfLeftOn()
        {
            if (System.Array.Exists(burners, b => b.On)) Ignite();
        }

        // 개발자 패널의 하루 스킵. 다음 날 불이 나지 않게 모두 끈다.
        public void TurnOff()
        {
            foreach (var burner in burners) burner.SetOn(false);
        }

        public void Restore(bool burning)
        {
            if (burning) Ignite();
        }

        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get(nameText);
            if (Burning) sheet.Note = Loc.Get("fryer.burning");
        }

        private void Ignite()
        {
            TurnOff();
            fire = Instantiate(firePrefab, firePoint);
        }
    }
}
