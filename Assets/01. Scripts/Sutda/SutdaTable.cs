// 섯다 한 자리의 진행. 판돈을 고르면 두 장씩 돌리고, 첫 장과 상대의 눈치를 본 뒤 갈지 죽을지 정해 돈을 주고받는다
using System.Collections;
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Orders;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Dosirak.Sutda
{
    public class SutdaTable : MonoBehaviour
    {
        private enum Choice { None, Go, Fold }

        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private Camera cam;
        [SerializeField] private Wallet wallet;
        [SerializeField] private BusinessDay day;
        [SerializeField] private SutdaGuide guide;

        [Header("판돈")]
        [Tooltip("고를 수 있는 판돈(원). 버튼 순서와 같다.")]
        [SerializeField] private int[] stakes = { 1000, 5000, 10000 };
        [Tooltip("하루에 칠 수 있는 판 수. 섯다가 장사보다 벌이가 되지 않게 묶는다.")]
        [SerializeField] private int handsPerDay = 5;

        [Header("상대의 눈치")]
        [Tooltip("상대 패가 이 순위 이상이면 센 패로 본다. 10보다 작은 값은 끝수다.")]
        [SerializeField] private int strongRank = 8;
        [Tooltip("센 패일 때 자신 있는 말을 할 확률.")]
        [SerializeField, Range(0f, 1f)] private float strongShown = 0.75f;
        [Tooltip("약한 패일 때 허세로 자신 있는 말을 할 확률.")]
        [SerializeField, Range(0f, 1f)] private float bluff = 0.12f;
        [Tooltip("약한 패일 때 앓는 소리를 할 확률.")]
        [SerializeField, Range(0f, 1f)] private float weakShown = 0.6f;

        [Header("자리")]
        [Tooltip("치는 동안 카메라가 서는 자리. 앞 방향으로 모포를 본다.")]
        [SerializeField] private Transform viewPoint;
        [SerializeField] private float moveSeconds = 0.6f;
        [Tooltip("나눠 주기 전 패가 쌓인 자리.")]
        [SerializeField] private Transform deck;
        [Tooltip("내 패 두 자리와 상대 패 두 자리.")]
        [SerializeField] private Transform[] mySpots;
        [SerializeField] private Transform[] theirSpots;
        [SerializeField] private SutdaCard cardPrefab;
        [SerializeField] private float dealSeconds = 0.28f;
        [SerializeField] private float flipSeconds = 0.35f;
        [SerializeField] private float arc = 0.09f;
        [Tooltip("상대가 패를 보거나 결과가 나온 뒤 잠깐 쉬는 시간(초).")]
        [SerializeField] private float pause = 0.7f;
        [SerializeField] private SoundData cardSound;

        [Header("화면")]
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text line;
        [SerializeField] private GameObject resultPlate;
        [SerializeField] private TMP_Text result;
        [SerializeField] private TMP_Text myHand;
        [SerializeField] private TMP_Text theirHand;
        [SerializeField] private TMP_Text prompt;
        [SerializeField] private Button[] stakeButtons;
        [SerializeField] private Button goButton;
        [SerializeField] private Button foldButton;
        [SerializeField] private Button guideButton;
        [SerializeField] private Button leaveButton;
        [SerializeField] private Color winColor = new Color(0.18f, 0.45f, 0.24f);
        [SerializeField] private Color loseColor = new Color(0.75f, 0.23f, 0.16f);
        [SerializeField] private Color drawColor = new Color(0.17f, 0.13f, 0.09f);

        private readonly List<SutdaCard> cards = new List<SutdaCard>();
        private InputAction closeMenu;
        private int picked;
        private Choice choice;
        private bool leaving;
        private bool open;
        private int playedDay;
        private int played;

        private int Left => handsPerDay - (playedDay == day.Day ? played : 0);

        private void Awake()
        {
            closeMenu = actions.FindActionMap("Player", true).FindAction("CloseMenu", true);
            for (var i = 0; i < stakeButtons.Length; i++)
            {
                var stake = stakes[i];
                stakeButtons[i].onClick.AddListener(() => picked = stake);
            }
            goButton.onClick.AddListener(() => choice = Choice.Go);
            foldButton.onClick.AddListener(() => choice = Choice.Fold);
            guideButton.onClick.AddListener(guide.Open);
            leaveButton.onClick.AddListener(() => leaving = true);
            root.SetActive(false);
        }

        public void Open()
        {
            if (open) return;
            open = true;
            controller.MenuOpen = true;
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            var eye = cam.transform;
            var localPosition = eye.localPosition;
            var localRotation = eye.localRotation;
            var home = new Pose(eye.position, eye.rotation);
            var view = new Pose(viewPoint.position, viewPoint.rotation);
            // 손에 든 것이 모포를 가리지 않게 치는 동안만 그리지 않는다.
            var mask = cam.cullingMask;
            cam.cullingMask = mask & ~(1 << LayerMask.NameToLayer(FixtureCarrier.HeldLayer));
            yield return Move(home, view);

            for (var i = 0; i < stakeButtons.Length; i++) Label(stakeButtons[i], Wallet.Format(stakes[i]));
            Label(goButton, Loc.Get("sutda.go"));
            Label(foldButton, Loc.Get("sutda.fold"));
            Label(guideButton, Loc.Get("sutda.guide"));
            Label(leaveButton, Loc.Get("sutda.leave"));
            resultPlate.SetActive(false);
            Show(myHand, "");
            Show(theirHand, "");
            root.SetActive(true);
            leaving = false;
            line.text = Loc.Get(Left > 0 ? "sutda.line.hello" : "sutda.line.enough");
            while (true)
            {
                yield return PickStake();
                if (leaving) break;
                yield return PlayHand(picked);
            }

            root.SetActive(false);
            Clear();
            yield return Move(view, home);
            eye.localPosition = localPosition;
            eye.localRotation = localRotation;
            cam.cullingMask = mask;
            controller.MenuOpen = false;
            open = false;
        }

        private IEnumerator PickStake()
        {
            picked = 0;
            leaving = false;
            ShowButtons(true, false);
            for (var i = 0; i < stakeButtons.Length; i++) stakeButtons[i].interactable = Left > 0 && wallet.Money >= stakes[i];
            prompt.text = Left > 0 ? Loc.Get("sutda.pickStake", Left) : Loc.Get("sutda.noMore");
            while (picked == 0 && !leaving)
            {
                if (!guide.IsOpen && closeMenu.WasPressedThisFrame()) leaving = true;
                yield return null;
            }
        }

        private IEnumerator PlayHand(int stake)
        {
            if (playedDay != day.Day) played = 0;
            playedDay = day.Day;
            played++;
            Clear();
            resultPlate.SetActive(false);
            Show(myHand, "");
            Show(theirHand, "");
            ShowButtons(false, false);
            prompt.text = Loc.Get("sutda.staked", Wallet.Format(stake));
            line.text = Loc.Get("sutda.line.deal");

            var draw = Draw(4);
            for (var i = 0; i < 4; i++) yield return Deal(draw[i], i % 2 == 0 ? mySpots[i / 2] : theirSpots[i / 2]);
            SutdaCard mineA = cards[0], theirsA = cards[1], mineB = cards[2], theirsB = cards[3];
            var mine = SutdaRules.Rank(mineA.Value, mineB.Value);
            var theirs = SutdaRules.Rank(theirsA.Value, theirsB.Value);

            yield return new WaitForSeconds(pause);
            line.text = Loc.Get(Tell(theirs));
            yield return Turn(mineA);
            Show(myHand, Loc.Get("sutda.firstCard", SutdaRules.Month(mineA.Value)));

            choice = Choice.None;
            ShowButtons(false, true);
            prompt.text = Loc.Get("sutda.choose", Wallet.Format(stake / 2));
            while (choice == Choice.None) yield return null;
            ShowButtons(false, false);
            prompt.text = "";

            if (choice == Choice.Fold)
            {
                Settle(stake / 2 - stake);
                line.text = Loc.Get("sutda.line.fold");
                yield break;
            }
            yield return Turn(mineB);
            Show(myHand, SutdaRules.Name(mine));
            yield return new WaitForSeconds(pause);
            yield return Turn(theirsA);
            yield return Turn(theirsB);
            Show(theirHand, SutdaRules.Name(theirs));
            yield return new WaitForSeconds(pause * 0.5f);
            Settle(mine > theirs ? stake : mine < theirs ? -stake : 0);
            line.text = Loc.Get(mine > theirs ? "sutda.line.lose" : mine < theirs ? "sutda.line.win" : "sutda.line.draw");
        }

        // 판이 끝났을 때 딴 돈이나 잃은 돈만 주고받는다. 정산의 매출과 지출이 부풀지 않게 한다.
        private void Settle(int amount)
        {
            if (amount > 0) wallet.Earn(amount);
            else if (amount < 0) wallet.TrySpend(-amount);
            result.text = amount > 0 ? Loc.Get("sutda.won", Wallet.Format(amount)) : amount < 0 ? Loc.Get("sutda.lost", Wallet.Format(-amount)) : Loc.Get("sutda.draw");
            result.color = amount > 0 ? winColor : amount < 0 ? loseColor : drawColor;
            resultPlate.SetActive(true);
        }

        // 상대가 두 장을 다 보고 하는 말. 센 패는 대체로 티가 나고 약한 패는 가끔 허세를 부린다.
        private string Tell(int rank)
        {
            var roll = Random.value;
            var strong = rank >= strongRank;
            if (roll < (strong ? strongShown : bluff)) return "sutda.line.strong" + Random.Range(1, 3);
            if (!strong && roll < bluff + weakShown) return "sutda.line.weak" + Random.Range(1, 3);
            return "sutda.line.calm";
        }

        private static List<int> Draw(int count)
        {
            var pile = new List<int>();
            for (var i = 0; i < SutdaRules.DeckSize; i++) pile.Add(i);
            var draw = new List<int>();
            for (var i = 0; i < count; i++)
            {
                var pick = Random.Range(0, pile.Count);
                draw.Add(pile[pick]);
                pile.RemoveAt(pick);
            }
            return draw;
        }

        // 뒤집힌 채로 날아가 놓인다.
        private IEnumerator Deal(int value, Transform spot)
        {
            var down = Quaternion.AngleAxis(180f, Vector3.forward);
            var card = Instantiate(cardPrefab, deck.position, deck.rotation * down, deck.parent);
            card.Set(value);
            cards.Add(card);
            yield return card.Fly(spot.position, spot.rotation * Quaternion.Euler(0f, Random.Range(-5f, 5f), 0f) * down, dealSeconds, arc);
            if (cardSound != null) cardSound.Play(spot.position);
        }

        private IEnumerator Turn(SutdaCard card)
        {
            yield return card.Flip(flipSeconds, arc);
            if (cardSound != null) cardSound.Play(card.transform.position);
        }

        private void Clear()
        {
            foreach (var card in cards) Destroy(card.gameObject);
            cards.Clear();
        }

        private void ShowButtons(bool betting, bool choosing)
        {
            foreach (var button in stakeButtons) button.gameObject.SetActive(betting);
            leaveButton.gameObject.SetActive(betting);
            goButton.gameObject.SetActive(choosing);
            foldButton.gameObject.SetActive(choosing);
        }

        // 글자가 없으면 글자를 받치는 종이도 숨긴다.
        private static void Show(TMP_Text text, string value)
        {
            text.text = value;
            text.transform.parent.gameObject.SetActive(value.Length > 0);
        }

        private static void Label(Button button, string text) => button.GetComponentInChildren<TMP_Text>(true).text = text;

        private IEnumerator Move(Pose from, Pose to)
        {
            for (var t = 0f; t < 1f; t += Time.deltaTime / moveSeconds)
            {
                var s = Mathf.SmoothStep(0f, 1f, t);
                cam.transform.SetPositionAndRotation(Vector3.Lerp(from.position, to.position, s), Quaternion.Slerp(from.rotation, to.rotation, s));
                yield return null;
            }
            cam.transform.SetPositionAndRotation(to.position, to.rotation);
        }
    }
}
