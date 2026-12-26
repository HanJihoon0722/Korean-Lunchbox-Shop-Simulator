// 걸은 거리에 맞춰 발소리를 내는 컴포넌트. 바닥 재질(나무 바닥재, 러그)에 따라 소리가 바뀐다
using System;
using Dosirak.Data;
using Dosirak.Placement;
using Dosirak.Player;
using UnityEngine;

namespace Dosirak.Audio
{
    [RequireComponent(typeof(CharacterController))]
    public class Footsteps : MonoBehaviour
    {
        [Serializable]
        private struct Floor
        {
            public Material material;
            public SoundData step;
        }

        [SerializeField] private PlayerController player;
        [Tooltip("재질마다 다른 발소리. 목록에 없는 바닥은 defaultStep을 쓴다.")]
        [SerializeField] private Floor[] floors;
        [SerializeField] private SoundData defaultStep;
        [Tooltip("이 빠르기(m/s)까지는 걸음, 넘으면 달리기 보폭을 쓴다.")]
        [SerializeField] private float runSpeed = 4f;
        [Tooltip("한 걸음마다 가는 거리(m).")]
        [SerializeField] private float walkStride = 1.5f;
        [SerializeField] private float runStride = 2f;
        [Tooltip("이보다 느리면(앉아 걷기, 벽에 막힘) 발소리가 없다.")]
        [SerializeField] private float quietSpeed = 1.8f;

        [Tooltip("이만큼(초) 넘게 떠 있다가 닿아야 착지 소리가 난다. 문턱에서 잠깐 뜨는 것은 세지 않는다.")]
        [SerializeField] private float landSeconds = 0.2f;

        private readonly RaycastHit[] hits = new RaycastHit[8];
        private CharacterController body;
        private float walked;
        private float airTime;

        private void Awake() => body = GetComponent<CharacterController>();

        private void LateUpdate()
        {
            if (!player.IsActive)
            {
                airTime = 0f;
                return;
            }
            if (!body.isGrounded)
            {
                airTime += Time.deltaTime;
                return;
            }
            // 뛰어내려 땅에 닿을 때도 한 번 난다.
            var landed = airTime > landSeconds;
            airTime = 0f;
            var velocity = body.velocity;
            velocity.y = 0f;
            var speed = velocity.magnitude;
            if (landed) walked = 0f;
            else
            {
                // 멈췄다가 다시 걸으면 반걸음 만에 첫 소리가 난다.
                if (speed < quietSpeed)
                {
                    walked = walkStride * 0.5f;
                    return;
                }
                walked += speed * Time.deltaTime;
                if (walked < (speed > runSpeed ? runStride : walkStride)) return;
                walked = 0f;
            }
            StepSound().Play(transform.position);
        }

        // 발밑에서 가장 위에 있는, 목록에 있는 재질을 찾는다. 러그는 충돌 상자가 트리거라 트리거까지 본다.
        private SoundData StepSound()
        {
            var sound = defaultStep;
            var nearest = float.MaxValue;
            var count = Physics.RaycastNonAlloc(transform.position + Vector3.up * 0.5f, Vector3.down, hits, 0.8f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            for (var i = 0; i < count; i++)
            {
                if (hits[i].distance >= nearest) continue;
                var material = MaterialOf(hits[i]);
                foreach (var floor in floors)
                {
                    if (material == null || floor.material != material) continue;
                    sound = floor.step;
                    nearest = hits[i].distance;
                }
            }
            return sound;
        }

        private static Material MaterialOf(RaycastHit hit)
        {
            if (hit.collider.TryGetComponent<FinishSurface>(out var finish)) return finish.TryGetFace(hit.normal, out var face) ? finish.GetFaceMaterial(face) : null;
            var renderer = hit.collider.GetComponentInChildren<MeshRenderer>();
            return renderer != null ? renderer.sharedMaterial : null;
        }
    }
}
