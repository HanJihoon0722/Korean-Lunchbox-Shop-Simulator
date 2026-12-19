// 이 컴포넌트가 있는 씬에서만 물건을 에임 점에 그대로 두고 겹치면 놓지 못하게 하는(옛 놓기 방식) 스위치
using UnityEngine;

namespace Dosirak.Placement
{
    public class StrictPlacementMode : MonoBehaviour
    {
        private void OnEnable() => PlaceSurface.StrictAim = true;

        private void OnDisable() => PlaceSurface.StrictAim = false;
    }
}
