// 한 번 누르면 빨개지며 되묻고 한 번 더 눌러야 실행되는 버튼(저장 삭제, 메인 메뉴, 게임 종료)의 색을 바꾸는 컴포넌트
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Save
{
    [RequireComponent(typeof(Button))]
    public class AskButton : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [Tooltip("되묻는 동안의 버튼 색. 마우스를 올리고 누를 때의 색도 함께 정한다.")]
        [SerializeField] private ColorBlock askedColors = ColorBlock.defaultColorBlock;
        [SerializeField] private Color askedTextColor = Color.white;

        private Button button;
        private ColorBlock normalColors;
        private Color normalImage;
        private Color normalText;
        private bool asked;

        public bool Asked
        {
            get => asked;
            set
            {
                if (button == null) Remember();
                asked = value;
                // 버튼 색은 그림 색에 곱해지므로, 되묻는 동안에는 그림을 희게 두어 빨간색이 그대로 나오게 한다.
                button.image.color = asked ? Color.white : normalImage;
                button.colors = asked ? askedColors : normalColors;
                text.color = asked ? askedTextColor : normalText;
            }
        }

        private void Remember()
        {
            button = GetComponent<Button>();
            normalColors = button.colors;
            normalImage = button.image.color;
            normalText = text.color;
        }
    }
}
