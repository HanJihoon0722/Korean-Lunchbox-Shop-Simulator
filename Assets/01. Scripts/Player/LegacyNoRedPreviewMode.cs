// 이 컴포넌트가 있는 씬에서만 놓을 수 없을 때 빨간 실루엣 대신 실루엣이 사라지게 하는(빨간 미리보기 이전 방식) 스위치
using UnityEngine;

namespace Dosirak.Player
{
    public class LegacyNoRedPreviewMode : MonoBehaviour
    {
        private void OnEnable() => PlacementPreview.HideBlocked = true;

        private void OnDisable() => PlacementPreview.HideBlocked = false;
    }
}
