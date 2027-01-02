// 앉아 있는 사람이 말하는 동안 하던 일을 멈추고 숨만 쉬며 상대를 쳐다보게 한다. 대화로 게임이 멈춰 있어도 둘레 사람들까지 계속 움직인다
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

        // 패를 쥔 채 숨만 쉬는 상태. 이 상태가 있는 사람(맞고 치는 둘)만 하던 일을 멈춘다.
        private static readonly int TalkState = Animator.StringToHash("Talk");
        private static readonly int PlayState = Animator.StringToHash("Sit");

        private Animator[] everyone;
        // 멈춘 때. 대화가 끝나면 거기부터 이어 친다.
        private float[] stopped;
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
            everyone = new Animator[others.Length + 1];
            everyone[0] = animator;
            others.CopyTo(everyone, 1);
            stopped = new float[everyone.Length];
            enabled = false;
        }

        public void Begin(Transform who)
        {
            target = who;
            for (var i = 0; i < everyone.Length; i++)
            {
                everyone[i].updateMode = AnimatorUpdateMode.UnscaledTime;
                if (!everyone[i].HasState(0, TalkState)) continue;
                stopped[i] = everyone[i].GetCurrentAnimatorStateInfo(0).normalizedTime % 1f;
                everyone[i].CrossFadeInFixedTime(TalkState, turnSeconds);
            }
            enabled = true;
        }

        public void End()
        {
            target = null;
            for (var i = 0; i < everyone.Length; i++)
            {
                everyone[i].updateMode = AnimatorUpdateMode.Normal;
                if (everyone[i].HasState(0, TalkState)) everyone[i].CrossFade(PlayState, 0.1f, 0, stopped[i]);
            }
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
