// 튜토리얼 패널 하나(화면 오른쪽 위, PC 바탕화면 오른쪽)를 그리고 페이드로 보이고 숨기는 컴포넌트
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Dosirak.Tutorial
{
    [RequireComponent(typeof(CanvasGroup))]
    public class TutorialPanelView : MonoBehaviour
    {
        // 할 일 줄 하나. 글과 끝났는지.
        public struct Row
        {
            public string Text;
            public bool Done;
            // 글의 첫 글자가 키 이름이라 키 모양 배경을 깐다.
            public bool Key;
        }

        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descText;
        [Tooltip("할 일 줄의 본. 꺼 둔 채로 두고 복제한다. 자식 \"칸/체크\"(체크 표시), \"키\"(글 뒤에 까는 키 배경, 꺼 둔다), \"글\"(TMP)을 가진다.")]
        [SerializeField] private GameObject rowTemplate;
        [SerializeField] private Color rowColor = new Color(0.17f, 0.13f, 0.09f);
        [SerializeField] private Color doneRowColor = new Color(0.62f, 0.56f, 0.48f);
        [SerializeField] private float fadeSeconds = 0.25f;

        private CanvasGroup group;
        private readonly List<GameObject> rows = new List<GameObject>();
        // 켜 둔 키 배경과 그 줄의 글.
        private readonly List<(RectTransform cap, TMP_Text label)> keys = new List<(RectTransform, TMP_Text)>();
        private bool shown = true;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;
            rowTemplate.SetActive(false);
        }

        public void SetText(string title, string desc)
        {
            titleText.text = title;
            descText.text = desc;
        }

        public void SetRows(IReadOnlyList<Row> list)
        {
            // Destroy는 프레임 끝에 지우므로 먼저 꺼서 배치에서 바로 빠지게 한다.
            foreach (var row in rows)
            {
                row.SetActive(false);
                Destroy(row);
            }
            rows.Clear();
            keys.Clear();
            foreach (var r in list)
            {
                var row = Instantiate(rowTemplate, rowTemplate.transform.parent);
                row.SetActive(true);
                row.transform.Find("칸/체크").gameObject.SetActive(r.Done);
                var label = row.transform.Find("글").GetComponent<TMP_Text>();
                label.text = r.Text;
                label.color = r.Done ? doneRowColor : rowColor;
                rows.Add(row);
                if (r.Key) keys.Add(((RectTransform)row.transform.Find("키"), label));
            }
        }

        // 키 배경을 글의 첫 글자 가운데에 맞춘다. 글자 자리가 정해진 뒤에 켠다.
        private void LateUpdate()
        {
            foreach (var (cap, label) in keys)
            {
                if (label.textInfo.characterCount == 0) continue;
                var first = label.textInfo.characterInfo[0];
                cap.position = label.transform.TransformPoint((first.bottomLeft + first.topRight) * 0.5f);
                if (!cap.gameObject.activeSelf) cap.gameObject.SetActive(true);
            }
        }

        // instant면 페이드 없이 바로 바꾼다.
        public void SetShown(bool show, bool instant = false)
        {
            shown = show;
            if (instant) group.alpha = show ? 1f : 0f;
        }

        // 배속(timeScale)과 상관없이 같은 빠르기로 바뀐다.
        private void Update()
        {
            var target = shown ? 1f : 0f;
            if (Mathf.Approximately(group.alpha, target)) return;
            group.alpha = Mathf.MoveTowards(group.alpha, target, fadeSeconds > 0f ? Time.unscaledDeltaTime / fadeSeconds : 1f);
        }
    }
}
