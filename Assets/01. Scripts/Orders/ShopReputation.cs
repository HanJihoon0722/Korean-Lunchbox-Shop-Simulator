// 가게 별점과 레벨(경험치)을 들고, 손님이 떠날 때의 결과(성공, 식음, 잘못 줌, 시간 초과)와 놓친 배달 주문을 받아 올리고 깎는 컴포넌트
using System;
using UnityEngine;

namespace Dosirak.Orders
{
    public class ShopReputation : MonoBehaviour
    {
        [Header("별점")]
        [SerializeField] private float startRating = 3f;
        [SerializeField] private float maxRating = 5f;
        [Tooltip("주문을 다 받은 손님 한 명마다 오르는 별점. 주문 개수와 상관없다.")]
        [SerializeField] private float successGain = 0.02f;
        [Tooltip("실패(시간 초과, 덜 담은 봉투, 식은 음식) 한 번마다 깎이는 별점.")]
        [SerializeField] private float failPenalty = 0.2f;
        [Tooltip("수락한 단체 주문을 시간 안에 다 건네지 못했을 때 깎이는 별점.")]
        [SerializeField] private float groupLatePenalty = 0.4f;
        [Header("레벨")]
        [Tooltip("단체 주문을 다 건넸을 때 오르는 경험치. 보통 주문은 1이다.")]
        [SerializeField] private int groupExp = 3;
        [Tooltip("레벨 1에서 2로 오르는 데 필요한 판매 손님 수.")]
        [SerializeField] private int firstLevelCustomers = 10;
        [Tooltip("레벨 2에서 3으로 오르는 데 필요한 판매 손님 수. 태권도장에 배달하기(4일차) 전에는 레벨 3이 되지 않게 크게 둔다.")]
        [SerializeField] private int secondLevelCustomers = 35;
        [Tooltip("레벨 3부터 레벨이 하나 오를 때마다 다음 레벨에 더 필요한 판매 손님 수.")]
        [SerializeField] private int levelStep = 5;

        [Tooltip("이날 영업을 마치면 경험치가 모자라도 레벨 2가 된다. 3일차에 햄마요가 반드시 열리게 하기 위해서다. 0이면 쓰지 않는다.")]
        [SerializeField] private int secondLevelByDay = 2;
        [Tooltip("첫 스토리 단체를 배달하기 전에는 경험치가 아무리 쌓여도 이 레벨을 넘지 못한다. 4일차 배달 전에 제육덮밥이 열리지 않게 하기 위해서다.")]
        [SerializeField] private int levelBeforeStory = 2;

        public float Rating { get; private set; }
        public float MaxRating => maxRating;
        public int Level { get; private set; } = 1;
        // 지금 레벨에서 모은 경험치(판매 손님 수)와 다음 레벨까지 필요한 양.
        public int Exp { get; private set; }
        public int ExpToNext => Level <= 1 ? firstLevelCustomers : secondLevelCustomers + levelStep * (Level - 2);
        public float LevelProgress => ExpToNext > 0 ? (float)Exp / ExpToNext : 0f;
        // 마지막 Record로 바뀐 별점(올랐으면 양수).
        public float LastChange { get; private set; }
        public event Action Changed;

        private void Awake() => Rating = startRating;

        // 저장한 별점, 레벨, 경험치를 되돌린다. 첫 스토리 단체를 배달하기 전(storyDone이 false)인데 levelBeforeStory를 넘은 예전 저장은 그 레벨로 낮춘다.
        public void Restore(float rating, int level, int exp, bool storyDone)
        {
            if (!storyDone && level > levelBeforeStory)
            {
                level = levelBeforeStory;
                exp = 0;
            }
            Rating = rating;
            Level = level;
            Exp = exp;
            LastChange = 0f;
            Changed?.Invoke();
        }

        // 손님 한 명의 결과. 돈을 받은 손님(성공, 식음)은 경험치가 오른다.
        public void Record(OrderCustomer customer, ServeResult result)
        {
            var before = Rating;
            var penalty = customer.IsGroup && result == ServeResult.TimedOut ? groupLatePenalty : failPenalty;
            Rating = Mathf.Clamp(Rating + (result == ServeResult.Success ? successGain : -penalty), 0f, maxRating);
            LastChange = Rating - before;
            if (result == ServeResult.Success || result == ServeResult.Cold) AddExp(customer.IsGroup ? groupExp : 1);
            Changed?.Invoke();
        }

        // 포스기에 뜬 배달 주문을 수락 시간 안에 받지 못했다. 실패 한 번만큼 깎는다. 거절은 깎지 않는다.
        public void RecordMissed()
        {
            var before = Rating;
            Rating = Mathf.Clamp(Rating - failPenalty, 0f, maxRating);
            LastChange = Rating - before;
            Changed?.Invoke();
        }

        // 개발자 패널의 하루 스킵. 손님 한 명의 주문을 다 해낸 것으로 친다.
        public void RecordSuccess(bool group)
        {
            var before = Rating;
            Rating = Mathf.Clamp(Rating + successGain, 0f, maxRating);
            LastChange = Rating - before;
            AddExp(group ? groupExp : 1);
            Changed?.Invoke();
        }

        // 스토리 단체를 배달했다. 개수를 다 채웠으면 주문 하나만큼 별점과 경험치(exp)가 오르고, 모자랐으면 별점만 penalty만큼 깎인다. 어느 쪽이든 적어도 levelAtLeast 레벨이 된다.
        public void RecordStory(bool success, int exp, float penalty, int levelAtLeast)
        {
            var before = Rating;
            Rating = Mathf.Clamp(Rating + (success ? successGain : -penalty), 0f, maxRating);
            LastChange = Rating - before;
            if (success) AddExp(exp);
            if (Level < levelAtLeast)
            {
                Level = levelAtLeast;
                Exp = 0;
            }
            Changed?.Invoke();
        }

        // day일차 영업을 마쳤다. secondLevelByDay일차가 지났는데 아직 레벨 1이면 레벨 2로 올린다.
        public void EndDay(int day)
        {
            if (secondLevelByDay <= 0 || day < secondLevelByDay || Level >= 2) return;
            Level = 2;
            Exp = 0;
            Changed?.Invoke();
        }

        private void AddExp(int amount)
        {
            Exp += amount;
            while (ExpToNext > 0 && Exp >= ExpToNext)
            {
                // 이 레벨은 스토리 단체 배달(RecordStory)로만 넘는다.
                if (Level == levelBeforeStory)
                {
                    Exp = ExpToNext - 1;
                    return;
                }
                Exp -= ExpToNext;
                Level++;
            }
        }
    }
}
