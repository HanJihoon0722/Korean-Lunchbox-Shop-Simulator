// 앉아 있는 사람이 말하는 동안 고개를 들어 상대를 쳐다보게 한다. 대화로 게임이 멈춰 있어도 둘레 사람들까지 계속 움직인다
using UnityEngine;

namespace Dosirak.Dishes
{
    // Animator가 뼈를 놓은 뒤(LateUpdate)에 윗몸, 목, 머리를 나눠 돌린다.
    public class TalkLook : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [Tooltip("말하는 동안 함께 움직일 둘레 사람들.")]
        [SerializeField] private Animator[] others;
        [Tooltip("몸 앞에서 고개를 돌릴 수 있는 가장 큰 각도(도). x는 옆, y는 위아래다.")]
        [SerializeField] private Vector2 limit = new Vector2(75f, 40f);
        [Tooltip("돌리는 각도를 윗몸과 목이 맡는 비율. 나머지는 머리가 맡는다.")]
        [SerializeField, Range(0f, 1f)] private float chestShare = 0.22f;
        [SerializeField, Range(0f, 1f)] private float neckShare = 0.35f;
        [SerializeField] private float turnSeconds = 0.6f;
        [Tooltip("말하는 동안 고개를 까딱이는 각도(도).")]
        [SerializeField] private float nod = 2.5f;

        private Transform chest;
        private Transform neck;
        private Transform target;
        private Vector3 aim;
        private float weight;

        public Transform Head { get; private set; }

        private void Awake()
        {
            chest = animator.GetBoneTransform(HumanBodyBones.Chest);
            neck = animator.GetBoneTransform(HumanBodyBones.Neck);
            Head = animator.GetBoneTransform(HumanBodyBones.Head);
            enabled = false;
        }

        public void Begin(Transform who)
        {
            target = who;
            SetClock(AnimatorUpdateMode.UnscaledTime);
            enabled = true;
        }

        public void End()
        {
            target = null;
            SetClock(AnimatorUpdateMode.Normal);
        }

        private void SetClock(AnimatorUpdateMode mode)
        {
            animator.updateMode = mode;
            foreach (var other in others) other.updateMode = mode;
        }

        private void LateUpdate()
        {
            weight = Mathf.MoveTowards(weight, target != null ? 1f : 0f, Time.unscaledDeltaTime / turnSeconds);
            if (weight <= 0f)
            {
                enabled = false;
                return;
            }
            // 놓아줄 때는 마지막으로 보던 쪽에서 되돌린다.
            if (target != null) aim = target.position;
            var local = transform.InverseTransformDirection(aim - Head.position);
            var yaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -limit.x, limit.x);
            var pitch = Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -limit.y, limit.y);
            pitch += nod * Mathf.Sin(Time.unscaledTime * 3.1f) * Mathf.Sin(Time.unscaledTime * 1.3f);
            var look = transform.rotation * Quaternion.Euler(pitch, yaw, 0f);
            var s = Mathf.SmoothStep(0f, 1f, weight);
            Turn(chest, look, chestShare * s);
            Turn(neck, look, neckShare * s);
            Turn(Head, look, s);
        }

        // 머리가 look을 보게 하는 회전 가운데 share만큼을 이 뼈가 맡는다. 머리 뼈의 z가 얼굴 앞이다.
        private void Turn(Transform bone, Quaternion look, float share) =>
            bone.rotation = Quaternion.Slerp(Quaternion.identity, look * Quaternion.Inverse(Head.rotation), share) * bone.rotation;
    }
}
