// 스토리 단체 주문 하나. 전화가 오는 날이나 레벨, 메뉴와 개수, 통화와 도착 대사, 보상과 실패 벌점을 정의하는 데이터
using System;
using System.Collections.Generic;
using Dosirak.Placement;
using UnityEngine;

namespace Dosirak.Data
{
    // 대사 한 줄. 문자열 표(UI)의 키와 말하는 사람이다.
    [Serializable]
    public struct StoryLine
    {
        [Tooltip("켜져 있으면 손님(대표)의 말, 꺼져 있으면 사장의 말이다.")]
        [SerializeField] private bool guest;
        [SerializeField] private string key;
        [Tooltip("도착 연출에서 이 줄이 시작될 때 대표가 하는 동작(애니메이터 상태 이름). 비우면 하던 동작을 이어 간다. 통화에서는 쓰지 않는다.")]
        [SerializeField] private string act;
        [Tooltip("도착 연출에서 이 줄을 비출 카메라 자리 번호(StoryVenue.shots).")]
        [SerializeField] private int shot;
        [Tooltip("도착 연출에서 이 줄이 시작될 때 한 번 내는 소리. 비우면 없다.")]
        [SerializeField] private AudioClip sound;
        [Tooltip("도착 연출에서 말 없이 동작만 보이는 시간(초). 0보다 크면 대화 창을 내리고 이만큼 기다린 뒤 다음 줄로 넘어간다. key는 비운다.")]
        [SerializeField] private float silentSeconds;
        [Tooltip("도착 연출에서 말 대신 플레이어가 대답을 고르는 줄. StoryOrderData.choices의 번호(1부터)이고 0이면 고르지 않는다. key는 비운다.")]
        [SerializeField] private int choice;
        [Tooltip("켜면 이 줄에서 발차기 피하기 결투(KickDuel)를 한다. key는 비운다.")]
        [SerializeField] private bool duel;

        public bool Guest => guest;
        public string Key => key;
        public string Act => act;
        public int Shot => shot;
        public AudioClip Sound => sound;
        public float SilentSeconds => silentSeconds;
        public int Choice => choice;
        public bool Duel => duel;
    }

    // 플레이어가 고를 수 있는 대답 하나와, 골랐을 때 돌아오는 대사.
    [Serializable]
    public struct StoryAnswer
    {
        [Tooltip("고르기 칸에 보이고 사장이 그대로 말하는 대사(문자열 표 UI의 키).")]
        [SerializeField] private string key;
        [SerializeField] private List<StoryLine> reply;

        public string Key => key;
        public IReadOnlyList<StoryLine> Reply => reply;
    }

    // 한 번에 고르는 대답 묶음(3개까지). 무엇을 골라도 이야기는 같은 곳으로 이어진다.
    [Serializable]
    public struct StoryChoice
    {
        [SerializeField] private List<StoryAnswer> answers;

        public IReadOnlyList<StoryAnswer> Answers => answers;
    }

    [CreateAssetMenu(menuName = "Dosirak/Story Order")]
    public class StoryOrderData : ScriptableObject
    {
        [Header("전화")]
        [Tooltip("이 날부터 전화가 온다. 1부터 세고, 0이면 날짜는 보지 않는다.")]
        [SerializeField] private int callDay;
        [Tooltip("가게가 이 레벨이 되어야 전화가 온다. 0과 1은 처음부터다.")]
        [SerializeField] private int callLevel;
        [Tooltip("통화 화면에 보이는 대표의 사진. 일반 단체처럼 검은 모습이 아니라 얼굴이 다 보인다.")]
        [SerializeField] private Texture2D portrait;
        [Tooltip("대화 창에 적는 대표의 이름(문자열 표 UI의 키).")]
        [SerializeField] private string speakerKey;
        [Tooltip("대표가 말할 때 글자마다 내는 목소리.")]
        [SerializeField] private AudioClip letterSound;
        [Tooltip("목소리의 기본 높낮이. 글자마다 이 값을 가운데로 조금씩 오르내린다.")]
        [SerializeField] private float letterPitch = 1f;
        [Tooltip("몇 글자마다 목소리를 내는지. 목소리가 길면 늘려서 서로 겹치지 않게 한다.")]
        [SerializeField] private int lettersPerSound = 2;

