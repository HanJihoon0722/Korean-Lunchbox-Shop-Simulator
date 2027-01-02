// 같은 걷기 애니메이션 위에 사람마다 다른 속도, 팔 흔들기, 자세, 고갯짓을 조금씩 얹는 컴포넌트. 행인과 손님의 애니메이터가 있는 몸에 붙는다
using Dosirak.Data;
using UnityEngine;

namespace Dosirak.Street
{
    // 봉투를 든 손(BagHand)이 맨 나중에 맞추도록 먼저 돌린다.
    [DefaultExecutionOrder(-10)]
    public class WalkStyle : MonoBehaviour
    {
        private class Bone
        {
            private readonly Transform bone;
            private Quaternion plain, styled;

            public Bone(Transform bone)
            {
                this.bone = bone;
                plain = styled = bone.localRotation;
            }

            public Vector3 Position => bone.position;

            // 애니메이터가 이번 프레임에 자세를 다시 쓰지 않았으면(일시 정지 등) 얹은 것을 먼저 걷어 내 겹쳐 쌓이지 않게 한다.
            public void Restore()
            {
                if (bone.localRotation == styled) bone.localRotation = plain;
                plain = bone.localRotation;
            }

            public void Turn(float degrees, Vector3 axis) => bone.rotation = Quaternion.AngleAxis(degrees, axis) * bone.rotation;
            public void Keep() => styled = bone.localRotation;
        }

        private Bone spine, chest, head, leftArm, rightArm, leftElbow, rightElbow, leftFoot, rightFoot;
        private Bone[] turned;
        private float leftSwing, rightSwing, armOut, leftBend, rightBend, lean, shoulderTurn, headDown, glance, glanceSpeed, seed;
        // 봉투를 집는 동안 걸음새를 걷어 내는 정도(1이면 그대로 얹는다).
        private float weight = 1f;

        // 걷는 속도에 곱하는 값.
        public float Pace { get; private set; } = 1f;
        // 봉투를 집는 동안은 팔과 허리를 BagHand가 맡는다.
        public bool Paused { get; set; }

        // 이미 걸음새가 있으면 그대로 쓴다. 행인이 손님이 되었다가 돌아가도 같은 사람으로 걷는다.
        public static WalkStyle Of(Animator animator, WalkStyleSettings range)
        {
            if (animator.TryGetComponent<WalkStyle>(out var style)) return style;
            style = animator.gameObject.AddComponent<WalkStyle>();
            style.Roll(animator, range);
            return style;
        }

        private void Roll(Animator animator, WalkStyleSettings range)
        {
            Bone Get(HumanBodyBones bone) => new Bone(animator.GetBoneTransform(bone));
            spine = Get(HumanBodyBones.Spine);
            chest = Get(HumanBodyBones.Chest);
            head = Get(HumanBodyBones.Head);
            leftArm = Get(HumanBodyBones.LeftUpperArm);
            rightArm = Get(HumanBodyBones.RightUpperArm);
            leftElbow = Get(HumanBodyBones.LeftLowerArm);
            rightElbow = Get(HumanBodyBones.RightLowerArm);
            leftFoot = Get(HumanBodyBones.LeftFoot);
            rightFoot = Get(HumanBodyBones.RightFoot);
            turned = new[] { spine, chest, head, leftArm, rightArm, leftElbow, rightElbow };
            Pace = Pick(range.pace);
            leftSwing = Pick(range.armSwing);
            rightSwing = Pick(range.armSwing);
            armOut = Pick(range.armOut);
            leftBend = Pick(range.elbowBend);
            rightBend = Pick(range.elbowBend);
            lean = Pick(range.lean);
            shoulderTurn = Pick(range.shoulderTurn);
            headDown = Pick(range.headDown);
            glance = Pick(range.glance);
            glanceSpeed = range.glanceSpeed;
            seed = Random.value * 100f;
        }

        // 다른 몸으로 바뀌는 손님(전화로 부른 단체 손님)이 걸어오던 사람의 걸음새를 이어받는다.
        public void CopyFrom(WalkStyle other)
        {
            Pace = other.Pace;
            leftSwing = other.leftSwing;
            rightSwing = other.rightSwing;
            armOut = other.armOut;
            leftBend = other.leftBend;
            rightBend = other.rightBend;
            lean = other.lean;
            shoulderTurn = other.shoulderTurn;
            headDown = other.headDown;
            glance = other.glance;
            seed = other.seed;
        }

        private static float Pick(Vector2 range) => Random.Range(range.x, range.y);

        private void LateUpdate()
        {
            foreach (var bone in turned) bone.Restore();
            weight = Mathf.MoveTowards(weight, Paused ? 0f : 1f, Time.deltaTime * 4f);
            if (weight > 0f)
            {
                var right = transform.right;
                var up = transform.up;
                var forward = transform.forward;
                // 앞으로 나간 발과 반대쪽 어깨가 나가게 한다. 서 있으면 두 발이 나란해 0에 가깝다.
                var step = Mathf.Clamp(Vector3.Dot(leftFoot.Position - rightFoot.Position, forward) / 0.35f, -1f, 1f);
                var turn = shoulderTurn * step * weight;
                spine.Turn(lean * weight, right);
                chest.Turn(turn, up);
                // 윗몸을 따라 돌아간 고개를 되돌리고 둘러보기를 얹는다.
                var around = (Mathf.PerlinNoise(seed, Time.time * glanceSpeed) * 2f - 1f) * glance;
                head.Turn(around * weight - turn, up);
                head.Turn((headDown - lean) * weight, right);
                Arm(leftArm, leftElbow, leftSwing, leftBend, -1f, right, up, forward);
                Arm(rightArm, rightElbow, rightSwing, rightBend, 1f, right, up, forward);
            }
            foreach (var bone in turned) bone.Keep();
        }

        private void Arm(Bone arm, Bone elbow, float swing, float bend, float side, Vector3 right, Vector3 up, Vector3 forward)
        {
            var along = elbow.Position - arm.Position;
            var ahead = Mathf.Atan2(Vector3.Dot(along, forward), -Vector3.Dot(along, up)) * Mathf.Rad2Deg;
            arm.Turn(-ahead * (swing - 1f) * weight, right);
            arm.Turn(armOut * side * weight, forward);
            elbow.Turn(-bend * weight, right);
        }
    }
}
