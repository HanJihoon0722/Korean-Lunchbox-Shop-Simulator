// 소화기. 손에 들고 왼쪽 클릭을 누르는 동안 앞으로 분말을 뿜어 튀김기 불을 끈다. 다 떨어지지 않는다
using Dosirak.Audio;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class Extinguisher : MonoBehaviour
    {
        [Tooltip("노즐 끝에서 나오는 분말 파티클.")]
        [SerializeField] private ParticleSystem powder;
        [Tooltip("불에 닿는 거리(m).")]
        [SerializeField] private float range = 4f;
        [SerializeField] private SoundLoop sprayLoop;

        private int sprayedFrame = -1;

        // 이번 프레임에 뿜는다. 누르고 있는 동안 매 프레임 부른다.
        public void Spray(Ray aim)
        {
            sprayedFrame = Time.frameCount;
            powder.transform.rotation = Quaternion.LookRotation(aim.GetPoint(range) - powder.transform.position);
            if (!powder.isEmitting) powder.Play(true);
            FryerFire.Spray(aim, range);
        }

        private void LateUpdate()
        {
            if (sprayLoop != null) sprayLoop.Amount = sprayedFrame == Time.frameCount ? 1f : 0f;
            if (powder.isEmitting && sprayedFrame != Time.frameCount) powder.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
