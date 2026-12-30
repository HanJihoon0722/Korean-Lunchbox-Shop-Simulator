// 섯다 한 자리의 진행. 지폐를 얹어 걸면 두 장씩 돌리고, 상대가 먼저 까고 내 패를 직접 뒤집어 돈을 주고받는다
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
        [SerializeField] private int maxStake = 100000;
        [Tooltip("모포에 놓이는 지폐의 최대 장수. 넘으면 큰 지폐로 바꿔 놓는다.")]
        [SerializeField] private int maxNotes = 30;
        [SerializeField] private SutdaNote notePrefab;
        [Tooltip("내 판돈과 상대 판돈이 쌓이는 자리.")]
        [SerializeField] private Transform myPile;
        [SerializeField] private Transform theirPile;
        [SerializeField] private float noteSeconds = 0.25f;
        [Tooltip("받은 돈이 들어오는 내 품. 카메라에서 본 자리(m)이고 화면 아래로 벗어난 곳이다.")]
        [SerializeField] private Vector3 lap = new Vector3(0f, -0.24f, 0.14f);
        [Tooltip("지폐 한 장이 품으로 들어오는 시간과, 첫 장과 마지막 장이 떠나는 시간의 차이(초).")]
        [SerializeField] private float gatherSeconds = 0.55f;
        [SerializeField] private float gatherSpread = 0.2f;
        [Tooltip("하루에 칠 수 있는 판 수. 섯다가 장사보다 벌이가 되지 않게 묶는다.")]
        [SerializeField] private int handsPerDay = 5;

        [Header("자리")]
        [Tooltip("치는 동안 카메라가 서는 자리. 앞 방향으로 모포를 본다.")]
        [SerializeField] private Transform viewPoint;
        [Tooltip("패를 깔 때 고개를 숙여 모포를 가까이 보는 자리.")]
        [SerializeField] private Transform closePoint;
        [Tooltip("상대가 깐 패를 들여다보는 자리.")]
        [SerializeField] private Transform theirPoint;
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
        [Tooltip("상대가 자기 패를 보고 한마디 하는 동안 멈춰 있는 시간(초).")]
        [SerializeField] private float readSeconds = 1.8f;
        [Tooltip("패를 돌리고 뒤집고 지폐를 얹는 소리.")]
        [SerializeField] private SoundData cardSound;
        [Tooltip("패를 모포에 내리치는 소리.")]
        [SerializeField] private SoundData slapSound;

        [Header("손에 든 패")]
        [Tooltip("내 패를 들고 보는 자리. 카메라 앞에 있고, 위 방향이 패의 앞면이다.")]
        [SerializeField] private Transform myHold;
        [Tooltip("상대의 손에 붙은 자리.")]
        [SerializeField] private Transform theirHold;
        [Tooltip("모포에 놓인 크기에 곱하는 값.")]
        [SerializeField] private float mySize = 0.72f;
        [SerializeField] private float theirSize = 0.42f;
        [SerializeField] private float liftSeconds = 0.45f;
        [Tooltip("두 장을 나란히 들 때 벌리는 거리(m).")]
        [SerializeField] private float holdGap = 0.062f;
        [Tooltip("패가 휙 뒤집히는 시간(초).")]
        [SerializeField] private float turnSeconds = 0.22f;
        [Tooltip("둘째 장을 끝까지 누르고 있어야 하는 시간(초). 떼면 두 배 빠르게 도로 덮인다.")]
        [SerializeField] private float peekSeconds = 1.7f;
        [Tooltip("누르고 있으면 x도까지 빠르게 돌고, 앞면이 보일락 말락 하는 x~y도에서 늦춰졌다가, y도를 넘으면 확 뒤집힌다.")]
        [SerializeField] private Vector2 peekSlow = new Vector2(80f, 95f);
        [Tooltip("누르는 시간 가운데 빠르게 도는 몫(0~1).")]
        [SerializeField, Range(0.05f, 0.95f)] private float peekRush = 0.26f;
        [Tooltip("내 패를 치켜드는 높이(m)와 시간(초), 내리치는 시간(초).")]
        [SerializeField] private float raise = 0.16f;
        [SerializeField] private float raiseSeconds = 0.32f;
        [SerializeField] private float slapSeconds = 0.213f;

        [Header("상대의 손")]
        [SerializeField] private Animator dealer;
        [SerializeField] private string holdParameter = "Hold";
        [Tooltip("상대의 오른손에 붙은, 손가락으로 패를 잡는 자리.")]
        [SerializeField] private Transform theirPinch;
        [Tooltip("내리치는 동작(AN_Den_Slap)이 시작되고 두 장을 차례로 뽑는 때와 모포에 닿는 때(초).")]
        [SerializeField] private float[] pickTimes = { 0.36f, 2.293f };
        [SerializeField] private float[] hitTimes = { 1.593f, 3.436f };

        [Header("화면")]
        [SerializeField] private GameObject root;
        [Tooltip("판돈을 정하는 단추 판. 판이 도는 동안 숨긴다.")]
        [SerializeField] private GameObject bar;
        [SerializeField] private TMP_Text line;
        [Tooltip("왼쪽 위 가진 돈 아래에 뜨는 딴 돈과 잃은 돈.")]
        [SerializeField] private MoneyFloat moneyFloat;
        [SerializeField] private TMP_Text myHand;
        [SerializeField] private TMP_Text theirHand;
        [SerializeField] private TMP_Text prompt;
        [SerializeField] private Button[] noteButtons;
        [SerializeField] private Button clearButton;
        [SerializeField] private Button betButton;
        [SerializeField] private Button guideButton;
        [SerializeField] private Button leaveButton;

        private readonly List<SutdaCard> cards = new List<SutdaCard>();
        private readonly List<SutdaNote> myNotes = new List<SutdaNote>();
        private readonly List<SutdaNote> theirNotes = new List<SutdaNote>();
        private InputAction closeMenu;
        private InputAction hand;
        private int bet;
        private bool placed;
        private bool leaving;
        private bool open;
        private int playedDay;
        private int played;
        private int streak;
        private readonly Dictionary<string, int> lastLines = new Dictionary<string, int>();

        private int Limit => Mathf.Min(maxStake, wallet.Money);
        private int Left => handsPerDay - (playedDay == day.Day ? played : 0);

        private void Awake()
        {
            var player = actions.FindActionMap("Player", true);
            closeMenu = player.FindAction("CloseMenu", true);
            hand = player.FindAction("Hand", true);
            for (var i = 0; i < noteButtons.Length; i++)
            {
                var note = i;
                noteButtons[i].onClick.AddListener(() => AddNote(note));
            }
            clearButton.onClick.AddListener(ClearBet);
            betButton.onClick.AddListener(() => placed = true);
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
            // 손에 든 것이 모포를 가리지 않게 치는 동안만 그리지 않는다.
            var mask = cam.cullingMask;
            cam.cullingMask = mask & ~(1 << LayerMask.NameToLayer(FixtureCarrier.HeldLayer));
            yield return Move(At(viewPoint));

            for (var i = 0; i < noteButtons.Length; i++) Label(noteButtons[i], Wallet.Format(notes[i]));
            Label(clearButton, Loc.Get("sutda.clear"));
            Label(betButton, Loc.Get("sutda.bet"));
            Label(guideButton, Loc.Get("sutda.guide"));
            Label(leaveButton, Loc.Get("sutda.leave"));
            Show(myHand, "");
            Show(theirHand, "");
            root.SetActive(true);
            leaving = false;
            Say(Left > 0 ? "hello" : "enough");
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
            yield return Move(home);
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
            bar.SetActive(true);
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
            prompt.text = bet == 0 ? Loc.Get("sutda.pickStake", Left, handsPerDay) : Loc.Get("sutda.staked", Wallet.Format(bet));
        }

        private void ResetTable()
        {
            Clear();
            ClearNotes(myNotes);
            ClearNotes(theirNotes);
            Show(myHand, "");
            Show(theirHand, "");
        }

        private IEnumerator PlayHand(int stake)
        {
            if (playedDay != day.Day) played = 0;
            playedDay = day.Day;
            played++;
            Pay(-stake);
            bar.SetActive(false);
            Say(stake >= maxStake ? "dealMax" : Left == 0 ? "dealLast" : stake <= notes[0] ? "dealMin" : "deal");
            yield return Move(At(viewPoint));
            Stack(theirPile, theirNotes, stake);
            if (cardSound != null) cardSound.Play(theirPile.position);

            var draw = Draw(4);
            for (var i = 0; i < 4; i++) yield return Deal(draw[i], i % 2 == 0 ? mySpots[i / 2] : theirSpots[i / 2]);
            SutdaCard mineA = cards[0], theirsA = cards[1], mineB = cards[2], theirsB = cards[3];
            var mine = SutdaRules.Rank(mineA.Value, mineB.Value);
            var theirs = SutdaRules.Rank(theirsA.Value, theirsB.Value);

            // 상대가 먼저 두 장을 들어 보고 내리친다.
            dealer.SetBool(holdParameter, true);
            StartCoroutine(theirsA.Fly(theirHold, Fan(0f), theirSize, liftSeconds, arc));
            yield return theirsB.Fly(theirHold, Fan(1f), theirSize, liftSeconds, arc);
            yield return new WaitForSeconds(pause);
            yield return TheirSlaps(theirsA, theirsB);
            yield return Move(At(theirPoint));
            Show(theirHand, SutdaRules.Name(theirs));
            Say(SutdaTalk.Reveal(theirs));
            yield return new WaitForSeconds(readSeconds);
            yield return Move(At(viewPoint));

            // 내 두 장을 뒷면으로 나란히 들고, 한 장씩 직접 뒤집은 뒤 내리친다.
            StartCoroutine(mineB.Fly(myHold, Side(-1f), mySize, liftSeconds, 0f));
            yield return mineA.Fly(myHold, Side(1f), mySize, liftSeconds, 0f);
            Say("wait");
            while (guide.IsOpen || !hand.WasPressedThisFrame()) yield return null;
            PlayCard(mineA);
            yield return mineA.Turn(180f, turnSeconds);
            if (SutdaRules.Bright(mineA.Value)) Say("bright");
            yield return Peek(mineB);
            Show(myHand, SutdaRules.Name(mine));
            yield return new WaitForSeconds(pause);
            for (var i = 0; i < 2; i++)
            {
                var card = i == 0 ? mineA : mineB;
                yield return card.Strike(mySpots[i], Lie(), raise, raiseSeconds, slapSeconds);
                slapSound.Play(card.transform.position);
            }
            yield return Move(At(closePoint));
            yield return new WaitForSeconds(pause * 0.5f);
            streak = mine == theirs ? 0 : mine > theirs ? Mathf.Max(streak, 0) + 1 : Mathf.Min(streak, 0) - 1;
            Say(SutdaTalk.Result(mine, theirs, streak));
            yield return Take(mine.CompareTo(theirs));
            if (mine >= theirs) yield return Gather();
            // 판돈은 걸 때 냈다. 이기면 두 배, 비기면 낸 만큼 받는다.
            Pay(mine > theirs ? stake * 2 : mine < theirs ? 0 : stake);
        }

        // 문자열 표에 있는 sutda.line.상황1, 2, 3...에서 하나를 고른다. 그 상황에서 바로 앞에 쓴 것은 피한다.
        private void Say(string situation)
        {
            var key = "sutda.line." + situation;
            var count = 0;
            while (Loc.Has(key + (count + 1))) count++;
            lastLines.TryGetValue(situation, out var last);
            var pick = Random.Range(1, last > 0 ? count : count + 1);
            if (last > 0 && pick >= last) pick++;
            lastLines[situation] = pick;
            line.text = Loc.Get(key + pick);
        }

        private static Quaternion Down => Quaternion.AngleAxis(180f, Vector3.forward);

        // 상대가 부채꼴로 쥔 두 장 가운데 하나.
        private static Pose Fan(float index) => new Pose(new Vector3(index * 0.018f - 0.009f, index * -0.002f, 0f), Quaternion.Euler(0f, index * 16f - 8f, 0f));

        // 뒷면이 보이게 나란히 든 두 장. side가 1이면 첫 장(왼쪽), -1이면 둘째 장(오른쪽)이다.
        private Pose Side(float side) => new Pose(new Vector3(side * holdGap, 0f, 0f), Quaternion.Euler(0f, side * 4f, 0f) * Down);

        // 앞면이 위로 오게 모포에 놓인 모습. 조금씩 비뚤다.
        private static Pose Lie() => new Pose(Vector3.zero, Quaternion.Euler(0f, Random.Range(-7f, 7f), 0f));

        private void PlayCard(Component card)
        {
            if (cardSound != null) cardSound.Play(card.transform.position);
        }

        // 누르고 있는 만큼 돌고 떼면 도로 덮인다. 앞면이 보일락 말락 할 때 늦춰졌다가 확 뒤집힌다.
        private IEnumerator Peek(SutdaCard card)
        {
            var back = card.transform.localRotation;
            var amount = 0f;
            while (amount < 1f)
            {
                amount = Mathf.Clamp01(amount + Time.deltaTime / peekSeconds * (!guide.IsOpen && hand.IsPressed() ? 1f : -2f));
                card.transform.localRotation = back * Quaternion.AngleAxis(PeekAngle(amount), Vector3.forward);
                yield return null;
            }
            PlayCard(card);
            yield return card.Turn(180f - peekSlow.y, turnSeconds * 0.6f);
        }

        private float PeekAngle(float amount) => amount < peekRush
            ? Mathf.Lerp(0f, peekSlow.x, amount / peekRush)
            : Mathf.Lerp(peekSlow.x, peekSlow.y, (amount - peekRush) / (1f - peekRush));

        // 상대가 왼손에 쥔 패를 한 장씩 뽑아 손가락으로 잡고 내리친다. 패는 손을 따라 움직인다.
        private IEnumerator TheirSlaps(SutdaCard first, SutdaCard second)
        {
            dealer.SetBool(holdParameter, false);
            var time = 0f;
            for (var i = 0; i < 2; i++)
            {
                var card = i == 0 ? first : second;
                for (; time < pickTimes[i]; time += Time.deltaTime) yield return null;
                StartCoroutine(card.Fly(theirPinch, Pose.identity, 1f, 0.12f, 0f));
                for (; time < hitTimes[i]; time += Time.deltaTime) yield return null;
                slapSound.Play(card.transform.position);
                StartCoroutine(card.Fly(theirSpots[i], Lie(), 1f, 0.05f, 0f));
            }
        }

        // 이긴 쪽으로 돈을 옮긴다. winner가 1이면 나, -1이면 상대, 0이면 그대로 둔다.
        private IEnumerator Take(int winner)
        {
            if (winner == 0) yield break;
            var loser = winner > 0 ? theirNotes : myNotes;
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

        // 내 더미의 돈을 다발째 내 품으로 쓸어 담는다. 위에 놓인 장이 조금 먼저 떠난다.
        private IEnumerator Gather()
        {
            yield return new WaitForSeconds(pause * 0.5f);
            var eye = cam.transform;
            var to = eye.TransformPoint(lap);
            var mid = Vector3.Lerp(myPile.position, to, 0.55f);
            if (cardSound != null) cardSound.Play(myPile.position);
            for (var i = myNotes.Count - 1; i >= 0; i--)
            {
                StartCoroutine(myNotes[i].Gather(mid, to, eye, gatherSeconds));
                yield return new WaitForSeconds(gatherSpread / myNotes.Count);
            }
            yield return new WaitForSeconds(gatherSeconds);
            ClearNotes(myNotes);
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

        // 돈을 벌거나 쓰고, 오간 만큼 왼쪽 위에 띄운다.
        private void Pay(int amount)
        {
            if (amount == 0) return;
            if (amount > 0) wallet.Earn(amount);
            else wallet.TrySpend(-amount);
            moneyFloat.Show(amount);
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

        // 글자가 없으면 글자를 받치는 종이도 숨긴다.
        private static void Show(TMP_Text text, string value)
        {
            text.text = value;
            text.transform.parent.gameObject.SetActive(value.Length > 0);
        }

        private static void Label(Button button, string text) => button.GetComponentInChildren<TMP_Text>(true).text = text;

        private static Pose At(Transform point) => new Pose(point.position, point.rotation);

        private IEnumerator Move(Pose to)
        {
            var from = At(cam.transform);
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
