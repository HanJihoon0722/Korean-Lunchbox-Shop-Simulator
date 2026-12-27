// 데모의 끝 화면. 첫 스토리 단체 배달의 정산을 닫으면 나오고, 앞으로 나올 메뉴를 보여 준 뒤 메인 화면으로 보낸다
using Dosirak.Data;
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
        [Tooltip("앞으로 나올 메뉴. 아래 칸과 순서가 같다.")]
        [SerializeField] private MenuData[] menus;
        [SerializeField] private RawImage[] menuIcons;
        [SerializeField] private TMP_Text[] menuNames;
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
            titleButtonText.text = Loc.Get("pause.toTitle");
            for (var i = 0; i < menus.Length; i++)
            {
                menuIcons[i].texture = menus[i].Icon;
                menuNames[i].text = menus[i].DisplayName;
            }
            panel.SetActive(true);
        }
    }
}
