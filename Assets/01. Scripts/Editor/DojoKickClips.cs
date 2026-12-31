// 태권도장 관장의 결투 동작(겨루기 자세, 좌우 차기, 머리 위 차기)을 뼈대 계산으로 만들어 애니메이션 에셋으로 저장하는 메뉴
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Dosirak.EditorTools
{
    public static class DojoKickClips
    {
        private const string Folder = "Assets/05. Art/Animations/";
        // 발이 화면에 닿는 때(초). KickDuel.windup과 같아야 한다.
        private const float Impact = 0.75f;

        // 한 순간의 자세. 발 자리는 대표 기준(m)이고 x+가 오른발 쪽(화면 왼쪽)이다. 발바닥 방향은 카메라(+Z) 쪽이다.
        private struct Key
        {
            public float Time;
            public Vector3 Foot;
            public Vector3 Toe;
            public Vector3 Lean;
            public Vector3 Shift;
            public Key(float time, Vector3 foot, Vector3 toe, Vector3 lean, Vector3 shift) { Time = time; Foot = foot; Toe = toe; Lean = lean; Shift = shift; }
        }

        [MenuItem("Dosirak/태권도장 결투 동작 만들기")]
        public static void Build()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/03. Prefabs/Characters/P_Char_DojoMaster.prefab");
            var body = UnityEngine.Object.Instantiate(prefab);
            body.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            try
            {
                var rest = new Vector3(0.19f, 0.13f, -0.01f);
                var up = Vector3.up;
                // 발을 옆으로 접어 들고 버티다가(예고) 화면 한쪽으로 쭉 뻗는다.
                var side = new[]
                {
                    new Key(0f, rest, new Vector3(0f, 0f, 1f), Vector3.zero, Vector3.zero),
                    new Key(0.22f, new Vector3(0.42f, 0.95f, 0.22f), new Vector3(0.3f, 0.2f, 1f), new Vector3(-4f, 0f, 10f), new Vector3(-0.05f, 0f, 0f)),
                    new Key(0.6f, new Vector3(0.46f, 1.02f, 0.14f), new Vector3(0.3f, 0.4f, 1f), new Vector3(-7f, 0f, 13f), new Vector3(-0.07f, 0f, -0.03f)),
                    new Key(Impact, new Vector3(0.12f, 1.46f, 0.84f), up, new Vector3(-12f, 0f, 16f), new Vector3(-0.08f, 0f, 0.05f)),
                    new Key(0.88f, new Vector3(0.14f, 1.44f, 0.82f), up, new Vector3(-12f, 0f, 16f), new Vector3(-0.08f, 0f, 0.05f)),
                    new Key(1.02f, new Vector3(0.36f, 0.85f, 0.3f), new Vector3(0f, 0.3f, 1f), new Vector3(-4f, 0f, 8f), new Vector3(-0.03f, 0f, 0f)),
                    new Key(1.2f, rest, new Vector3(0f, 0f, 1f), Vector3.zero, Vector3.zero),
                };
                // 다리를 옆으로 높이 펴 들고 버티다가(예고) 머리 높이로 화면을 가로질러 휩쓴다.
                var high = new[]
                {
                    new Key(0f, rest, new Vector3(0f, 0f, 1f), Vector3.zero, Vector3.zero),
                    new Key(0.25f, new Vector3(0.78f, 1.45f, 0.05f), new Vector3(0.5f, 1f, 0.2f), new Vector3(0f, 0f, 24f), new Vector3(-0.12f, 0f, 0f)),
                    new Key(0.6f, new Vector3(0.82f, 1.6f, -0.02f), new Vector3(0.5f, 1f, 0.2f), new Vector3(0f, 0f, 28f), new Vector3(-0.14f, 0f, -0.02f)),
                    new Key(0.68f, new Vector3(0.5f, 1.52f, 0.66f), up, new Vector3(-10f, -10f, 26f), new Vector3(-0.14f, 0.06f, 0.04f)),
                    new Key(Impact, new Vector3(0.02f, 1.47f, 0.84f), up, new Vector3(-14f, -20f, 24f), new Vector3(-0.12f, 0.1f, 0.06f)),
                    new Key(0.84f, new Vector3(-0.52f, 1.46f, 0.62f), up, new Vector3(-12f, -36f, 20f), new Vector3(-0.1f, 0.06f, 0.04f)),
                    new Key(1f, new Vector3(-0.1f, 0.8f, 0.4f), new Vector3(0f, 0.3f, 1f), new Vector3(-4f, -14f, 8f), new Vector3(-0.03f, 0f, 0f)),
                    new Key(1.2f, rest, new Vector3(0f, 0f, 1f), Vector3.zero, Vector3.zero),
                };
                var guard = new[]
                {
                    new Key(0f, rest, new Vector3(0f, 0f, 1f), Vector3.zero, Vector3.zero),
                    new Key(0.25f, rest, new Vector3(0f, 0f, 1f), new Vector3(1.5f, 0f, 1.5f), new Vector3(-0.015f, -0.02f, 0f)),
                    new Key(0.5f, rest, new Vector3(0f, 0f, 1f), Vector3.zero, Vector3.zero),
                    new Key(0.75f, rest, new Vector3(0f, 0f, 1f), new Vector3(1.5f, 0f, -1.5f), new Vector3(0.015f, -0.02f, 0f)),
                    new Key(1f, rest, new Vector3(0f, 0f, 1f), Vector3.zero, Vector3.zero),
                };
                Add("Guard", Bake(body, guard, true, "AN_DojoMaster_Guard", true), null);
                Add("KickRight", Bake(body, side, true, "AN_DojoMaster_KickRight", false), "Guard");
                Add("KickLeft", Bake(body, side, false, "AN_DojoMaster_KickLeft", false), "Guard");
                Add("KickHigh", Bake(body, high, true, "AN_DojoMaster_KickHigh", false), "Guard");
                AssetDatabase.SaveAssets();
            }
            finally { UnityEngine.Object.DestroyImmediate(body); }
        }

        // 오른발 자세를 그대로, 또는 좌우를 뒤집어 왼발로 굽는다. 팔짱 낀 윗몸은 원래 발차기의 첫 순간을 쓴다.
        private static AnimationClip Bake(GameObject body, Key[] keys, bool right, string name, bool loop)
        {
            var source = AssetDatabase.LoadAssetAtPath<AnimationClip>(Folder + "AN_DojoMaster_Kick.anim");
            var bones = body.GetComponentsInChildren<Transform>();
            Transform Bone(string bone) => Array.Find(bones, b => b.name == bone);
            var (a, b2) = right ? ("Right", "Left") : ("Left", "Right");
            var hips = Bone("Hips");
            var head = Bone("Neck");
            var face = Bone("Head");
            // 플레이어를 똑바로 보는 얼굴은 원래 발차기의 끝 순간에서 가져온다.
            source.SampleAnimation(body, source.length);
            var headTurn = head.rotation;
            var faceTurn = face.localRotation;
            var kick = new[] { Bone(a + "UpLeg"), Bone(a + "Leg"), Bone(a + "Foot"), Bone(a + "ToeBase") };
            var stand = new[] { Bone(b2 + "UpLeg"), Bone(b2 + "Leg"), Bone(b2 + "Foot"), Bone(b2 + "ToeBase") };
            var moving = new[] { hips, head, face, kick[0], kick[1], kick[2], stand[0], stand[1], stand[2] };
            var mirror = right ? 1f : -1f;
            Vector3 Flip(Vector3 v) => new Vector3(v.x * mirror, v.y, v.z);

            var clip = new AnimationClip { frameRate = 60f };
            foreach (var binding in AnimationUtility.GetCurveBindings(source))
            {
                var value = AnimationUtility.GetEditorCurve(source, binding).Evaluate(0f);
                AnimationUtility.SetEditorCurve(clip, binding, new AnimationCurve(new Keyframe(0f, value)));
            }
            var rotations = new Dictionary<Transform, AnimationCurve[]>();
            foreach (var m in moving) rotations[m] = new[] { new AnimationCurve(), new AnimationCurve(), new AnimationCurve(), new AnimationCurve() };
            var hipPath = new[] { new AnimationCurve(), new AnimationCurve(), new AnimationCurve() };
            var previous = new Dictionary<Transform, Quaternion>();

            var end = keys[keys.Length - 1].Time;
            var frames = Mathf.RoundToInt(end * 60f);
            for (var f = 0; f <= frames; f++)
            {
                var time = f / 60f;
                source.SampleAnimation(body, 0f);
                var standFoot = stand[2].position;
                var standTurn = stand[2].rotation;
                var pose = At(keys, time);
                hips.position += Flip(pose.Shift);
                hips.rotation = Quaternion.Euler(pose.Lean.x, pose.Lean.y * mirror, pose.Lean.z * mirror) * hips.rotation;
                // 얼굴은 기울어도 플레이어를 본다.
                head.rotation = Quaternion.Slerp(head.rotation, headTurn, 0.8f);
                face.localRotation = faceTurn;
                Reach(stand, standFoot, Vector3.forward);
                stand[2].rotation = standTurn;
                var lift = Mathf.InverseLerp(0.13f, 0.9f, pose.Foot.y);
                Reach(kick, Flip(pose.Foot), new Vector3(0.5f * mirror * lift, 0.6f * lift, 1f));
                var toe = kick[3].position - kick[2].position;
                if (lift > 0f)
                {
                    var wanted = Quaternion.FromToRotation(toe, Flip(pose.Toe)) * kick[2].rotation;
                    kick[2].rotation = Quaternion.Slerp(kick[2].rotation, wanted, lift);
                }
                foreach (var m in moving)
                {
                    var q = m.localRotation;
                    if (previous.TryGetValue(m, out var p) && Quaternion.Dot(p, q) < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                    previous[m] = q;
                    for (var c = 0; c < 4; c++) rotations[m][c].AddKey(new Keyframe(time, q[c]));
                }
                for (var c = 0; c < 3; c++) hipPath[c].AddKey(new Keyframe(time, hips.localPosition[c]));
            }
            foreach (var m in moving)
                for (var c = 0; c < 4; c++) Set(clip, body, m, "m_LocalRotation." + "xyzw"[c], rotations[m][c]);
            for (var c = 0; c < 3; c++) Set(clip, body, hips, "m_LocalPosition." + "xyz"[c], hipPath[c]);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            var path = Folder + name + ".anim";
            var old = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            clip.name = name;
            if (old == null)
            {
                AssetDatabase.CreateAsset(clip, path);
                return clip;
            }
            EditorUtility.CopySerialized(clip, old);
            return old;
        }

        private static void Set(AnimationClip clip, GameObject body, Transform bone, string property, AnimationCurve curve)
        {
            for (var i = 0; i < curve.length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
            }
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(AnimationUtility.CalculateTransformPath(bone, body.transform), typeof(Transform), property), curve);
        }

        // 예고 자세까지는 부드럽게, 발을 뻗을 때는 빠르게 튀어 나가게 잇는다.
        private static Key At(Key[] keys, float time)
        {
            var i = 0;
            while (i < keys.Length - 2 && time > keys[i + 1].Time) i++;
            var from = keys[i];
            var to = keys[i + 1];
            var t = Mathf.Clamp01((time - from.Time) / (to.Time - from.Time));
            t = Mathf.SmoothStep(0f, 1f, t);
            return new Key(time, Vector3.Lerp(from.Foot, to.Foot, t), Vector3.Slerp(from.Toe.normalized, to.Toe.normalized, t), Vector3.Lerp(from.Lean, to.Lean, t), Vector3.Lerp(from.Shift, to.Shift, t));
        }

        // 두 뼈로 발목을 목표에 댄다. knee는 무릎이 꺾이는 방향이다.
        private static void Reach(Transform[] leg, Vector3 target, Vector3 knee)
        {
            var root = leg[0].position;
            var upper = Vector3.Distance(leg[0].position, leg[1].position);
            var lower = Vector3.Distance(leg[1].position, leg[2].position);
            var to = target - root;
            var length = Mathf.Min(to.magnitude, (upper + lower) * 0.995f);
            var line = to.normalized;
            var bend = Vector3.ProjectOnPlane(knee, line).normalized;
            var along = (upper * upper - lower * lower + length * length) / (2f * length);
            var high = Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
            var joint = root + line * along + bend * high;
            leg[0].rotation = Quaternion.FromToRotation(leg[1].position - root, joint - root) * leg[0].rotation;
            leg[1].rotation = Quaternion.FromToRotation(leg[2].position - leg[1].position, root + line * length - leg[1].position) * leg[1].rotation;
        }

        // 상태를 더하거나 동작만 바꾼다. next를 주면 끝나고 그 상태로 이어진다.
        private static void Add(string state, AnimationClip clip, string next)
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Folder + "AC_DojoMaster.controller");
            var machine = controller.layers[0].stateMachine;
            var found = Array.Find(machine.states, s => s.state.name == state).state;
            if (found == null) found = machine.AddState(state);
            found.motion = clip;
            if (next != null && found.transitions.Length == 0)
            {
                var transition = found.AddTransition(Array.Find(machine.states, s => s.state.name == next).state);
                transition.hasExitTime = true;
                transition.exitTime = 0.97f;
                transition.hasFixedDuration = true;
                transition.duration = 0.05f;
            }
            EditorUtility.SetDirty(controller);
        }
    }
}
