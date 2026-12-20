// 이 컴포넌트가 있는 씬에서만 택배 상자와 쌀 포대 위 쌓기 스냅을 끄는(쌓기 기능 이전 방식) 스위치
using UnityEngine;

namespace Dosirak.Player
{
    public class LegacyNoStackMode : MonoBehaviour
    {
        private void OnEnable() => FixtureCarrier.StackSnapOff = true;

        private void OnDisable() => FixtureCarrier.StackSnapOff = false;
    }
}
