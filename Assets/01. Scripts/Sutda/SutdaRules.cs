// 섯다 화투 20장의 번호와 족보 순위, 족보 이름을 정하는 상태 없는 규칙 모음
using Dosirak.Texts;

namespace Dosirak.Sutda
{
    public static class SutdaRules
    {
        // 카드 번호는 (월 - 1) * 2 + 장. 장 0은 광이나 열끗, 1은 띠다. 화투 그림(T_Den_Hwatu)의 칸 순서와 같다.
        public const int DeckSize = 20;
        public const int BackCell = 20;

        private const int Gwang38 = 1000, Gwang18 = 910, Gwang13 = 900, Pair = 800;
        public const int Doksa = 690, Seryuk = 650;
        private const int Ali = 700, GuPing = 680, JangPing = 670, JangSa = 660;

        public static int Month(int card) => card / 2 + 1;
        public static bool Bright(int card) => card % 2 == 0 && (Month(card) == 1 || Month(card) == 3 || Month(card) == 8);

        // 두 장의 순위. 클수록 세고 같으면 비긴다. 10보다 작으면 끝수(끗)다.
        public static int Rank(int a, int b)
        {
            if (Month(a) > Month(b)) return Rank(b, a);
            int low = Month(a), high = Month(b);
            if (Bright(a) && Bright(b)) return low == 3 ? Gwang38 : high == 8 ? Gwang18 : Gwang13;
            if (low == high) return Pair + low;
            if (low == 1 && high == 2) return Ali;
            if (low == 1 && high == 4) return Doksa;
            if (low == 1 && high == 9) return GuPing;
            if (low == 1 && high == 10) return JangPing;
            if (low == 4 && high == 10) return JangSa;
            if (low == 4 && high == 6) return Seryuk;
            return (low + high) % 10;
        }

        public static bool IsGwang(int rank) => rank >= Gwang13;
        public static bool IsTtaeng(int rank) => rank > Pair && rank < Gwang13;

        // 약한 것부터 차례로 매긴 번호. 1 차이면 족보에서 바로 위아래다.
        public static int Step(int rank)
        {
            if (rank < 10) return rank;
            if (rank < Pair) return 10 + (rank - Seryuk) / 10;
            if (rank < Gwang13) return 15 + rank - Pair;
            return rank == Gwang13 ? 26 : rank == Gwang18 ? 27 : 28;
        }

        public static string Name(int rank)
        {
            switch (rank)
            {
                case Gwang38: return Loc.Get("sutda.hand.gwang38");
                case Gwang18: return Loc.Get("sutda.hand.gwang18");
                case Gwang13: return Loc.Get("sutda.hand.gwang13");
                case Pair + 10: return Loc.Get("sutda.hand.jangttaeng");
                case Ali: return Loc.Get("sutda.hand.ali");
                case Doksa: return Loc.Get("sutda.hand.doksa");
                case GuPing: return Loc.Get("sutda.hand.guping");
                case JangPing: return Loc.Get("sutda.hand.jangping");
                case JangSa: return Loc.Get("sutda.hand.jangsa");
                case Seryuk: return Loc.Get("sutda.hand.seryuk");
                case 9: return Loc.Get("sutda.hand.gabo");
                case 0: return Loc.Get("sutda.hand.mangtong");
            }
            return rank > Pair ? Loc.Get("sutda.hand.ttaeng", rank - Pair) : Loc.Get("sutda.hand.kkeut", rank);
        }
    }
}
