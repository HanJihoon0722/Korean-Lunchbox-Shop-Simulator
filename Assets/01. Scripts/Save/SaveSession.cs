// 지금 어느 저장 칸으로 하고 있는지와 불러올 저장을 씬을 다시 여는 동안 들고 있는 정적 상태
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dosirak.Save
{
    public static class SaveSession
    {
        // 0부터 센 저장 칸. 고르기 전(메인 화면)에는 -1이다.
        public static int Slot { get; private set; } = -1;
        // 이어하는 저장. 새로 시작하거나 다 되돌린 뒤에는 null이다.
        public static SaveData Loading { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Slot = -1;
            Loading = null;
        }

        // data가 null이면 그 칸에서 새로 시작한다.
        public static AsyncOperation Play(int slot, SaveData data)
        {
            Slot = slot;
            Loading = data;
            return Reload();
        }

        public static AsyncOperation ToTitle()
        {
            Slot = -1;
            Loading = null;
            return Reload();
        }

        public static void Loaded() => Loading = null;

        private static AsyncOperation Reload() => SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }
}
