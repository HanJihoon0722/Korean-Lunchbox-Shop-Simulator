// 스토리 단체를 배달하는 날의 봉고 모습. 차를 앞으로 꺼내 뒷문을 연 모델로 바꾸고, 차 위에 메뉴와 실은 개수를 모자라면 빨간색, 다 차면 초록색으로 띄운다
using Dosirak.Texts;
using TMPro;
using UnityEngine;

namespace Dosirak.Orders
{
    public class DeliveryVan : MonoBehaviour
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private StoryGroup story;
        [Tooltip("평소 모습과 몸통 충돌 상자. 배달날에는 끈다.")]
        [SerializeField] private GameObject closedLook;
        [SerializeField] private Collider closedBody;
        [Tooltip("뒷문을 연 모습, 짐칸 충돌 상자, 차 위 글자. 배달날에만 켠다.")]
        [SerializeField] private GameObject openLook;
        [Tooltip("배달날 차를 앞으로 꺼내는 거리(m).")]
        [SerializeField] private float pullOut = 2.4f;
        [Tooltip("출근 자리. 차의 자식이지만 차를 꺼내도 제자리에 둔다.")]
        [SerializeField] private Transform arrivePoint;

        [Header("차 위 글자")]
        [SerializeField] private TMP_Text sign;
        [SerializeField] private Color missingColor = new Color(0.95f, 0.2f, 0.16f);
        [SerializeField] private Color readyColor = new Color(0.25f, 0.85f, 0.3f);

        private Vector3 home;
        private Pose arrive;
        private bool delivering;

        private void Awake()
        {
            home = transform.position;
            arrive = new Pose(arrivePoint.position, arrivePoint.rotation);
            openLook.SetActive(false);
        }

        private void OnEnable() => day.DayStarted += Refresh;
        private void OnDisable() => day.DayStarted -= Refresh;

        private void Refresh()
        {
            delivering = story.IsDeliveryDay;
            closedLook.SetActive(!delivering);
            closedBody.enabled = !delivering;
            openLook.SetActive(delivering);
            transform.position = home + (delivering ? transform.forward * pullOut : Vector3.zero);
            arrivePoint.SetPositionAndRotation(arrive.position, arrive.rotation);
        }

        private void LateUpdate()
        {
            if (!delivering || story.Active == null) return;
            var order = story.Active;
            sign.text = Loc.Get("van.sign", order.Menu.DisplayName, story.Loaded, order.Count);
            sign.color = story.Missing > 0 ? missingColor : readyColor;
            // 글자는 늘 플레이어를 본다.
            var away = sign.transform.position - Camera.main.transform.position;
            away.y = 0f;
            if (away.sqrMagnitude > 0.01f) sign.transform.rotation = Quaternion.LookRotation(away);
        }
    }
}
