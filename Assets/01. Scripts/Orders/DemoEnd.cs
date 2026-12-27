// 마지막 장면. 첫 스토리 단체 배달의 정산을 닫으면 나오고, 앞으로 넓혀 갈 내용을 소개한 뒤 메인 화면으로 보낸다
using Dosirak.Save;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    public class DemoEnd : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text body;
        [Tooltip("앞으로 넓혀 갈 내용의 제목. 글은 demo.plan1, demo.plan2 순서로 읽는다.")]
        [SerializeField] private TMP_Text[] planTitles;
        [Tooltip("앞으로 넓혀 갈 내용의 설명. 글은 demo.plan1.body 순서로 읽는다.")]
        [SerializeField] private TMP_Text[] planBodies;
        [SerializeField] private TMP_Text thanks;
        [SerializeField] private Button titleButton;
        [SerializeField] private TMP_Text titleButtonText;
        [SerializeField] private MainMenu mainMenu;

        private void Awake()
        {
            panel.SetActive(false);
            titleButton.onClick.AddListener(mainMenu.ReturnToTitle);
        }

        public void Show()
        {
            title.text = Loc.Get("demo.title");
            body.text = Loc.Get("demo.body");
            thanks.text = Loc.Get("demo.thanks");
            titleButtonText.text = Loc.Get("pause.toTitle");
            for (var i = 0; i < planTitles.Length; i++)
            {
                planTitles[i].text = Loc.Get("demo.plan" + (i + 1));
                planBodies[i].text = Loc.Get("demo.plan" + (i + 1) + ".body");
            }
            panel.SetActive(true);
        }
    }
}
