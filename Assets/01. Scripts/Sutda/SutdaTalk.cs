// 섯다 상대가 패와 결과에 맞춰 할 말의 상황 이름을 고르는 규칙. 이름은 문자열 표 sutda.line.의 뒷부분이다
namespace Dosirak.Sutda
{
    public static class SutdaTalk
    {
        private const int Streak = 3;
        private const int LowKkeut = 3;

        // 상대가 자기 패를 깐 직후.
        public static string Reveal(int theirs)
        {
            if (SutdaRules.IsGwang(theirs)) return "showGwang";
            if (SutdaRules.IsTtaeng(theirs)) return "showTtaeng";
            if (theirs >= SutdaRules.Doksa) return "showDoksa";
            if (theirs >= SutdaRules.Seryuk) return "showSpecial";
            if (theirs >= 7) return "showHigh";
            if (theirs > LowKkeut) return "showMid";
            return theirs > 0 ? "showLow" : "showZero";
        }

        // 결과가 나왔을 때. 드문 일부터 본다. streak은 내 연승(+)과 연패(-)다. 이름의 win과 lose는 상대 쪽에서 본 것이다.
        public static string Result(int mine, int theirs, int streak)
        {
            if (mine == theirs) return "draw";
            var close = System.Math.Abs(SutdaRules.Step(mine) - SutdaRules.Step(theirs)) == 1;
            if (mine > theirs)
            {
                if (SutdaRules.IsGwang(mine)) return "loseGwang";
                if (SutdaRules.IsTtaeng(mine) && theirs <= LowKkeut) return "loseBig";
                if (close) return "loseClose";
                return streak >= Streak ? "loseStreak" : "lose";
            }
            if (SutdaRules.IsGwang(theirs)) return "winGwang";
            if (SutdaRules.IsTtaeng(mine)) return "winTtaeng";
            if (SutdaRules.IsTtaeng(theirs) && mine <= LowKkeut) return "winBig";
            if (mine == 0) return "winZero";
            if (theirs <= LowKkeut) return "winLow";
            if (close) return "winClose";
            return streak <= -Streak ? "winStreak" : "win";
        }
    }
}
