// 일회용 보울. 주걱으로 밥을 담고, 밥이 있으면 썬 치킨과 계란지단을 순서 없이 하나씩 얹는다
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class RiceBowl : MonoBehaviour, IItemReceiver
    {
        [Tooltip("밥을 담으면 켜지는 밥 모양. 원점이 보울 바닥이다.")]
        [SerializeField] private GameObject rice;
        [SerializeField] private ItemData chickenKind;
        [SerializeField] private ItemData jidanKind;
        [Tooltip("얹은 썬 치킨이 놓이는 자리(보울 로컬 m)와 회전(도), 크기 배율.")]
        [SerializeField] private Vector3 chickenPosition = new Vector3(0f, 0.036f, 0f);
        [SerializeField] private Vector3 chickenEuler;
        [SerializeField] private float chickenScale = 0.8f;
        [Tooltip("얹은 계란지단이 놓이는 자리(보울 로컬 m)와 회전(도), 크기 배율.")]
        [SerializeField] private Vector3 jidanPosition = new Vector3(0f, 0.032f, 0f);
        [SerializeField] private Vector3 jidanEuler;
        [SerializeField] private float jidanScale = 0.8f;

        private TrayNest nest;
        private Item chicken;
        private Item jidan;
        // 담긴 밥(쌀 기준 g). 밥 무게는 두 배다.
        private int riceGrams;

        public bool IsEmpty => riceGrams <= 0 && chicken == null && jidan == null;
        // 다른 보울이 위에 겹친 보울에는 담지 않는다.
        public bool CanAddRice => riceGrams <= 0 && (nest == null || !nest.HasUpper);

        private void Awake()
        {
            nest = GetComponent<TrayNest>();
            rice.SetActive(false);
        }

        public void AddRice(int grams)
        {
            riceGrams = grams;
            rice.SetActive(true);
        }

        public bool CanReceive(Item item) =>
            riceGrams > 0 && item.IsPiece
            && ((item.Data == chickenKind && chicken == null) || (item.Data == jidanKind && jidan == null));

        public void Receive(Item item)
        {
            var isChicken = item.Data == chickenKind;
            item.PutInto(transform, isChicken ? chickenPosition : jidanPosition);
            item.transform.localRotation = Quaternion.Euler(isChicken ? chickenEuler : jidanEuler);
            item.transform.localScale = Vector3.one * (isChicken ? chickenScale : jidanScale);
            if (isChicken) chicken = item;
            else jidan = item;
        }

        public void Describe(InfoSheet sheet)
        {
            if (IsEmpty) return;
            sheet.AddRow(null, Loc.Get("bowl.rice"), $"{riceGrams * 2:N0}g");
            if (jidan != null) sheet.AddRow(jidan.Data.Icon, jidan.Data.DisplayName);
            if (chicken != null) sheet.AddRow(chicken.Data.Icon, chicken.Data.DisplayName);
        }
    }
}
