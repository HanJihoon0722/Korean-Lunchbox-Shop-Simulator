// 벽에 걸린 거울. 거울에 비친 눈 자리에 카메라를 두고 거울 틀만큼만 찍어 거울 면에 입힌다. 가까이서 볼 때만 찍는다
using UnityEngine;

namespace Dosirak.Interaction
{
    public class WallMirror : MonoBehaviour
    {
        [Tooltip("거울 면. 유니티 기본 Quad이고 크기가 곧 거울 크기다. 재질은 그림을 좌우로 뒤집어 입힌다.")]
        [SerializeField] private Renderer surface;
        [Tooltip("거울에 비친 모습을 찍는 카메라. 평소에는 꺼 둔다.")]
        [SerializeField] private Camera view;
        [Tooltip("이 거리(m)보다 멀면 찍지 않는다.")]
        [SerializeField] private float range = 4f;
        [Tooltip("거울 그림의 세로 화소 수.")]
        [SerializeField] private int pixels = 720;

        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private RenderTexture picture;

        private void OnEnable()
        {
            var size = surface.transform.lossyScale;
            picture = new RenderTexture(Mathf.RoundToInt(pixels * size.x / size.y), pixels, 24, RenderTextureFormat.DefaultHDR) { antiAliasing = 4 };
            view.targetTexture = picture;
            view.enabled = false;
            var block = new MaterialPropertyBlock();
            block.SetTexture(BaseMap, picture);
            surface.SetPropertyBlock(block);
        }

        private void OnDisable()
        {
            view.enabled = false;
            view.targetTexture = null;
            picture.Release();
            Destroy(picture);
        }

        // 눈이 다 움직인 뒤에 맞춘다.
        private void LateUpdate()
        {
            var eye = Camera.main;
            view.enabled = eye != null && surface.isVisible && Aim(eye.transform.position);
        }

        // 거울 뒤로 대칭인 자리에서 거울 틀을 창문 삼아 방을 내다본다. 거울보다 가까운 것은 찍히지 않는다.
        private bool Aim(Vector3 eye)
        {
            var frame = surface.transform;
            var normal = -frame.forward;
            var distance = Vector3.Dot(eye - frame.position, normal);
            if (distance < 0.02f || (eye - frame.position).sqrMagnitude > range * range) return false;
            var behind = eye - 2f * distance * normal;
            view.transform.SetPositionAndRotation(behind, Quaternion.LookRotation(normal, frame.up));
            var center = view.transform.InverseTransformPoint(frame.position);
            var half = frame.lossyScale * 0.5f;
            view.projectionMatrix = Matrix4x4.Frustum(center.x - half.x, center.x + half.x, center.y - half.y, center.y + half.y, distance, view.farClipPlane);
            return true;
        }
    }
}
