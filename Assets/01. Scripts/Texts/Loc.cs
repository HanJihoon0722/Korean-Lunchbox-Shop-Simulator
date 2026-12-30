// 문자열 표에서 키로 지금 언어의 글자를 찾아 주는 상태 없는 정적 도우미
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Dosirak.Texts
{
    public static class Loc
    {
        public const string UiTable = "UI";
        public const string NamesTable = "Names";

        // UI 표의 글자.
        public static string Get(string key) => LocalizationSettings.StringDatabase.GetLocalizedString(UiTable, key);

        // UI 표의 글자에 값을 끼운다. 표 값에는 {0}, {0:N0}처럼 적는다.
        public static string Get(string key, params object[] args) => string.Format(Get(key), args);

        // UI 표에 키가 있는지. 번호를 붙인 대사가 몇 개인지 셀 때 쓴다.
        public static bool Has(string key) => LocalizationSettings.StringDatabase.GetTable(UiTable).SharedData.Contains(key);

        // 이름 필드(LocalizedString)의 글자. 비어 있으면 빈 글자.
        public static string Get(LocalizedString text) => text == null || text.IsEmpty ? "" : text.GetLocalizedString();
    }
}
