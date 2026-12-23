// 간판 이름 고치기 화면. 카메라가 간판 앞으로 가고, 아래 입력 칸에 적는 글자가 간판에 바로 보인다. 확인하면 이름을 걸고 취소하면 되돌린다
using System.Collections;
using Dosirak.Player;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Dosirak.Shop
{
    public class SignEditor : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private PlayerController controller;
        [SerializeField] private Camera cam;
        [Tooltip("고치는 동안 숨길 HUD.")]
        [SerializeField] private Canvas hud;

        [Header("화면")]
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_InputField field;
        [SerializeField] private TMP_Text placeholder;
        [SerializeField] private TMP_Text count;
        [SerializeField] private Button confirmButton;
        [SerializeField] private TMP_Text confirmText;
        [SerializeField] private Button cancelButton;
        [SerializeField] private TMP_Text cancelText;
        [Tooltip("가게 이름의 최대 글자 수.")]
        [SerializeField] private int maxLetters = 10;
        [Tooltip("카메라가 간판 앞으로 가고 돌아오는 시간(초).")]
        [SerializeField] private float moveSeconds = 0.6f;

        private InputActionMap playerMap;
        private InputActionMap signMap;
        private InputAction cancel;
        private ShopSign sign;
        private bool editing;
        private string shown;

        public bool IsOpen => sign != null;

        private void Awake()
        {
            playerMap = actions.FindActionMap("Player", true);
            signMap = actions.FindActionMap("Sign", true);
            cancel = signMap.FindAction("Cancel", true);
            field.characterLimit = maxLetters;
            field.onSubmit.AddListener(_ => Confirm());
            confirmButton.onClick.AddListener(Confirm);
            cancelButton.onClick.AddListener(() => Close(false));
            root.SetActive(false);
        }

        public void Open(ShopSign target)
        {
            if (IsOpen) return;
            sign = target;
            controller.MenuOpen = true;
            // 이름에 쓰는 글자가 이동, 건너뛰기 같은 조작 키로 먹히지 않게 한다.
            playerMap.Disable();
            signMap.Enable();
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            hud.enabled = false;
            var eye = cam.transform;
            var localPosition = eye.localPosition;
            var localRotation = eye.localRotation;
            var from = new Pose(eye.position, eye.rotation);
            var to = new Pose(sign.ViewPoint.position, sign.ViewPoint.rotation);
            yield return Move(from, to);

            title.text = Loc.Get("sign.title");
            placeholder.text = Loc.Get("sign.placeholder");
            confirmText.text = Loc.Get("sign.confirm");
            cancelText.text = Loc.Get("sign.cancel");
            field.text = sign.ShopName;
            shown = null;
            root.SetActive(true);
            field.ActivateInputField();
            editing = true;
            while (editing)
            {
                ShowTyped();
                if (cancel.WasPressedThisFrame()) Close(false);
                yield return null;
            }

            root.SetActive(false);
            yield return Move(to, from);
            eye.localPosition = localPosition;
            eye.localRotation = localRotation;
            hud.enabled = true;
            signMap.Disable();
            playerMap.Enable();
            controller.MenuOpen = false;
            sign = null;
        }

        private IEnumerator Move(Pose from, Pose to)
        {
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / moveSeconds)
            {
                var s = Mathf.SmoothStep(0f, 1f, t);
                cam.transform.SetPositionAndRotation(Vector3.Lerp(from.position, to.position, s), Quaternion.Slerp(from.rotation, to.rotation, s));
                yield return null;
            }
            cam.transform.SetPositionAndRotation(to.position, to.rotation);
        }

        // 조합 중인 한글까지 간판에 바로 보인다. 입력 칸 글자 끝에는 폭 없는 글자가 붙어 있어 뺀다.
        private void ShowTyped()
        {
            var typed = field.textComponent.text.Replace("\u200B", "");
            if (typed == shown) return;
            shown = typed;
            sign.Preview(typed.Trim());
            count.text = Loc.Get("sign.count", typed.Length, maxLetters);
            confirmButton.interactable = typed.Trim().Length > 0;
        }

        private void Confirm()
        {
            if (!editing) return;
            // 선택을 풀면 조합 중이던 마지막 글자까지 입력 칸에 들어간다.
            EventSystem.current.SetSelectedGameObject(null);
            if (field.text.Trim().Length > 0) Close(true);
            else field.ActivateInputField();
        }

        private void Close(bool save)
        {
            if (!editing) return;
            editing = false;
            if (save) sign.SetName(field.text.Trim());
            else sign.Preview(sign.ShopName);
        }
    }
}
