// 손님과 배달 기사가 선 자리에서 팔과 윗몸만 써서 카운터의 봉투 손잡이를 손가락에 걸고, 옆에 늘어뜨려 들고 가게 하는 컴포넌트. 봉투를 받을 때 애니메이터가 있는 몸에 붙는다
using System;
using System.Collections;
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Street;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Dosirak.Orders
{
    public class BagHand : MonoBehaviour
    {
        private static readonly HumanBodyBones[] FingerBones =
        {
            HumanBodyBones.RightIndexProximal, HumanBodyBones.RightIndexIntermediate, HumanBodyBones.RightIndexDistal,
            HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightMiddleIntermediate, HumanBodyBones.RightMiddleDistal,
            HumanBodyBones.RightRingProximal, HumanBodyBones.RightRingIntermediate, HumanBodyBones.RightRingDistal,
            HumanBodyBones.RightLittleProximal, HumanBodyBones.RightLittleIntermediate, HumanBodyBones.RightLittleDistal,
        };

        private static readonly HumanBodyBones[] LeftFingerBones = Array.ConvertAll(FingerBones, b => (HumanBodyBones)Enum.Parse(typeof(HumanBodyBones), b.ToString().Replace("Right", "Left")));

        private Animator animator;
        private BagGrabSettings settings;
        private Transform upperArm;
        private Transform wrist;
        private Transform[] fingers;
        private Quaternion[] open;
        private Transform bag;
        // 봉투가 원래 놓여 있던 자세와, 거기서 손에 늘어진 자세로 넘어간 정도(0~1).
        private Pose rest;
        private float hang;
        private float handle;
        // 손의 가로 방향과 봉투 앞뒤 중 가까운 쪽을 맞추는 부호.
        private float side = 1f;
        // 손을 goal로 뻗은 정도, 손가락을 굽힌 정도, 허리를 숙인 각도, 윗몸을 오른쪽으로 튼 각도, 고개를 돌린 정도.
        private float reach, grip, lean, twist, look;
        private bool reached;
        private Vector3 goal;
        // 손목에서 손가락 걸이까지. 지난 프레임 자세에서 잰다.
        private Vector3 hookOffset;
        private float handYaw;
        // 팔꿈치를 옆으로 내미는 거리. 사람마다 다르다.
        private float elbowOut;
        // 흔들림을 재는 봉투 무게 자리.
        private Vector3 weight;
        // 손잡이를 모을 봉투 모델과 원래 꼭짓점.
        private Mesh gathered;
        private Vector3[] spread;

        // 단체 손님이 왼손으로 드는지. 뻗어 집는 것은 오른손만 한다.
        private bool left;
        // 같은 손에 함께 든 다른 봉투들. 손은 첫 봉투가 맡고, 나머지는 그 손에 걸리기만 한다.
        private readonly List<BagHand> stacked = new List<BagHand>();
        private BagHand lead;
        // 한 손에 여럿 들었을 때 앞뒤로 벌어지는 자리. 하나면 0이다.
        private float slot, slotGoal;

        public bool Busy { get; private set; }
        public bool HasBag => bag != null;
        public bool Reaching => reach > 0f;
        // 굽힌 손가락 안쪽 자리(월드). 손잡이가 걸리는 곳이다.
        public Vector3 Hook { get; private set; }
        public float HandleHeight => handle;

        // 봉투의 겉모습만 남겨 맡는다. 원래 봉투는 부르는 쪽이 없앤다. 봉투는 놓여 있던 자리에 그대로 보인다.
        private void Copy(TakeoutBag from, BagGrabSettings grab)
        {
            settings = grab.Vary();
            animator = GetComponent<Animator>();
            upperArm = animator.GetBoneTransform(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
            wrist = animator.GetBoneTransform(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
            fingers = Array.ConvertAll(left ? LeftFingerBones : FingerBones, b => animator.GetBoneTransform(b));
            open = Array.ConvertAll(fingers, f => f.localRotation);
            // 팔 모델의 경계 상자가 뻗은 손을 덮지 않아, 카운터만 가까이 보면 손이 그려지지 않는다. 자세에 맞춰 경계를 다시 재게 한다.
            foreach (var skin in GetComponentsInChildren<SkinnedMeshRenderer>())
                if (Array.IndexOf(skin.bones, wrist) >= 0) skin.updateWhenOffscreen = true;
            bag = new GameObject("가져가는 봉투").transform;
            rest = new Pose(from.transform.position, from.transform.rotation);
            MeshFilter body = null;
            foreach (var source in from.GetComponentsInChildren<MeshRenderer>())
            {
                if (!source.enabled || !source.TryGetComponent<MeshFilter>(out var mesh)) continue;
                var copy = new GameObject(source.name);
                copy.transform.SetParent(bag, false);
                copy.transform.SetLocalPositionAndRotation(from.transform.InverseTransformPoint(source.transform.position), Quaternion.Inverse(from.transform.rotation) * source.transform.rotation);
                copy.transform.localScale = source.transform.lossyScale;
                var filter = copy.AddComponent<MeshFilter>();
                filter.sharedMesh = mesh.sharedMesh;
                copy.AddComponent<MeshRenderer>().sharedMaterials = source.sharedMaterials;
                if (body == null || filter.sharedMesh.bounds.size.sqrMagnitude > body.sharedMesh.bounds.size.sqrMagnitude) body = filter;
            }
            gathered = Instantiate(body.sharedMesh);
            spread = gathered.vertices;
            body.sharedMesh = gathered;
            // 납작한 빈 봉투는 높이만큼만 올려 잡는다.
            handle = Mathf.Min(settings.handleHeight, gathered.bounds.max.y);
            bag.SetPositionAndRotation(rest.position, rest.rotation);
            bag.SetParent(transform, true);
        }

        // 봉투를 바로 손에 건다(튜토리얼 단계 스킵).
        public void HoldNow(TakeoutBag from, BagGrabSettings grab)
        {
            Copy(from, grab);
            grip = hang = 1f;
            Gather(1f);
            weight = bag.position;
        }

        // 플레이어가 건넨 봉투를 손에 옮겨 건다. with가 있으면 그 손에 함께 건다.
        public void Accept(TakeoutBag from, BagGrabSettings grab, bool leftHand, BagHand with)
        {
            left = leftHand;
            lead = with;
            Copy(from, grab);
            weight = wrist.position + Vector3.down * handle;
            if (lead != null)
            {
                lead.stacked.Add(this);
                lead.Spread();
                slot = slotGoal;
            }
            StartCoroutine(Over(settings.handOverSeconds, t =>
            {
                hang = t;
                if (lead == null) grip = t;
                Gather(t);
            }));
        }

        // 한 손에 든 봉투들을 가운데를 기준으로 앞뒤로 벌린다.
        private void Spread()
        {
            slotGoal = -stacked.Count * 0.5f;
            for (var i = 0; i < stacked.Count; i++) stacked[i].slotGoal = slotGoal + i + 1;
        }

        // 선 자리에서 카운터의 봉투로 팔을 뻗어 손잡이를 잡아 든다. 발은 움직이지 않는다.
        public void Take(TakeoutBag from, BagGrabSettings grab, Transform body)
        {
            Copy(from, grab);
            Busy = true;
            StartCoroutine(Grab(body));
        }

        private IEnumerator Grab(Transform body)
        {
            // 손가락이 손잡이 구멍(봉투 앞뒤로 뚫림)을 지나게 손을 안쪽으로 돌린다. 어깨가 꺾일 만큼은 돌리지 않는다.
            var through = Vector3.SignedAngle(body.right, rest.rotation * Vector3.forward, Vector3.up);
            if (through > 90f) through -= 180f;
            else if (through < -90f) through += 180f;
            handYaw = Mathf.Clamp(through + Random.Range(-settings.handSpread, settings.handSpread), -60f, 15f);
            elbowOut = 0.12f + Random.Range(0f, settings.extraElbow);
            TryGetComponent<WalkStyle>(out var style);
            if (style != null) style.Paused = true;
            // 봉투를 먼저 보고 잠깐 뒤에 손을 뻗는다.
            var glance = Random.Range(0.3f, 1f) * settings.look;
            yield return Over(Random.Range(0.05f, Mathf.Max(0.05f, settings.maxPause)), t => look = t * glance);
            var from = Hook;
            var grabAt = rest.position + Vector3.up * handle;
            // 팔 길이로 모자란 만큼만 허리를 숙인다.
            var elbow = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            var arm = Vector3.Distance(upperArm.position, elbow.position) + Vector3.Distance(elbow.position, Hook);
            var spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            var need = Vector3.Distance(upperArm.position, grabAt) - arm * 0.94f;
            var bow = Mathf.Clamp(Mathf.Asin(Mathf.Clamp01(need / Mathf.Max(0.1f, upperArm.position.y - spine.position.y))) * Mathf.Rad2Deg, settings.leanRange.x, settings.leanRange.y);
            yield return Over(settings.reachSeconds, t =>
            {
                reach = t;
                look = Mathf.Lerp(glance, settings.look, t);
                lean = bow * t;
                twist = -settings.reachTwist * t;
                goal = Vector3.Lerp(from, grabAt, t) + Vector3.up * (0.05f * Mathf.Sin(t * Mathf.PI));
            });
            yield return Over(settings.gripSeconds, t =>
            {
                grip = t;
                Gather(t);
            });
            side = Mathf.Sign(Vector3.Dot(Across(), rest.rotation * Vector3.forward));
            weight = rest.position;
            var up = grabAt + Vector3.up * settings.liftHeight;
            yield return Over(settings.liftSeconds, t =>
            {
                hang = t;
                lean = bow * (1f - 0.35f * t);
                goal = Vector3.Lerp(grabAt, up, t);
            });
            // 든 높이 그대로 몸 옆까지 당긴 다음 팔을 내린다. 먼저 내리면 봉투가 상판 모서리를 뚫는다.
            var start = body.InverseTransformPoint(up);
            var hung = new Vector3(0.34f, start.y - 0.55f, 0.05f);
            for (var t = 0f; t < 1f; t += Time.deltaTime / settings.lowerSeconds)
            {
                var pull = Mathf.SmoothStep(0f, 1f, t / 0.62f);
                var drop = Mathf.SmoothStep(0f, 1f, (t - 0.42f) / 0.58f);
                goal = body.TransformPoint(new Vector3(Mathf.Lerp(start.x, hung.x, pull), Mathf.Lerp(start.y, hung.y, drop), Mathf.Lerp(start.z, hung.z, pull)));
                lean = bow * 0.65f * (1f - pull);
                twist = Mathf.Lerp(-settings.reachTwist, settings.pullTwist, pull) * (1f - drop);
                look = settings.look * (1f - pull);
                reach = 1f - Mathf.SmoothStep(0f, 1f, (t - 0.7f) / 0.3f);
                yield return null;
            }
            reach = lean = twist = look = 0f;
            Busy = false;
            if (style != null) style.Paused = false;
        }

        // 손가락 걸이가 at에 오도록 팔을 뻗는다. amount가 0이면 애니메이션대로 둔다.
        public void Reach(Vector3 at, float amount)
        {
            goal = at;
            reach = amount;
            handYaw = 0f;
        }

        // 봉투를 parent에 내려놓고 손을 편다. 놓은 봉투를 돌려준다.
        public Transform Release(Transform parent)
        {
            var released = bag;
            bag = null;
            released.SetParent(parent, true);
            StartCoroutine(Over(settings.gripSeconds, t => grip = 1f - t));
            return released;
        }

        public static IEnumerator Over(float seconds, Action<float> pose)
        {
            for (var t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                pose(Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
            pose(1f);
        }

        // 손잡이 두 개를 가운데로 모은다.
        private void Gather(float amount)
        {
            var moved = (Vector3[])spread.Clone();
            for (var i = 0; i < moved.Length; i++)
                moved[i].z *= Mathf.Lerp(1f, settings.gather, amount * Mathf.InverseLerp(handle - 0.1f, handle, moved[i].y));
            gathered.vertices = moved;
        }

        private Vector3 Across() => (fingers[9].position - fingers[0].position).normalized;

        private void OnAnimatorIK(int layer)
        {
            if (Busy)
            {
                var spine = animator.GetBoneTransform(HumanBodyBones.Spine);
                var bend = Quaternion.AngleAxis(twist, spine.parent.InverseTransformDirection(transform.up)) * Quaternion.AngleAxis(lean, spine.parent.InverseTransformDirection(transform.right));
                animator.SetBoneLocalRotation(HumanBodyBones.Spine, bend * spine.localRotation);
                animator.SetLookAtWeight(look, 0f, 1f);
                animator.SetLookAtPosition(bag.position + Vector3.up * handle * 0.5f);
                // 팔꿈치가 옆으로 들리지 않게 아래로 늘어뜨린다.
                animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, reach * 0.8f);
                animator.SetIKHintPosition(AvatarIKHint.RightElbow, upperArm.position + transform.right * elbowOut - transform.up * 0.45f - transform.forward * 0.05f);
            }
            if (reach <= 0f && !reached) return;
            reached = reach > 0f;
            animator.SetIKPositionWeight(AvatarIKGoal.RightHand, reach);
            if (reached) animator.SetIKPosition(AvatarIKGoal.RightHand, goal - hookOffset);
        }

        private void LateUpdate()
        {
            if (fingers == null || lead != null) return;
            var mirror = left ? -1f : 1f;
            // 봉투가 다리에 파묻히지 않게 팔을 조금 벌린다.
            if (bag != null) upperArm.rotation = Quaternion.AngleAxis(settings.carrySpread * mirror * hang * (1f - reach), transform.forward) * upperArm.rotation;
            if (reach > 0f)
            {
                var along = fingers[3].position - wrist.position;
                var now = Quaternion.LookRotation(along, Vector3.Cross(along, Across()));
                var want = Quaternion.Euler(settings.handPitch, transform.eulerAngles.y + handYaw, 0f);
                wrist.rotation = Quaternion.Slerp(Quaternion.identity, want * Quaternion.Inverse(now), reach) * wrist.rotation;
            }
            for (var i = 0; i < fingers.Length; i++) fingers[i].localRotation = open[i];
            var across = Across();
            for (var i = 0; i < fingers.Length; i++) fingers[i].rotation = Quaternion.AngleAxis(settings.curl[i % 3] * mirror * grip, across) * fingers[i].rotation;
            // 가운뎃손가락과 약손가락 마디들의 가운데가 손잡이가 걸리는 곳이다.
            var sum = Vector3.zero;
            for (var i = 3; i < 9; i++) sum += fingers[i].position;
            Hook = sum / 6f;
            hookOffset = Hook - wrist.position;
            if (bag == null) return;

            Hang(Hook, across);
            foreach (var other in stacked) other.Hang(Hook, across);
        }

        // 손가락 걸이(hook)에 봉투를 늘어뜨린다. 여럿이면 자리만큼 앞뒤로 비껴 벌어진다.
        private void Hang(Vector3 hook, Vector3 across)
        {
            slot = Mathf.MoveTowards(slot, slotGoal, Time.deltaTime * 4f);
            weight = Vector3.Lerp(weight, hook + Vector3.down * handle, settings.swing * Time.deltaTime);
            var flat = Vector3.ProjectOnPlane(across * side, Vector3.up);
            var turn = flat.sqrMagnitude > 0.1f ? Quaternion.LookRotation(flat) : Quaternion.Euler(0f, bag.eulerAngles.y, 0f);
            var rotation = Quaternion.FromToRotation(Vector3.up, hook - weight) * turn * Quaternion.Euler(-slot * settings.stackAngle, 0f, 0f);
            var position = hook + turn * Vector3.forward * (slot * settings.stackShift) - rotation * Vector3.up * handle;
            bag.SetPositionAndRotation(Vector3.Lerp(rest.position, position, hang), Quaternion.Slerp(rest.rotation, rotation, hang));
        }

        private void OnDestroy()
        {
            if (gathered != null) Destroy(gathered);
        }
    }
}
