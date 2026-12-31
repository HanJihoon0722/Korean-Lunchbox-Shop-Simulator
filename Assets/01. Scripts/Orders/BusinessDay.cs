// 블라인드를 올려 영업을 시작하고, 게임 시계를 흘리며, 손님을 받을 수 있는지와 퇴근할 수 있는지 알려 주는 하루 영업 상태
using System;
using Dosirak.Data;
using UnityEngine;

namespace Dosirak.Orders
{
    public class BusinessDay : MonoBehaviour
    {
        [SerializeField] private BusinessDayData data;

        public bool BlindUp { get; private set; }
        public bool Started { get; private set; }
        public bool Over { get; private set; }
        // 몇째 날인지. 1부터 센다.
        public int Day { get; private set; } = 1;
        // 자정부터 센 게임 분.
        public float Minutes { get; private set; }
        public float CloseMinutes => data.CloseMinutes;
        // 현실 1초에 흐르는 게임 분.
        public float MinutesPerSecond => data.MinutesPerSecond;
        // 문 닫는 시각까지 남은 현실 초.
        public float SecondsLeft => data.MinutesPerSecond > 0f ? (data.CloseMinutes - Minutes) / data.MinutesPerSecond : 0f;
        // 켜져 있는 동안 시계가 멈춘다. 퇴근 경고와 정산 창이 떠 있는 동안 쓴다.
        public bool Paused { get; set; }
        public bool Accepting => Started && BlindUp && !Over;
        // 하루가 끝난 뒤에는 내리기만 된다.
        // 튜토리얼 5단계까지는 영업을 열지 못하게 막는다. 열려 있는 블라인드를 내리는 것은 막지 않는다.
        public bool OpenLocked { get; set; }
        // 스토리 단체를 배달하는 날. 하루 종일 영업을 열 수 없어 시계도 문 여는 시각에 멈춰 있다.
        public bool GroupOnly { get; set; }
        public bool CanToggle => BlindUp || (!Over && !OpenLocked && !GroupOnly);
        // 튜토리얼 마감 단계 전에 퇴근하지 못하게 막는다. 문 닫는 시각이 지나면 더 할 수 있는 일이 없으므로 막지 않는다.
        public bool LeaveLocked { get; set; }
        public bool LeaveBlocked => LeaveLocked && !Over;
        // 그날 영업을 한 번 시작했고 블라인드가 내려가 있으면 퇴근할 수 있다.
        public bool CanLeave => Started && !BlindUp && !LeaveBlocked;
        public event Action Opened;
        public event Action BlindChanged;
        public event Action DayStarted;

        private void Awake() => Minutes = data.OpenMinutes;

        public void ToggleBlind()
        {
            if (!CanToggle) return;
            BlindUp = !BlindUp;
            BlindChanged?.Invoke();
            if (!BlindUp || Started) return;
            Started = true;
            Opened?.Invoke();
        }

        // 시계를 그 시각으로 넘긴다(단체 배달 도착).
        public void JumpTo(float minutes) => Minutes = Mathf.Min(data.CloseMinutes, minutes);

        // 저장한 날의 영업 전 아침에서 시작한다. DayStarted를 듣는 쪽은 평소의 다음 날과 똑같이 준비한다.
        public void Restore(int savedDay)
        {
            Day = savedDay - 1;
            StartNextDay();
        }

        // 다음 날 영업 전으로 되돌린다. 블라인드는 퇴근할 때 이미 내려가 있다.
        public void StartNextDay()
        {
            Day++;
            Minutes = data.OpenMinutes;
            Started = false;
            Over = false;
            DayStarted?.Invoke();
        }

        private void Update()
        {
            if (!Started || Over || Paused) return;
            Minutes = Mathf.Min(data.CloseMinutes, Minutes + data.MinutesPerSecond * Time.deltaTime);
            if (Minutes >= data.CloseMinutes) Over = true;
        }

        // "09:00"처럼 시와 분으로.
        public string ClockText => Clock(Minutes);

        public static string Clock(float minutes)
        {
            var total = Mathf.FloorToInt(minutes);
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
