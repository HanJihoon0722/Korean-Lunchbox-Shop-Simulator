// 처음 불이 났을 때 소화기에 테두리와 화살표 패널을 띄우고, 들면 불을 가리켜 끄게 하는 컴포넌트. 불을 한 번 끄면 다시 나오지 않는다
using Dosirak.Cooking;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    // 다른 안내와 화살표를 함께 쓰므로 먼저 돌아 Showing을 정한다.
    [DefaultExecutionOrder(-10)]
    public class FireGuide : MonoBehaviour
    {
        [SerializeField] private Item extinguisher;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private TutorialMarker marker;
        [SerializeField] private TutorialOutline outline;
        [Tooltip("PC 화면을 보는 동안은 안내를 숨긴다.")]
        [SerializeField] private PcDesktop desktop;
        [Tooltip("소화기 바닥과 불 밑에서 화살표 기준 높이까지(m).")]
        [SerializeField] private float extinguisherHeight = 0.5f;
        [SerializeField] private float fireHeight = 0.6f;

        private FryerFire target;
        private bool held;

        // 불 끄는 법을 이미 알려 줬는지. 저장하고 되돌린다.
        public bool Taught { get; set; }
        public bool Showing { get; private set; }

        private void Update()
        {
            var fire = Taught ? null : FryerFire.Active;
            if (fire == null)
            {
                if (!Showing) return;
                Showing = false;
                Taught = true;
                marker.Hide();
                outline.Clear();
                return;
            }
            var holding = interactor.HeldWhole == extinguisher;
            if (!Showing || fire != target || holding != held)
            {
                Showing = true;
                target = fire;
                held = holding;
                outline.Clear();
                if (held) marker.Show(fire.transform, Loc.Get("fire.spray"), fireHeight);
                else
                {
                    marker.Show(extinguisher.transform, Loc.Get("fire.take"), extinguisherHeight);
                    outline.Add(extinguisher.gameObject, true);
                }
            }
            marker.SetVisible(!desktop.IsOn);
            outline.enabled = !desktop.IsOn;
        }
    }
}
