using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;
#endif

namespace PicoUnity.ConsoleUI
{
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class ConsoleMousePreview : MonoBehaviour
    {
#if UNITY_EDITOR
        private Camera view;
        private Transform lookPivot;
        private Quaternion initialRotation;
        private bool isSimulatingLook;
        private ConsoleModeButton hovered;

        private void Awake()
        {
            view = GetComponent<Camera>();
            // The rig's tracked pose driver owns the camera's local rotation.
            lookPivot = transform.parent != null ? transform.parent : transform;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (XRSettings.isDeviceActive || InputSystem.GetDevice<XRHMD>()?.isTracked.isPressed == true)
            {
                EndPreview();
                return;
            }
            if (mouse == null || !Application.isFocused || !view.pixelRect.Contains(mouse.position.ReadValue()))
            {
                SetHover(null);
                return;
            }

            if (mouse.rightButton.isPressed)
            {
                SetHover(null);
                if (!isSimulatingLook)
                {
                    initialRotation = lookPivot.localRotation;
                    isSimulatingLook = true;
                }
                Vector2 delta = mouse.delta.ReadValue() * 0.16f;
                Vector3 angles = lookPivot.localEulerAngles;
                float pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, angles.x) - delta.y, -75f, 75f);
                lookPivot.localRotation = Quaternion.Euler(pitch, angles.y + delta.x, 0f);
                return;
            }

            Ray ray = view.ScreenPointToRay(mouse.position.ReadValue());
            ConsoleModeButton button = null;
            if (Physics.Raycast(ray, out RaycastHit hit, view.farClipPlane, view.cullingMask, QueryTriggerInteraction.Ignore))
                hit.collider.TryGetComponent(out button);

            SetHover(button != null && button.isActiveAndEnabled ? button : null);
            if (hovered != null && mouse.leftButton.wasPressedThisFrame)
                hovered.Choose();
        }

        private void SetHover(ConsoleModeButton value)
        {
            if (hovered == value)
                return;
            if (hovered != null)
                hovered.SetMouseHover(false);
            hovered = value;
            if (hovered != null)
                hovered.SetMouseHover(true);
        }

        private void EndPreview()
        {
            SetHover(null);
            if (isSimulatingLook)
            {
                lookPivot.localRotation = initialRotation;
                isSimulatingLook = false;
            }
        }

        private void OnDisable() => EndPreview();
#endif
    }
}
