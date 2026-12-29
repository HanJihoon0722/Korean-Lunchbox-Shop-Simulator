// 가게 씬이 열리는 첫 몇 프레임 동안 배달 기사와 스쿠터를 바닥 밑에 미리 그려 두는 컴포넌트. 처음 나타날 때 셰이더와 텍스처를 준비하느라 화면이 끊기지 않게 한다
using System.Collections;
using Dosirak.Data;
using UnityEngine;

namespace Dosirak.Orders
{
    public class RiderWarmup : MonoBehaviour
    {
        [SerializeField] private CustomerFlowData flow;
        [SerializeField] private Camera cam;
        [Tooltip("미리 그리는 프레임 수.")]
        [SerializeField] private int frames = 4;
        [Tooltip("카메라에서 앞으로, 바닥에서 아래로 떨어진 거리(m). 화면 안이지만 바닥에 가려 보이지 않는다.")]
        [SerializeField] private Vector2 offset = new Vector2(9f, 2.5f);

        private IEnumerator Start()
        {
            var stage = new GameObject("기사 미리 그리기").transform;
            foreach (var rider in flow.RiderPrefabs)
            {
                Show(rider, stage);
                if (rider.TryGetComponent<RiderTrip>(out var trip)) Show(trip.ScooterPrefab.gameObject, stage);
            }
            for (var i = 0; i < frames; i++)
            {
                var forward = cam.transform.forward;
                forward.y = 0f;
                stage.position = new Vector3(cam.transform.position.x, -offset.y, cam.transform.position.z) + forward.normalized * offset.x;
                yield return null;
            }
            Destroy(stage.gameObject);
        }

        private static void Show(GameObject prefab, Transform stage)
        {
            var copy = Instantiate(prefab, stage);
            copy.transform.localPosition = Vector3.zero;
            foreach (var script in copy.GetComponentsInChildren<MonoBehaviour>()) script.enabled = false;
            foreach (var c in copy.GetComponentsInChildren<Collider>()) c.enabled = false;
        }
    }
}
