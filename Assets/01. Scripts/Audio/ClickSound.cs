// 마우스로 화면의 버튼과 슬라이더를 누를 때 클릭 소리를 내는 컴포넌트. PC, 정산, 간판, Esc 메뉴 등 모든 화면에 함께 쓴다
using System.Collections.Generic;
using Dosirak.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Dosirak.Audio
{
    public class ClickSound : MonoBehaviour
    {
        [SerializeField] private SoundData sound;

        private readonly List<RaycastResult> results = new List<RaycastResult>();
        private AudioSource source;

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            sound.Setup(source);
            source.volume = sound.Volume;
            source.spatialBlend = 0f;
            // Esc 메뉴가 소리를 멈춘 동안에도 들린다.
            source.ignoreListenerPause = true;
        }

        private void Update()
        {
            if (Cursor.lockState == CursorLockMode.Locked) return;
            var events = EventSystem.current;
            if (events == null || !(events.currentInputModule is InputSystemUIInputModule input)) return;
            if (!input.leftClick.action.WasPressedThisFrame()) return;
            results.Clear();
            events.RaycastAll(new PointerEventData(events) { position = input.point.action.ReadValue<Vector2>() }, results);
            if (results.Count == 0) return;
            var target = results[0].gameObject.GetComponentInParent<Selectable>();
            if (target != null && target.IsInteractable()) source.Play();
        }
    }
}