        [Header("주문")]
        [SerializeField] private MenuData menu;
        [SerializeField] private int count = 40;
        [Tooltip("메모지에 적는 배달할 곳(문자열 표 UI의 키).")]
        [SerializeField] private string addressKey;

        [Header("대사")]
        [Tooltip("전화 대화. 스토리라서 거절할 수 없고, 다 들으면 주문을 받은 것이다.")]
        [SerializeField] private List<StoryLine> talk = new List<StoryLine>();
        [Tooltip("도착해서 개수를 다 채웠을 때와 모자랐을 때의 대화.")]
        [SerializeField] private List<StoryLine> success = new List<StoryLine>();
        [SerializeField] private List<StoryLine> failure = new List<StoryLine>();
        [Tooltip("대답 고르기. 대사의 choice 번호가 이 순서(1부터)를 가리킨다.")]
        [SerializeField] private List<StoryChoice> choices = new List<StoryChoice>();

        [Header("결투 (duel을 켠 대사가 있을 때만)")]
        [Tooltip("다 피했을 때와, 진 채로 넘어갈 때의 대화.")]
        [SerializeField] private List<StoryLine> duelWin = new List<StoryLine>();
        [SerializeField] private List<StoryLine> duelGiveUp = new List<StoryLine>();
        [Tooltip("질 때마다 대표가 하는 말. 한 번에 한 줄씩 차례로 쓰고, 다 쓰면 처음부터 다시 쓴다.")]
        [SerializeField] private List<StoryLine> duelLose = new List<StoryLine>();

        [Header("결과")]
        [Tooltip("성공했을 때 오르는 경험치. 보통 주문은 1이다.")]
        [SerializeField] private int exp = 10;
        [Tooltip("개수가 모자랐을 때 깎이는 별점. 돈은 실은 만큼 받는다.")]
        [SerializeField] private float failPenalty = 0.5f;
        [Tooltip("배달을 마치면 성공이든 실패든 적어도 이 레벨이 된다. 0이면 경험치만 따른다.")]
        [SerializeField] private int levelAtLeast;
        [Tooltip("성공하면 받는 장식 피규어. 다음 날 뒷마당 택배 존에 상자 없이 놓여 있다.")]
        [SerializeField] private Movable reward;
        [Tooltip("정산 화면에 보이는 보상 장식의 이름(문자열 표 UI의 키)과 아이콘.")]
        [SerializeField] private string rewardNameKey;
        [SerializeField] private Texture2D rewardIcon;

        public int CallDay => callDay;
        public int CallLevel => callLevel;
        public Texture2D Portrait => portrait;
        public string SpeakerKey => speakerKey;
        public AudioClip LetterSound => letterSound;
        public float LetterPitch => letterPitch;
        public int LettersPerSound => lettersPerSound;
        public MenuData Menu => menu;
        public int Count => count;
        public string AddressKey => addressKey;
        public IReadOnlyList<StoryLine> Talk => talk;
        public IReadOnlyList<StoryLine> Success => success;
        public IReadOnlyList<StoryLine> Failure => failure;
        public IReadOnlyList<StoryChoice> Choices => choices;
        public IReadOnlyList<StoryLine> DuelWin => duelWin;
        public IReadOnlyList<StoryLine> DuelGiveUp => duelGiveUp;
        public IReadOnlyList<StoryLine> DuelLose => duelLose;
        public int Exp => exp;
        public float FailPenalty => failPenalty;
        public int LevelAtLeast => levelAtLeast;
        public Movable Reward => reward;
        public string RewardNameKey => rewardNameKey;
        public Texture2D RewardIcon => rewardIcon;
    }
}
