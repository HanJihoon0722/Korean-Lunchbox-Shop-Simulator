// 가게 앞 간판. 가게 이름을 들고 글자로 보이며, 바라보고 사용 키를 누르면 이름 고치기 화면을 연다. 이름을 처음 적으면 불이 깜빡이며 켜진다
using System.Collections;
using Dosirak.Data;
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
        [Tooltip("이름을 처음 적었을 때 불이 켜지고 꺼지는 시간(초). 꺼짐부터 번갈아 적는다. lightSound가 지직거리는 동안 켜지게 맞췄다.")]
        [SerializeField] private float[] flicker = { 0.16f, 0.11f, 0.16f, 0.25f, 0.23f, 0.14f, 0.19f, 0.15f, 0.07f };
        [Tooltip("깜빡이며 켜질 때 나는 네온 소리.")]
        [SerializeField] private SoundData lightSound;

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

        // 저장을 불러올 때는 lightUp을 꺼 깜빡임과 소리 없이 켜진 채로 둔다.
        public void SetName(string newName, bool lightUp = true)
        {
            var first = !Named;
            ShopName = newName;
            letters.text = newName;
            if (first && lightUp && flicker.Length > 0) StartCoroutine(LightUp());
        }

        private IEnumerator LightUp()
        {
            if (lightSound != null) lightSound.Play(transform.position);
            var on = false;
            // 프레임마다 생기는 오차가 쌓여 소리와 어긋나지 않게 시작한 때부터 잰다.
            var until = Time.time;
            foreach (var seconds in flicker)
            {
                letters.enabled = on;
                on = !on;
                until += seconds;
                while (Time.time < until) yield return null;
            }
            letters.enabled = true;
        }
    }
}
