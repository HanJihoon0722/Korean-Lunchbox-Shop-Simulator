// 조준점 오른쪽에 뜨는 설명 패널. 맨 위 조작 안내 칩, 주문 전표 모양 종이(이름, 눈송이, 내용물, 메모, 게이지), 오른쪽 체온계를 그린다
using System.Collections.Generic;
using System.Text;
using Dosirak.Cooking;
using Dosirak.Interaction;
using Dosirak.Orders;
using Dosirak.Placement;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Dosirak.Player
{
    // 무엇을 보일지는 대상(IInfoSource)과 PlayerInteractor.Hints가 정하고, 이 패널은 그리기만 한다.
    public class InfoPanel : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private PlayerController controller;
        [SerializeField] private GameObject panel;
        [Tooltip("스토리 배달. 배달할 건물에 가 있는 동안에는 손에 든 것의 설명을 띄우지 않는다. 비우면 늘 띄운다.")]
        [SerializeField] private StoryTrip trip;
        [Header("조작 안내 칩")]
        [SerializeField] private GameObject hintRow;
        [Tooltip("칩을 옆으로 늘어놓는 최대 폭(캔버스 단위). 넘으면 다음 줄로 내린다. 오른쪽 위 튜토리얼 패널에 가리지 않는 폭이다.")]
        [SerializeField] private float hintRowWidth = 440f;
        [Tooltip("한 줄 안에서 칩 사이 간격.")]
        [SerializeField] private float hintSpacing = 8f;
        [Tooltip("칩 본. 자식 \"입력\"(가로 묶음)과 \"문구\"(TMP)를 가진다. 꺼 둔 채로 두고 복제해 쓴다.")]
        [SerializeField] private GameObject hintTemplate;
        [Tooltip("마우스 버튼 그림 본(Image). 누를 버튼에 맞춰 그림을 바꾼다. 마우스와 키 본은 길게 누를 때 켜는 자식 \"고리\"를 가진다.")]
        [SerializeField] private Image mouseGlyph;
        [Tooltip("키보드 키 본. 사각 키 그림(Image)에 글자(TMP 자식)를 넣는다.")]
        [SerializeField] private Image keyGlyph;
        [SerializeField] private Sprite mouseLeft;
        [SerializeField] private Sprite mouseRight;
        [Tooltip("휠을 굴리는 동작에 붙이는 마우스 그림.")]
        [SerializeField] private Sprite mouseWheel;
        [Header("전표")]
        [SerializeField] private GameObject paper;
        [SerializeField] private TMP_Text title;
        [Tooltip("이름 줄 오른쪽 끝의 개수. 이름보다 작은 글씨다.")]
        [SerializeField] private TMP_Text count;
        [SerializeField] private GameObject coldMark;
        [Tooltip("내용물 줄 본. 자식 \"아이콘\"(RawImage), \"이름\", \"값\"(TMP)을 가진다.")]
        [SerializeField] private GameObject rowTemplate;
        [SerializeField] private GameObject divider;
        [SerializeField] private TMP_Text note;
        [Header("쓸 수 없는 대상")]
        [Tooltip("지금 쓸 수 없는 대상(영업 전의 차량 등)을 볼 때 패널 전체의 불투명도.")]
        [SerializeField] private float disabledAlpha = 0.6f;
        [Tooltip("쓸 수 없는 이유 메모의 글씨 색.")]
        [SerializeField] private Color disabledNoteColor = new Color(0.8f, 0.2f, 0.15f);
        [Header("게이지")]
        [SerializeField] private GameObject gaugeGroup;
        [SerializeField] private TMP_Text gaugeName;
        [Tooltip("게이지 막대의 세 구간. 덜 익음(연한 노랑), 잘 익음(주황 갈색), 탐(검붉은색). 색은 각 Image에서 정한다.")]
        [SerializeField] private RectTransform rawZone;
        [SerializeField] private RectTransform goodZone;
        [SerializeField] private RectTransform burntZone;
        [Tooltip("아직 차지 않은 부분을 어둡게 덮는 판. 진행률부터 끝까지 덮어, 덮인 곳도 구간 색이 흐리게 보인다.")]
        [SerializeField] private RectTransform gaugeCover;
        [SerializeField] private RectTransform goodLine;
        [SerializeField] private RectTransform burntLine;
        [SerializeField] private TMP_Text gaugeText;
        [Tooltip("진행률 글씨가 밝은 구간 위에 올라가는 진행률. 이보다 차면 글씨를 어둡게, 덜 차면 밝게 쓴다.")]
        [SerializeField] private float gaugeTextFlip = 0.12f;
        [SerializeField] private Color gaugeTextOnFill = new Color(0.17f, 0.13f, 0.09f);
        [SerializeField] private Color gaugeTextOnCover = new Color(0.96f, 0.93f, 0.87f);
        [Tooltip("기름 게이지의 두 구간 색. 깨끗한 기름(뒤 구간)과 거의 다 쓴 기름(앞 구간).")]
        [SerializeField] private Color oilCleanColor = new Color(0.96f, 0.8f, 0.36f);
        [SerializeField] private Color oilDirtyColor = new Color(0.55f, 0.29f, 0.09f);
        [Header("체온계")]
        [SerializeField] private GameObject thermometer;
        [Tooltip("Filled Vertical, 아래에서 위로 찬다.")]
        [SerializeField] private Image thermoFill;
        [SerializeField] private TMP_Text thermoText;
        [SerializeField] private Color frozenColor = new Color(0.3f, 0.6f, 0.95f);
        [SerializeField] private Color normalColor = new Color(0.17f, 0.13f, 0.09f);

        // 채우면 조준한 것과 상관없이 이 물건의 설명만 보인다(튜토리얼 알림). 조작 안내는 조준한 것의 것이라 함께 숨긴다.
        public Item Forced { get; set; }
        public RectTransform Thermometer => (RectTransform)thermometer.transform;

        private static readonly ActionHint[] noHints = new ActionHint[0];
        private readonly InfoSheet sheet = new InfoSheet();
        private readonly List<GameObject> rows = new List<GameObject>();
        [Tooltip("길게 누르기 고리를 두른 그림 둘이 나란히 있을 때 둘 사이 간격.")]
        [SerializeField] private float holdSpacing = 20f;
        [Tooltip("길게 누르기 고리가 문구에 닿지 않게 그림과 문구 사이를 더 벌리는 거리.")]
        [SerializeField] private float holdLabelGap = 6f;
        private readonly List<GameObject> chips = new List<GameObject>();
        private readonly List<IInfoSource> found = new List<IInfoSource>();
        private readonly StringBuilder hintKey = new StringBuilder();
        private string shownHints = "";
        // 게이지 막대 하나를 이루는 부품. 둘째부터는 첫 막대를 복제해 만든다.
        private struct GaugeBar
        {
            public GameObject Root;
            public TMP_Text Name;
            public RectTransform Raw, Good, Burnt, Cover, GoodLine, BurntLine;
            public TMP_Text Text;
        }

        private readonly List<GaugeBar> bars = new List<GaugeBar>();
        private Color rawColor;
        private Color burntColor;
        private Color noteColor;
        private CanvasGroup panelGroup;

        private void Awake()
        {
            rawColor = rawZone.GetComponent<Image>().color;
            burntColor = burntZone.GetComponent<Image>().color;
            bars.Add(new GaugeBar
            {
                Root = gaugeGroup, Name = gaugeName, Raw = rawZone, Good = goodZone, Burnt = burntZone,
                Cover = gaugeCover, GoodLine = goodLine, BurntLine = burntLine, Text = gaugeText,
            });
            noteColor = note.color;
            panelGroup = panel.GetComponent<CanvasGroup>();
            if (panelGroup == null) panelGroup = panel.AddComponent<CanvasGroup>();
            panelGroup.blocksRaycasts = false;
            hintTemplate.SetActive(false);
            rowTemplate.SetActive(false);
            mouseGlyph.gameObject.SetActive(false);
            keyGlyph.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            var show = controller.IsActive && Fill();
            if (panel.activeSelf != show) panel.SetActive(show);
        }

        // 대상 설명이 있으면 안내와 함께, 안내만 있으면 안내만, 둘 다 없으면 손에 든 것의 설명을 보인다.
        // 내려놓기 실루엣이 떠 있을 때는 대상 설명이 없으면 안내와 함께 손에 든 것의 설명을 보인다.
        private bool Fill()
        {
            sheet.Clear();
            var forced = Forced != null;
            if (forced) Forced.Describe(sheet);
            else FindSource(interactor.Target)?.Describe(sheet);
            var hints = forced ? noHints : interactor.Hints;
            var away = trip != null && trip.Away;
            if (!away && sheet.IsEmpty && (hints.Count == 0 || interactor.ShowingPlacement)) Held()?.Describe(sheet);

            ShowHints(hints);
            var hasSheet = !sheet.IsEmpty;
            paper.SetActive(hasSheet);
            thermometer.SetActive(hasSheet && sheet.HasThermometer);
            if (hasSheet) ShowSheet();
            panelGroup.alpha = hasSheet && sheet.Disabled ? disabledAlpha : 1f;
            return hints.Count > 0 || hasSheet;
        }

        // 맞은 것에서 가장 가까운 설명 대상. 그 위에 걸린 물건까지 맡는 대상(튀김기 칸)이 있으면 그것.
        private IInfoSource FindSource(GameObject target)
        {
            if (target == null) return null;
            var source = target.GetComponentInParent<IInfoSource>();
            if (source == null) return null;
            // 인테리어 모드에서만 옮기는 가구의 이름표는 모드 밖에서는 보이지 않는다. 그 위에서 일하는 동안 쓸모없는 이름이 뜨지 않게 한다.
            if (source is NameLabel label && !interactor.InteriorMode && label.GetComponentInParent<Movable>() is Movable m && m.InteriorOnly) return null;
            for (var t = ((Component)source).transform.parent; t != null; t = t.parent)
            {
                t.GetComponents(found);
                foreach (var outer in found)
                    if (outer.CoversHeldItems) return outer;
            }
            return source;
        }

        private IInfoSource Held()
        {
            if (interactor.HeldWhole != null) return interactor.HeldWhole;
            var pieces = interactor.HeldPieces;
            return pieces.Count > 0 ? pieces[pieces.Count - 1] : null;
        }

        // 안내가 바뀐 프레임에만 칩을 다시 만든다.
        private void ShowHints(IReadOnlyList<ActionHint> hints)
        {
            hintKey.Clear();
            foreach (var h in hints) hintKey.Append(h.Action.name).Append(h.Alt?.name).Append(h.Hold).Append(h.Label).Append('|');
            var key = hintKey.ToString();
            hintRow.SetActive(hints.Count > 0);
            if (key == shownHints) return;
            shownHints = key;
            foreach (var chip in chips) Destroy(chip);
            chips.Clear();
            Transform line = null;
            var used = 0f;
            foreach (var h in hints)
            {
                if (line == null) line = AddHintLine();
                var chip = MakeChip(line, h);
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)chip.transform);
                var width = LayoutUtility.GetPreferredWidth((RectTransform)chip.transform);
                if (used > 0f && used + hintSpacing + width > hintRowWidth)
                {
                    line = AddHintLine();
                    chip.transform.SetParent(line, false);
                    used = 0f;
                }
                used += (used > 0f ? hintSpacing : 0f) + width;
            }
        }

        // 칩을 옆으로 늘어놓을 줄 하나. chips에 넣어 두어 안내가 바뀌면 칩째 지운다.
        private Transform AddHintLine()
        {
            var line = new GameObject("안내 줄", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            line.transform.SetParent(hintTemplate.transform.parent, false);
            var group = line.GetComponent<HorizontalLayoutGroup>();
            group.spacing = hintSpacing;
            group.childAlignment = TextAnchor.MiddleLeft;
            group.childForceExpandWidth = group.childForceExpandHeight = false;
            chips.Add(line);
            return line.transform;
        }

        // 조작 안내 칩 하나를 parent 아래에 만든다. 인테리어 모드 띠도 같은 칩을 쓴다.
        public GameObject MakeChip(Transform parent, ActionHint h)
        {
            var chip = Instantiate(hintTemplate, parent);
            chip.SetActive(true);
            var inputs = chip.transform.Find("입력");
            AddGlyph(inputs, h.Action, h.Hold);
            if (h.Alt != null) AddGlyph(inputs, h.Alt, h.Hold);
            // 길게 누르기 고리는 그림 밖으로 나오므로 두 그림을 더 벌린다.
            if (h.Hold && h.Alt != null) inputs.GetComponent<HorizontalLayoutGroup>().spacing = holdSpacing;
            if (h.Hold) chip.GetComponent<HorizontalLayoutGroup>().spacing += holdLabelGap;
            chip.transform.Find("문구").GetComponent<TMP_Text>().text = h.Label;
            return chip;
        }

        // 마우스 버튼이나 휠이면 그 자리만 빨간 마우스 그림을, 아니면 키 이름을 넣은 사각 키를 붙인다. 길게 누르는 것은 고리를 두른다.
        private void AddGlyph(Transform parent, InputAction action, bool hold)
        {
            var mouse = MouseButton(action);
            Image glyph;
            if (mouse != null)
            {
                glyph = Instantiate(mouseGlyph, parent);
                glyph.sprite = mouse;
            }
            else
            {
                glyph = Instantiate(keyGlyph, parent);
                glyph.GetComponentInChildren<TMP_Text>().text = action.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
            }
            glyph.transform.Find("고리").gameObject.SetActive(hold);
            glyph.gameObject.SetActive(true);
        }

        private Sprite MouseButton(InputAction action)
        {
            foreach (var binding in action.bindings)
            {
                if (binding.isComposite || binding.isPartOfComposite) continue;
                var path = binding.effectivePath;
                if (path == "<Mouse>/leftButton") return mouseLeft;
                if (path == "<Mouse>/rightButton") return mouseRight;
                if (path.StartsWith("<Mouse>/scroll") && mouseWheel != null) return mouseWheel;
            }
            return null;
        }

        private void ShowSheet()
        {
            title.text = sheet.Title;
            count.gameObject.SetActive(sheet.Count.Length > 0);
            count.text = sheet.Count;
            coldMark.SetActive(sheet.Cold);

            var list = sheet.Rows;
            while (rows.Count < list.Count)
            {
                var row = Instantiate(rowTemplate, rowTemplate.transform.parent);
                row.transform.SetSiblingIndex(rowTemplate.transform.GetSiblingIndex() + rows.Count + 1);
                rows.Add(row);
            }
            for (var i = 0; i < rows.Count; i++)
            {
                var on = i < list.Count;
                if (rows[i].activeSelf != on) rows[i].SetActive(on);
                if (!on) continue;
                var t = rows[i].transform;
                var icon = t.Find("아이콘").GetComponent<RawImage>();
                icon.texture = list[i].Icon;
                icon.enabled = list[i].Icon != null;
                t.Find("이름").GetComponent<TMP_Text>().text = list[i].Name;
                t.Find("값").GetComponent<TMP_Text>().text = list[i].Value;
            }

            note.gameObject.SetActive(sheet.Note.Length > 0);
            note.text = sheet.Note;
            note.color = sheet.Disabled ? disabledNoteColor : noteColor;
            divider.SetActive(list.Count > 0 || sheet.Note.Length > 0 || sheet.Gauges.Count > 0);

            while (bars.Count < sheet.Gauges.Count) bars.Add(CloneBar());
            for (var i = 0; i < bars.Count; i++)
            {
                var on = i < sheet.Gauges.Count;
                if (bars[i].Root.activeSelf != on) bars[i].Root.SetActive(on);
                if (on) ShowGauge(bars[i], sheet.Gauges[i]);
            }

            if (sheet.HasThermometer)
            {
                thermoFill.fillAmount = sheet.Temperature;
                thermoText.text = sheet.Frozen ? Loc.Get("thermo.frozen") : $"{Mathf.RoundToInt(sheet.Temperature * 100f)}%";
                thermoText.color = sheet.Frozen ? frozenColor : normalColor;
            }
        }

        private void ShowGauge(GaugeBar bar, InfoSheet.Gauge gauge)
        {
            bar.Name.text = gauge.Name;
            // 기름 게이지는 앞 구간(얼마 안 남음)을 어두운 색, 뒤 구간을 깨끗한 색으로 칠한다. 가운데 구간은 두 선이 겹쳐 사라진다.
            var oil = gauge.Kind == GaugeKind.Oil;
            bar.Raw.GetComponent<Image>().color = oil ? oilDirtyColor : rawColor;
            bar.Burnt.GetComponent<Image>().color = oil ? oilCleanColor : burntColor;
            SetSpan(bar.Raw, 0f, gauge.Marks.x);
            SetSpan(bar.Good, gauge.Marks.x, gauge.Marks.y);
            SetSpan(bar.Burnt, gauge.Marks.y, 1f);
            SetSpan(bar.Cover, gauge.Value, 1f);
            SetLine(bar.GoodLine, gauge.Marks.x);
            SetLine(bar.BurntLine, gauge.Marks.y);
            bar.Text.text = gauge.Text;
            // 기름 게이지의 글씨 자리는 늘 어두운 구간이라 밝게 쓴다.
            bar.Text.color = !oil && gauge.Value >= gaugeTextFlip ? gaugeTextOnFill : gaugeTextOnCover;
        }

        // 첫 막대를 바로 아래에 복제하고, 같은 자리의 부품을 찾아 잇는다.
        private GaugeBar CloneBar()
        {
            var root = Instantiate(gaugeGroup, gaugeGroup.transform.parent);
            root.transform.SetSiblingIndex(bars[bars.Count - 1].Root.transform.GetSiblingIndex() + 1);
            T Same<T>(T part) where T : Component
            {
                var path = new Stack<int>();
                for (var t = part.transform; t != gaugeGroup.transform; t = t.parent) path.Push(t.GetSiblingIndex());
                var at = root.transform;
                foreach (var index in path) at = at.GetChild(index);
                return at.GetComponent<T>();
            }
            return new GaugeBar
            {
                Root = root, Name = Same(gaugeName), Raw = Same(rawZone), Good = Same(goodZone), Burnt = Same(burntZone),
                Cover = Same(gaugeCover), GoodLine = Same(goodLine), BurntLine = Same(burntLine), Text = Same(gaugeText),
            };
        }

        // 막대의 from부터 to까지(0~1)를 채우도록 가로 앵커를 맞춘다.
        private static void SetSpan(RectTransform rect, float from, float to)
        {
            rect.anchorMin = new Vector2(from, 0f);
            rect.anchorMax = new Vector2(to, 1f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void SetLine(RectTransform line, float at)
        {
            line.anchorMin = new Vector2(at, 0f);
            line.anchorMax = new Vector2(at, 1f);
            line.anchoredPosition = Vector2.zero;
        }
    }
}
