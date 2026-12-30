// 판돈으로 모포에 얹는 지폐 한 장. 액면 그림을 고르고, 더미 위로 날아가 조금씩 어긋나게 쌓인다
using System.Collections;
using UnityEngine;

namespace Dosirak.Sutda
{
    public class SutdaNote : MonoBehaviour
    {
        [SerializeField] private Renderer body;
        [Tooltip("한 장이 쌓이는 높이(m).")]
        [SerializeField] private float thickness = 0.0022f;
        [Tooltip("더미에서 흩어지는 거리(m)와 각도.")]
        [SerializeField] private float scatter = 0.022f;
        [SerializeField] private float turn = 16f;

        private static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");

        // 지폐 그림은 가로 둘, 세로 둘이고 왼쪽 위부터 작은 돈이다.
        public void Set(int index)
        {
            var block = new MaterialPropertyBlock();
            block.SetVector(BaseMapSt, new Vector4(0.5f, 0.5f, index % 2 * 0.5f, index < 2 ? 0.5f : 0f));
            body.SetPropertyBlock(block);
        }

        public void Put(Transform pile, int order)
        {
            var pose = Spot(pile, order);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
        }

        public IEnumerator Fly(Transform pile, int order, float seconds, float arc)
        {
            var from = new Pose(transform.position, transform.rotation);
            var to = Spot(pile, order);
            for (var t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                var s = 1f - (1f - t) * (1f - t);
                transform.SetPositionAndRotation(Vector3.Lerp(from.position, to.position, s) + Vector3.up * (Mathf.Sin(s * Mathf.PI) * arc), Quaternion.Slerp(from.rotation, to.rotation, s));
                yield return null;
            }
            transform.SetPositionAndRotation(to.position, to.rotation);
        }

        private Pose Spot(Transform pile, int order)
        {
            var side = Random.insideUnitCircle * scatter;
            return new Pose(pile.TransformPoint(new Vector3(side.x, order * thickness, side.y)), pile.rotation * Quaternion.Euler(0f, Random.Range(-turn, turn), 0f));
        }
    }
}
