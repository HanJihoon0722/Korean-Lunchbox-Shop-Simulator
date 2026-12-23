// 가게 앞 간판. 가게 이름을 들고 글자로 보이며, 바라보고 사용 키를 누르면 이름 고치기 화면을 연다. 이름을 처음 적으면 불이 깜빡이며 켜진다
using System.Collections;
using Dosirak.Interaction;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace Dosirak.Shop
{
    public class ShopSign : MonoBehaviour, IInteractable, IInfoSource
    {
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.sign");
        [SerializeField] private SignEditor editor;
        [Tooltip("간판에 걸리는 가게 이름 글자. 칸에 맞춰 크기가 줄어든다.")]
        [SerializeField] private TMP_Text letters;
        [Tooltip("이름을 고치는 동안 카메라가 서는 자리. 앞 방향으로 간판을 바라본다.")]
        [SerializeField] private Transform viewPoint;
        [Tooltip("이름을 처음 적었을 때 불이 켜지고 꺼지는 시간(초). 꺼짐부터 번갈아 적는다.")]
        [SerializeField] private float[] flicker = { 0.15f, 0.07f, 0.12f, 0.05f, 0.2f };

        public Transform ViewPoint => viewPoint;
        // 걸어 둔 가게 이름. 아직 적지 않았으면 빈 글자.
        public string ShopName { get; private set; } = "";
        public bool Named => ShopName.Length > 0;
        public bool Editing => editor.IsOpen;

        public string UseLabel => Loc.Get("hint.editSign");

        private void Awake() => letters.text = "";

        public void Use() => editor.Open(this);

        public void Describe(InfoSheet sheet) => sheet.Title = Loc.Get(nameText);

        // 적는 동안 글자를 미리 보인다. 걸어 둔 이름은 그대로다.
        public void Preview(string text) => letters.text = text;

        public void SetName(string newName)
        {
            var first = !Named;
            ShopName = newName;
            letters.text = newName;
            if (first && flicker.Length > 0) StartCoroutine(LightUp());
        }

        private IEnumerator LightUp()
        {
            var on = false;
            foreach (var seconds in flicker)
            {
                letters.enabled = on;
                on = !on;
                yield return new WaitForSeconds(seconds);
            }
            letters.enabled = true;
        }
    }
}
