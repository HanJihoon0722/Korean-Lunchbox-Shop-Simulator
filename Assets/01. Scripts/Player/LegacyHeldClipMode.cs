// 이 컴포넌트가 있는 씬에서만 손에 든 것이 벽에 잘리게 하는(HeldItem 층 수정 이전 방식) 스위치
using UnityEngine;

namespace Dosirak.Player
{
    public class LegacyHeldClipMode : MonoBehaviour
    {
        private void OnEnable() => FixtureCarrier.HeldClipsWalls = true;

        private void OnDisable() => FixtureCarrier.HeldClipsWalls = false;
    }
}
