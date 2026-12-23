// 튜토리얼에서 기구를 놓을 정해진 자리. 든 기구로 이 근처를 겨누면 위치와 방향을 이 자리에 딱 맞춘다. 원점과 방향이 놓였을 때의 기구 루트다
using UnityEngine;

namespace Dosirak.Placement
{
    public class SnapSpot : MonoBehaviour
    {
        [Tooltip("기구가 놓일 부피보다 이만큼(m) 넓은 곳을 겨눠도 맞춘다.")]
        [SerializeField] private float margin = 0.2f;
        [Tooltip("이 자리에 놓인 것으로 보는 거리(m).")]
        [SerializeField] private float tolerance = 0.03f;
        [Tooltip("겹침을 검사할 때 줄이는 여유(m). 딱 붙은 작업대 윗면을 겹침으로 보지 않는다.")]
        [SerializeField] private float skin = 0.005f;

        public bool IsAt(Movable movable) => Vector3.Distance(movable.transform.position, transform.position) <= tolerance;

        // ray가 reach 안에서 이 자리를 겨누는지. 겨누면 맞춘 자리를 주고, 다른 것과 겹치면 canPlace가 false다.
        public bool TrySnap(Ray ray, float reach, Bounds localBox, out Pose pose, out bool canPlace)
        {
            pose = new Pose(transform.position, transform.rotation);
            canPlace = false;
            var back = Quaternion.Inverse(pose.rotation);
            var local = new Ray(back * (ray.origin - pose.position), back * ray.direction);
            var aim = localBox;
            aim.Expand(margin * 2f);
            if (!aim.IntersectRay(local, out var distance) || distance > reach) return false;
            canPlace = !Physics.CheckBox(pose.position + pose.rotation * localBox.center, localBox.extents - Vector3.one * skin, pose.rotation,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            return true;
        }
    }
}
