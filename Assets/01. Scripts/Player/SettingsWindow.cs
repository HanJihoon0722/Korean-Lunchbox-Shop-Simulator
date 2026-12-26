// 설정 창. 위쪽 탭(오디오, 그래픽)으로 분류를 고르면 그 분류의 줄만 보인다. Esc 메뉴와 메인 화면이 함께 쓴다
using System;
using Dosirak.Audio;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Player
{
    public class SettingsWindow : MonoBehaviour
    {
        [Serializable]
        private struct Tab
        {
            public string labelKey;
            [Tooltip("고른 탭은 누를 수 없는 상태(Disabled 색)로 보인다.")]
            public Button button;
            public TMP_Text label;
            public GameObject page;
        }

        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text title;
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backText;
        [SerializeField] private Tab[] tabs;
        [SerializeField] private VolumeSettings volumes;
        [SerializeField] private GraphicsOptions graphics;

        public Button BackButton => backButton;
        public bool Shown => root.activeSelf;

        private void Awake()
        {
            root.SetActive(false);
            for (var i = 0; i < tabs.Length; i++)
            {
                var index = i;
                tabs[i].button.onClick.AddListener(() => Select(index));
            }
        }

        // backKey는 닫는 버튼의 글자다. Esc 메뉴로 돌아가면 뒤로, 메인 화면이면 닫기다.
        public void Show(string backKey)
        {
            root.SetActive(true);
            title.text = Loc.Get("pause.settings");
            backText.text = Loc.Get(backKey);
            foreach (var tab in tabs) tab.label.text = Loc.Get(tab.labelKey);
            volumes.RefreshTexts();
            graphics.RefreshTexts();
            Select(0);
        }

        // 음량은 움직이는 대로 바뀌므로 창을 닫을 때 저장한다. 그래픽은 적용 버튼을 누를 때 저장한다.
        public void Hide()
        {
            root.SetActive(false);
            PlayerPrefs.Save();
        }

        private void Select(int index)
        {
            for (var i = 0; i < tabs.Length; i++)
            {
                tabs[i].page.SetActive(i == index);
                tabs[i].button.interactable = i != index;
            }
        }
    }
}
