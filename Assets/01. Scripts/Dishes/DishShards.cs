// 깨진 접시의 조각들. 눈앞에서 흩어지며 아래로 떨어진다
using UnityEngine;

namespace Dosirak.Dishes
{
    public class DishShards : MonoBehaviour
    {
        [SerializeField] private MeshRenderer[] pieces;
        [Tooltip("바깥으로 튀는 빠르기와 앞으로 튀는 빠르기(m/초, 최소와 최대).")]
        [SerializeField] private Vector2 outSpeed = new Vector2(0.12f, 0.4f);
        [SerializeField] private Vector2 upSpeed = new Vector2(0.02f, 0.2f);
        [Tooltip("도는 빠르기(도/초)의 최대.")]
        [SerializeField] private float spin = 420f;
        [SerializeField] private float gravity = 3.2f;
        [Tooltip("금이 간 채로 멈춰 있는 시간(초).")]
        [SerializeField] private float holdSeconds = 0.12f;

        private Vector3[] speeds;
        private Vector3[] spins;
        private float age;

        // look은 접시에 쓰던 값(남은 때)이라 조각에도 때가 이어진다.
        public void Burst(MaterialPropertyBlock look)
        {
            speeds = new Vector3[pieces.Length];
            spins = new Vector3[pieces.Length];
            for (var i = 0; i < pieces.Length; i++)
            {
                pieces[i].SetPropertyBlock(look);
                var away = Vector3.ProjectOnPlane(pieces[i].transform.position - transform.position, transform.up).normalized;
                speeds[i] = away * Random.Range(outSpeed.x, outSpeed.y) + transform.up * Random.Range(upSpeed.x, upSpeed.y);
                spins[i] = Random.onUnitSphere * Random.Range(spin * 0.3f, spin);
            }
        }

        private void Update()
        {
            age += Time.deltaTime;
            if (age < holdSeconds) return;
            for (var i = 0; i < pieces.Length; i++)
            {
                speeds[i] += Vector3.down * (gravity * Time.deltaTime);
                pieces[i].transform.position += speeds[i] * Time.deltaTime;
                pieces[i].transform.Rotate(spins[i] * Time.deltaTime, Space.World);
            }
        }
    }
}
