// 스토리 단체 배달 나들이. 화면을 어둡게 했다가 배달할 건물 안에서 밝히고, 플레이어가 방을 찾아 들어가면 봉투를 바닥에 내려놓고 카메라가 대표에게 다가가 대화를 보인다
using System;
using System.Collections;
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Player;
using UnityEngine;

namespace Dosirak.Orders
{
    public class StoryTrip : MonoBehaviour
    {
        [Serializable]
        private class Place
        {
            public StoryOrderData story;
            public StoryVenue venue;
        }

        [SerializeField] private Settlement settlement;
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private Camera cam;
        [SerializeField] private CallScreen screen;
        [Tooltip("스토리마다 배달할 건물.")]
        [SerializeField] private Place[] places = new Place[0];
        [Tooltip("검은 화면으로 있는 시간(초).")]
        [SerializeField] private float blackSeconds = 0.8f;
        [Tooltip("연출 카메라가 다음 자리로 옮겨 가는 시간(초).")]
        [SerializeField] private float shotSeconds = 0.9f;

        [Tooltip("방에 들어서면 봉투 자리 앞 standOff(m)까지 이 빠르기(m/초)로 걸어간다.")]
        [SerializeField] private float walkSpeed = 2f;
        [SerializeField] private float standOff = 0.75f;
        [Tooltip("고개를 숙이며 봉투를 바닥까지 내려놓는 시간(초).")]
        [SerializeField] private float lowerSeconds = 0.9f;
        [Tooltip("대사에 딸린 소리(발차기)를 낸다.")]
        [SerializeField] private AudioSource voice;

        private StoryVenue venue;
        // 들고 들어간 봉투. 두고 온 것으로 치고 다음 날 없앤다.
        private Item bag;
        private Vector3 camHome;
        private Quaternion camHomeRotation;
        private Coroutine moving;

        // 건물에 가 있는 동안 켜진다. 대화가 끝나고 다음 날이 시작될 때 꺼진다.
        public bool Away => venue != null;

        private void Awake()
        {
            foreach (var place in places) place.venue.gameObject.SetActive(false);
        }

        // 건물로 간다. carried는 들고 들어갈 봉투이고, arrived는 방에 들어섰을 때 대화할 내용을 돌려준다. 대화가 끝나면 finished를 부른다.
        public void Go(StoryOrderData story, Item carried, Action onBlack, Func<IReadOnlyList<StoryLine>> lines, Func<IReadOnlyList<StoryLine>, CallScreen.Line[]> speak, Action finished)
        {
            venue = Array.Find(places, p => p.story == story).venue;
            bag = carried;
            StartCoroutine(Run(story, onBlack, lines, speak, finished));
        }

        private IEnumerator Run(StoryOrderData story, Action onBlack, Func<IReadOnlyList<StoryLine>> lines, Func<IReadOnlyList<StoryLine>, CallScreen.Line[]> speak, Action finished)
        {
            controller.Frozen = true;
            yield return settlement.Fade(0f, 1f);
            onBlack();
            venue.gameObject.SetActive(true);
            interactor.Take(bag);
            controller.Teleport(venue.ArrivePoint.position, venue.ArrivePoint.eulerAngles.y);
            yield return new WaitForSeconds(blackSeconds);
            yield return settlement.Fade(1f, 0f);
            controller.Frozen = false;

            while (!venue.IsInRoom(controller.transform.position + Vector3.up)) yield return null;
            controller.Frozen = true;
            yield return WalkToBagPoint();
            camHome = cam.transform.localPosition;
            camHomeRotation = cam.transform.localRotation;
            yield return LowerBag();
            var script = lines();
            screen.Open(null, speak(script), null, null, _ => finished(), story.SpeakerKey, index => Act(script[index]));
        }

        // 봉투 자리 앞까지 걸어가며 그쪽으로 몸을 돌린다.
        private IEnumerator WalkToBagPoint()
        {
            var t = controller.transform;
            var from = t.position;
            var fromYaw = t.eulerAngles.y;
            var away = Vector3.ProjectOnPlane(from - venue.BagPoint.position, Vector3.up);
            var to = venue.BagPoint.position + away.normalized * standOff;
            var yaw = Quaternion.LookRotation(-away).eulerAngles.y;
            var seconds = Mathf.Max(0.3f, Vector3.Distance(from, to) / walkSpeed);
            for (var time = 0f; time < 1f; time += Time.deltaTime / seconds)
            {
                var s = Mathf.SmoothStep(0f, 1f, time);
                controller.Teleport(Vector3.Lerp(from, to, s), Mathf.LerpAngle(fromYaw, yaw, s));
                yield return null;
            }
            controller.Teleport(to, yaw);
        }

        // 봉투를 손 자리에서 바닥까지 부드럽게 내린다. 눈은 봉투를 따라간다.
        private IEnumerator LowerBag()
        {
            var t = bag.transform;
            var from = new Pose(t.position, t.rotation);
            interactor.PutDown(from);
            var eye = cam.transform;
            var look = eye.rotation;
            for (var time = 0f; time < 1f; time += Time.deltaTime / lowerSeconds)
            {
                var s = Mathf.SmoothStep(0f, 1f, time);
                t.SetPositionAndRotation(Vector3.Lerp(from.position, venue.BagPoint.position, s), Quaternion.Slerp(from.rotation, venue.BagPoint.rotation, s));
                eye.rotation = Quaternion.Slerp(look, Quaternion.LookRotation(t.position - eye.position), s);
                yield return null;
            }
            t.SetPositionAndRotation(venue.BagPoint.position, venue.BagPoint.rotation);
        }

        // 대사 한 줄이 시작될 때 대표의 동작을 바꾸고 카메라를 옮긴다.
        private void Act(StoryLine line)
        {
            if (!string.IsNullOrEmpty(line.Act)) venue.Host.CrossFadeInFixedTime(line.Act, 0.2f);
            if (line.Sound != null) voice.PlayOneShot(line.Sound);
            if (moving != null) StopCoroutine(moving);
            moving = StartCoroutine(MoveCamera(venue.Shot(line.Shot)));
        }

        // 대화하는 동안 게임이 멈춰 있으므로 멈추지 않는 시간으로 잰다.
        private IEnumerator MoveCamera(Transform to)
        {
            var t = cam.transform;
            var from = new Pose(t.position, t.rotation);
            for (var time = 0f; time < 1f; time += Time.unscaledDeltaTime / shotSeconds)
            {
                var s = Mathf.SmoothStep(0f, 1f, time);
                t.SetPositionAndRotation(Vector3.Lerp(from.position, to.position, s), Quaternion.Slerp(from.rotation, to.rotation, s));
                yield return null;
            }
            t.SetPositionAndRotation(to.position, to.rotation);
        }

        // 다음 날이 시작될 때(검은 화면) 카메라를 되돌리고 건물을 끈다.
        public void Close()
        {
            if (venue == null) return;
            if (moving != null) StopCoroutine(moving);
            cam.transform.localPosition = camHome;
            cam.transform.localRotation = camHomeRotation;
            if (bag != null) Destroy(bag.gameObject);
            venue.gameObject.SetActive(false);
            venue = null;
        }
    }
}
