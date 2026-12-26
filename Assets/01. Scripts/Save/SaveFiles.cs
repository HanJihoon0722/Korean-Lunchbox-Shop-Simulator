// 저장 칸마다 파일 하나를 읽고 쓰고 지우는 상태 없는 도우미. 쓰다가 꺼져도 앞의 저장이 남도록 임시 파일에 다 쓴 뒤 바꿔 넣는다
using System;
using System.IO;
using UnityEngine;

namespace Dosirak.Save
{
    public static class SaveFiles
    {
        public const int SlotCount = 3;

        private static string PathOf(int slot) => Path.Combine(Application.persistentDataPath, "Saves", $"slot{slot + 1}.json");

        public static bool Exists(int slot) => File.Exists(PathOf(slot));

        // 없거나 망가져 읽을 수 없으면 null이다.
        public static SaveData Read(int slot)
        {
            if (!Exists(slot)) return null;
            try
            {
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(PathOf(slot)));
                return data != null && data.day > 0 ? data : null;
            }
            catch (Exception e)
            {
                Debug.LogError($"{slot + 1}번 저장을 읽지 못했다. {e.Message}");
                return null;
            }
        }

        public static void Write(int slot, SaveData data)
        {
            var path = PathOf(slot);
            var temp = path + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(temp, JsonUtility.ToJson(data));
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            catch (Exception e)
            {
                Debug.LogError($"{slot + 1}번 칸에 저장하지 못했다. {e.Message}");
            }
        }

        public static void Delete(int slot) => File.Delete(PathOf(slot));

        // 가장 최근에 저장한 것. 하나도 없으면 null이다.
        public static SaveData Newest()
        {
            SaveData newest = null;
            for (var i = 0; i < SlotCount; i++)
            {
                var data = Read(i);
                if (data != null && (newest == null || data.savedAt > newest.savedAt)) newest = data;
            }
            return newest;
        }
    }
}
