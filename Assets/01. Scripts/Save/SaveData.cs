// 저장 파일 하나에 담기는 값들. 다음 날 아침 영업 전의 모습이라 손님과 익힌 음식은 들어 있지 않다
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dosirak.Save
{
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        // 저장한 실제 시각(DateTime.Ticks, 이 컴퓨터 시간).
        public long savedAt;
        public string shopName;
        public int day;
        public int money;
        public float rating;
        public int level;
        public int exp;

        public int storiesTaken;
        public bool storyActive;
        public int storyDeliveryDay;
        public float phoneChance;
        public bool phoneCalled;
        public bool groupTaught;
        // 소화기로 불 끄는 법을 이미 알려 줬는지.
        public bool fireTaught;
        // 설거지 알바에서 닦기 시작한 접시 수. 두 번째 접시는 반드시 깨진다.
        public int dishesStarted;
        // 레벨이 올라 열린 뒤 상점에서 이미 본 상품. 상점에서 NEW로 보이지 않는다.
        public List<string> seenProducts = new List<string>();

        // 워터멜론 앱에서 고른 곡의 이름 키. 고르지 않았으면 비어 있다.
        public string music;
        public bool musicPlaying;

        public List<SavedFixture> fixtures = new List<SavedFixture>();
        public List<SavedBox> boxes = new List<SavedBox>();
        public List<SavedParcel> parcels = new List<SavedParcel>();
        public List<SavedFinish> finishes = new List<SavedFinish>();
        // 담는 쪽이 늘 담긴 쪽보다 앞에 온다.
        public List<SavedItem> items = new List<SavedItem>();
    }

    // 옮길 수 있는 기구와 장식 하나.
    [Serializable]
    public class SavedFixture
    {
        // 처음부터 씬에 있던 기구면 씬 안의 자리 이름, 산 것이나 보상이면 비어 있고 origin이 그 상품이다.
        public string sceneKey;
        public string origin;
        public Vector3 position;
        public Quaternion rotation;
        public List<SavedWell> wells = new List<SavedWell>();
        public float oilLevel;
        public float oilDirt;
        public bool burning;
        public float cookLeft;
    }

    // 작업대에 판 트레이 홈 하나.
    [Serializable]
    public class SavedWell
    {
        public Vector2 center;
        public float yaw;
        public int kind;
    }

    // 놓여 있는 택배 상자 하나. 봉지 상자의 내용물은 items에 있다.
    [Serializable]
    public class SavedBox
    {
        public string product;
        public Vector3 position;
        public Quaternion rotation;
    }

    // 주문했지만 아직 오지 않은 택배.
    [Serializable]
    public class SavedParcel
    {
        public string product;
        public int count;
        public float seconds;
    }

    // 바닥재나 벽지를 바른 면 하나.
    [Serializable]
    public class SavedFinish
    {
        public string sceneKey;
        public int face;
        public string finish;
    }

    public enum ItemPlace
    {
        // 바닥이나 작업대 위. position과 rotation은 월드 값이다.
        World,
        // 손에 듦.
        Held,
        // owner번 기구의 slot번째 투입구(튀김기 칸, 워머 칸, 밥솥 등).
        Dock,
        // owner번 기구의 slot번째 홈.
        Well,
        // owner번 상자의 slot번째 칸.
        Box,
        // owner번 물건 위에 겹침(트레이, 보울, 뚜껑 더미).
        Nest,
        // 손에 든 owner번 물건 위에 얹혀 함께 들림(쌀 포대). position과 rotation은 그 물건 기준이다.
        Rider,
    }

    [Serializable]
    public class SavedItem
    {
        public string kind;
        public ItemPlace place;
        public int owner;
        public int slot;
        public Vector3 position;
        public Quaternion rotation;
        // 봉지나 트레이에 담긴 낱개의 종류와 개수.
        public string pieceKind;
        public int pieceCount;
        // 사각 도시락에 담긴 반찬 종류.
        public List<string> sides = new List<string>();
        // 쌀(g)이나 남은 비닐봉투 장수, 영수증 번호.
        public int amount;
        // 내솥의 물이나 식용유 통의 더러움(0~1).
        public float level;
        // 영수증의 배달 앱 이름과 메뉴.
        public string appName;
        public List<string> menus = new List<string>();
    }
}
