// 저장 칸 하나의 판. 가게 이름, 일차, 레벨, 돈, 별점, 마지막 저장 시각을 보이고, 이어하기(빈 칸이면 새로 시작)와 삭제 버튼을 둔다
using System;
using Dosirak.Shop;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Save
{
    public class SaveSlotCard : MonoBehaviour
    {
        [SerializeField] private TMP_Text slotText;
        [Tooltip("저장이 있을 때만 켜는 내용 묶음.")]
        [SerializeField] private GameObject filled;
        [SerializeField] private TMP_Text shopName;
        [SerializeField] private TMP_Text dayText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text ratingText;
        [SerializeField] private TMP_Text savedLabel;
        [SerializeField] private TMP_Text savedText;
        [Tooltip("비었거나 읽을 수 없을 때 가운데에 보이는 글.")]
        [SerializeField] private TMP_Text emptyText;
        [SerializeField] private Button playButton;
        [SerializeField] private TMP_Text playText;
        [SerializeField] private Button deleteButton;
        [SerializeField] private TMP_Text deleteText;
        [Tooltip("삭제를 한 번 눌렀을 때 버튼 밑에 뜨는 물음.")]
        [SerializeField] private TMP_Text deleteNote;
        [SerializeField] private Color deleteColor = new Color(0.89f, 0.86f, 0.81f);
        [SerializeField] private Color deleteTextColor = new Color(0.17f, 0.13f, 0.09f);
        [Tooltip("한 번 누른 뒤의 버튼 색과 글자 색.")]
        [SerializeField] private Color askedColor = new Color(0.85f, 0.24f, 0.18f);
        [SerializeField] private Color askedTextColor = Color.white;

        private int slot;
        private SaveData data;
        private bool deleteAsked;

        // 칸 번호와 저장(새로 시작이면 null)을 알린다.
        public event Action<int, SaveData> Chosen;

        private void Awake()
        {
            playButton.onClick.AddListener(() => Chosen?.Invoke(slot, data));
            deleteButton.onClick.AddListener(Delete);
        }

        public void Show(int index)
        {
            slot = index;
            data = SaveFiles.Read(slot);
            AskDelete(false);
            var broken = data == null && SaveFiles.Exists(slot);
            slotText.text = Loc.Get("save.slot", slot + 1);
            filled.SetActive(data != null);
            emptyText.gameObject.SetActive(data == null);
            emptyText.text = Loc.Get(broken ? "save.broken" : "save.empty");
            // 읽을 수 없는 저장은 지워야 그 칸을 다시 쓴다.
            playButton.interactable = !broken;
            playText.text = Loc.Get(data != null ? "save.continue" : "save.new");
            deleteButton.gameObject.SetActive(data != null || broken);
            deleteText.text = Loc.Get("save.delete");
            if (data == null) return;
            shopName.text = data.shopName;
            savedLabel.text = Loc.Get("save.labelTime");
            dayText.text = Loc.Get("save.day", data.day);
            levelText.text = Loc.Get("hud.level", data.level);
            moneyText.text = Wallet.Format(data.money);
            ratingText.text = Loc.Get("save.rating", data.rating.ToString("0.00"));
            var time = new DateTime(data.savedAt);
            savedText.text = Loc.Get("save.time", time.Year, time.Month, time.Day, time.Hour, time.Minute);
        }

        // 물어보는 동안 버튼이 빨개지고 밑에 물음이 뜬다.
        private void AskDelete(bool asked)
        {
            deleteAsked = asked;
            deleteButton.image.color = asked ? askedColor : deleteColor;
            deleteText.color = asked ? askedTextColor : deleteTextColor;
            deleteNote.gameObject.SetActive(asked);
            deleteNote.text = Loc.Get("save.deleteAgain");
        }

        // 한 번 더 눌러야 지운다.
        private void Delete()
        {
            if (!deleteAsked)
            {
                AskDelete(true);
                return;
            }
            SaveFiles.Delete(slot);
            Show(slot);
        }
    }
}
