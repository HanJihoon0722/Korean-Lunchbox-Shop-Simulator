// 섯다 한 자리의 진행. 지폐를 얹어 판돈을 정하면 두 장씩 돌리고, 첫 장과 상대의 눈치를 본 뒤 갈지 죽을지 정해 돈을 주고받는다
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
        [Tooltip("얹을 수 있는 지폐(원). 버튼 순서와 같고, 작은 것부터 적는다.")]
        [SerializeField] private int[] notes = { 1000, 5000, 10000, 50000 };
        [Tooltip("한 판에 걸 수 있는 가장 큰 판돈(원).")]
        [SerializeField] private int maxStake = 300000;
        [Tooltip("모포에 놓이는 지폐의 최대 장수. 넘으면 큰 지폐로 바꿔 놓는다.")]
        [SerializeField] private int maxNotes = 30;
        [SerializeField] private SutdaNote notePrefab;
        [Tooltip("내 판돈과 상대 판돈이 쌓이는 자리.")]
        [SerializeField] private Transform myPile;
        [SerializeField] private Transform theirPile;
        [SerializeField] private float noteSeconds = 0.25f;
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
        [SerializeField] private float arc = 0.09f;
        [Tooltip("상대가 패를 보거나 결과가 나온 뒤 잠깐 쉬는 시간(초).")]
        [SerializeField] private float pause = 0.7f;
        [SerializeField] private SoundData cardSound;

        [Header("손에 든 패")]
        [Tooltip("내 패를 들고 보는 자리. 카메라 앞에 있고, 위 방향이 패의 앞면이다.")]
        [SerializeField] private Transform myHold;
        [Tooltip("상대의 손에 붙은 자리.")]
        [SerializeField] private Transform theirHold;
        [Tooltip("모포에 놓인 크기에 곱하는 값.")]
        [SerializeField] private float mySize = 0.72f;
        [SerializeField] private float theirSize = 0.42f;
        [SerializeField] private float liftSeconds = 0.45f;
        [Tooltip("뒷장을 쪼아 보는 시간(초)과 밀어내는 거리(m), 기울이는 각도.")]
        [SerializeField] private float peekSeconds = 2.2f;
        [SerializeField] private float peekShift = 0.115f;
        [SerializeField] private float peekAngle = 9f;
        [Tooltip("패를 모포에 내리치는 시간(초).")]
        [SerializeField] private float slapSeconds = 0.16f;
        [SerializeField] private Animator dealer;
        [SerializeField] private string holdParameter = "Hold";

        [Header("화면")]
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text line;
        [SerializeField] private GameObject resultPlate;
        [SerializeField] private TMP_Text result;
        [SerializeField] private TMP_Text myHand;
        [SerializeField] private TMP_Text theirHand;
        [SerializeField] private TMP_Text prompt;
        [SerializeField] private Button[] noteButtons;
        [SerializeField] private Button clearButton;
        [SerializeField] private Button betButton;
        [SerializeField] private Button goButton;
        [SerializeField] private Button foldButton;
        [SerializeField] private Button guideButton;
        [SerializeField] private Button leaveButton;
        [SerializeField] private Color winColor = new Color(0.18f, 0.45f, 0.24f);
        [SerializeField] private Color loseColor = new Color(0.75f, 0.23f, 0.16f);
        [SerializeField] private Color drawColor = new Color(0.17f, 0.13f, 0.09f);

        private readonly List<SutdaCard> cards = new List<SutdaCard>();
        private readonly List<SutdaNote> myNotes = new List<SutdaNote>();
        private readonly List<SutdaNote> theirNotes = new List<SutdaNote>();
        private InputAction closeMenu;
        private int bet;
        private bool placed;
        private Choice choice;
        private bool leaving;
        private bool open;
        private int playedDay;
        private int played;

        private int Limit => Mathf.Min(maxStake, wallet.Money);
        private int Left => handsPerDay - (playedDay == day.Day ? played : 0);

        private void Awake()
        {
            closeMenu = actions.FindActionMap("Player", true).FindAction("CloseMenu", true);
            for (var i = 0; i < noteButtons.Length; i++)
            {
                var note = i;
                noteButtons[i].onClick.AddListener(() => AddNote(note));
            }
            clearButton.onClick.AddListener(ClearBet);
            betButton.onClick.AddListener(() => placed = true);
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

            for (var i = 0; i < noteButtons.Length; i++) Label(noteButtons[i], Wallet.Format(notes[i]));
            Label(clearButton, Loc.Get("sutda.clear"));
            Label(betButton, Loc.Get("sutda.bet"));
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
                yield return PlayHand(bet);
            }

            root.SetActive(false);
            Clear();
            ClearNotes(myNotes);
            ClearNotes(theirNotes);
            yield return Move(view, home);
            eye.localPosition = localPosition;
            eye.localRotation = localRotation;
            cam.cullingMask = mask;
            controller.MenuOpen = false;
            open = false;
        }

        private IEnumerator PickStake()
        {
            bet = 0;
            placed = false;
            leaving = false;
            ShowButtons(true, false);
            RefreshBet();
            while (!placed && !leaving)
            {
                if (!guide.IsOpen && closeMenu.WasPressedThisFrame()) leaving = true;
                yield return null;
            }
        }

        // 첫 지폐를 얹을 때 지난 판의 패와 돈을 치운다.
        private void AddNote(int index)
        {
            if (bet == 0) ResetTable();
            bet += notes[index];
            if (myNotes.Count < maxNotes) Drop(index);
            else Stack(myPile, myNotes, bet);
            RefreshBet();
        }

        private void ClearBet()
        {
            bet = 0;
            ClearNotes(myNotes);
            RefreshBet();
        }

        private void RefreshBet()
        {
            for (var i = 0; i < noteButtons.Length; i++) noteButtons[i].interactable = Left > 0 && bet + notes[i] <= Limit;
            clearButton.interactable = betButton.interactable = bet > 0;
            prompt.text = Left <= 0 ? Loc.Get("sutda.noMore") : bet == 0 ? Loc.Get("sutda.pickStake", Wallet.Format(maxStake), Left) : Loc.Get("sutda.staked", Wallet.Format(bet));
        }

        private void ResetTable()
        {
            Clear();
            ClearNotes(myNotes);
            ClearNotes(theirNotes);
            resultPlate.SetActive(false);
            Show(myHand, "");
            Show(theirHand, "");
        }

        private IEnumerator PlayHand(int stake)
        {
            if (playedDay != day.Day) played = 0;
            playedDay = day.Day;
            played++;
            ShowButtons(false, false);
            line.text = Loc.Get("sutda.line.deal");
            Stack(theirPile, theirNotes, stake);
            if (cardSound != null) cardSound.Play(theirPile.position);

            var draw = Draw(4);
            for (var i = 0; i < 4; i++) yield return Deal(draw[i], i % 2 == 0 ? mySpots[i / 2] : theirSpots[i / 2]);
            SutdaCard mineA = cards[0], theirsA = cards[1], mineB = cards[2], theirsB = cards[3];
            var mine = SutdaRules.Rank(mineA.Value, mineB.Value);
            var theirs = SutdaRules.Rank(theirsA.Value, theirsB.Value);

            // 상대가 두 장을 들어 보고, 나는 첫 장 뒤에 둘째 장을 겹쳐 든다.
            dealer.SetBool(holdParameter, true);
            StartCoroutine(theirsA.Fly(theirHold, Fan(0f), theirSize, liftSeconds, arc));
            StartCoroutine(theirsB.Fly(theirHold, Fan(1f), theirSize, liftSeconds, arc));
            StartCoroutine(mineB.Fly(myHold, Behind(0f), mySize, liftSeconds, 0f));
            yield return mineA.Fly(myHold, Pose.identity, mySize, liftSeconds, 0f);
            Show(myHand, Loc.Get("sutda.firstCard", SutdaRules.Month(mineA.Value)));
            yield return new WaitForSeconds(pause);
            line.text = Loc.Get(Tell(theirs));

            choice = Choice.None;
            ShowButtons(false, true);
            prompt.text = Loc.Get("sutda.choose", Wallet.Format(stake / 2));
            while (choice == Choice.None) yield return null;
            ShowButtons(false, false);
            prompt.text = Loc.Get("sutda.staked", Wallet.Format(stake));

            if (choice == Choice.Fold)
            {
                StartCoroutine(mineB.Fly(mySpots[1], new Pose(Vector3.zero, Down), 1f, dealSeconds, arc));
                yield return mineA.Fly(mySpots[0], new Pose(Vector3.zero, Down), 1f, dealSeconds, arc);
                dealer.SetBool(holdParameter, false);
                StartCoroutine(theirsA.Fly(theirSpots[0], new Pose(Vector3.zero, Down), 1f, dealSeconds, arc));
                yield return theirsB.Fly(theirSpots[1], new Pose(Vector3.zero, Down), 1f, dealSeconds, arc);
                line.text = Loc.Get("sutda.line.fold");
                yield return Take(-1, stake / 2);
                Settle(stake / 2 - stake);
                yield break;
            }

            yield return Peek(mineA, mineB);
            Show(myHand, SutdaRules.Name(mine));
            yield return new WaitForSeconds(pause);
            yield return Slap(mineA, mySpots[0]);
            yield return Slap(mineB, mySpots[1]);
            yield return new WaitForSeconds(pause);
            dealer.SetBool(holdParameter, false);
            yield return Slap(theirsA, theirSpots[0]);
            yield return Slap(theirsB, theirSpots[1]);
            Show(theirHand, SutdaRules.Name(theirs));
            yield return new WaitForSeconds(pause * 0.5f);
            line.text = Loc.Get(mine > theirs ? "sutda.line.lose" : mine < theirs ? "sutda.line.win" : "sutda.line.draw");
            yield return Take(mine.CompareTo(theirs), stake);
            Settle(mine > theirs ? stake : mine < theirs ? -stake : 0);
        }

        private static Quaternion Down => Quaternion.AngleAxis(180f, Vector3.forward);

        // 상대가 부채꼴로 쥔 두 장 가운데 하나.
        private static Pose Fan(float index) => new Pose(new Vector3(index * 0.018f - 0.009f, index * -0.002f, 0f), Quaternion.Euler(0f, index * 16f - 8f, 0f));

        // 첫 장 뒤에 숨은 둘째 장. 1이면 다 밀어낸 자리다.
        private Pose Behind(float amount) => new Pose(new Vector3(amount * -peekShift, -0.004f, 0f), Quaternion.Euler(0f, amount * -peekAngle, 0f));

        // 뒷장을 조금씩 밀어 올리며 쪼아 본다. 두 번 멈칫하고 마지막에 편다.
        private IEnumerator Peek(SutdaCard front, SutdaCard back)
        {
            for (var t = 0f; t < 1f; t += Time.deltaTime / peekSeconds)
            {
                var s = t < 0.75f ? (Mathf.SmoothStep(0f, 1f, t / 0.3f) + Mathf.SmoothStep(0f, 1f, (t - 0.42f) / 0.3f)) * 0.22f : Mathf.Lerp(0.44f, 1f, Mathf.SmoothStep(0f, 1f, (t - 0.75f) / 0.25f));
                Place(front, back, s);
                yield return null;
            }
            Place(front, back, 1f);
        }

        private void Place(SutdaCard front, SutdaCard back, float amount)
        {
            var pose = Behind(amount);
            back.transform.SetLocalPositionAndRotation(pose.position / back.transform.parent.lossyScale.x, pose.rotation);
            front.transform.SetLocalPositionAndRotation(new Vector3(amount * peekShift * 0.35f, 0f, 0f), Quaternion.Euler(0f, amount * peekAngle * 0.5f, 0f));
        }

        // 앞면이 보이게 모포에 내리친다.
        private IEnumerator Slap(SutdaCard card, Transform spot)
        {
            yield return card.Fly(spot, new Pose(Vector3.zero, Quaternion.Euler(0f, Random.Range(-7f, 7f), 0f)), 1f, slapSeconds, arc);
            if (cardSound != null) cardSound.Play(spot.position);
        }

        // 이긴 쪽으로 돈을 옮긴다. winner가 1이면 나, -1이면 상대, 0이면 그대로 둔다. amount는 넘어가는 돈이다.
        private IEnumerator Take(int winner, int amount)
        {
            if (winner == 0) yield break;
            var loser = winner > 0 ? theirNotes : myNotes;
            if (amount < bet)
            {
                // 절반만 잃을 때는 넘어갈 돈과 남을 돈을 나눠 놓는다.
                Stack(myPile, myNotes, bet - amount);
                loser = new List<SutdaNote>();
                Stack(myPile, loser, Mathf.Max(amount, notes[0]));
            }
            var pile = winner > 0 ? myPile : theirPile;
            var target = winner > 0 ? myNotes : theirNotes;
            foreach (var note in loser)
            {
                StartCoroutine(note.Fly(pile, target.Count, noteSeconds, arc));
                target.Add(note);
                yield return new WaitForSeconds(noteSeconds * 0.3f);
            }
            loser.Clear();
            yield return new WaitForSeconds(noteSeconds);
        }

        // 화면 아래에서 지폐 한 장을 던져 얹는다. 중간에 비워도 멈추게 지폐가 스스로 난다.
        private void Drop(int index)
        {
            var note = Instantiate(notePrefab, cam.transform.position - Vector3.up * 0.35f, myPile.rotation, deck.parent);
            note.Set(index);
            note.StartCoroutine(note.Fly(myPile, myNotes.Count, noteSeconds, arc));
            myNotes.Add(note);
            if (cardSound != null) cardSound.Play(myPile.position);
        }

        // amount를 큰 지폐부터 나눠 한꺼번에 쌓는다.
        private void Stack(Transform pile, List<SutdaNote> list, int amount)
        {
            ClearNotes(list);
            for (var i = notes.Length - 1; i >= 0; i--)
            {
                for (; amount >= notes[i]; amount -= notes[i])
                {
                    var note = Instantiate(notePrefab, deck.parent);
                    note.Set(i);
                    note.Put(pile, list.Count);
                    list.Add(note);
                }
            }
        }

        private static void ClearNotes(List<SutdaNote> list)
        {
            foreach (var note in list) Destroy(note.gameObject);
            list.Clear();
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
            var card = Instantiate(cardPrefab, deck.position, deck.rotation * Down, deck.parent);
            card.Set(value);
            cards.Add(card);
            yield return card.Fly(spot, new Pose(Vector3.zero, Quaternion.Euler(0f, Random.Range(-5f, 5f), 0f) * Down), 1f, dealSeconds, arc);
            if (cardSound != null) cardSound.Play(spot.position);
        }

        private void Clear()
        {
            foreach (var card in cards) Destroy(card.gameObject);
            cards.Clear();
        }

        private void ShowButtons(bool betting, bool choosing)
        {
            foreach (var button in noteButtons) button.gameObject.SetActive(betting);
            clearButton.gameObject.SetActive(betting);
            betButton.gameObject.SetActive(betting);
            guideButton.gameObject.SetActive(betting || choosing);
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
