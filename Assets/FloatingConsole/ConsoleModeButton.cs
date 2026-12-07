using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace PicoUnity.ConsoleUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider), typeof(XRSimpleInteractable), typeof(Image))]
    public sealed class ConsoleModeButton : MonoBehaviour
    {
        [SerializeField] private ConsolePlacement placement;
        [SerializeField] private Text label;

        private FloatingConsole console;
        private XRSimpleInteractable target;
        private Image fill;
        private bool mouseHover;

        private void Awake()
        {
            console = GetComponentInParent<FloatingConsole>();
            target = GetComponent<XRSimpleInteractable>();
            fill = GetComponent<Image>();
        }

        private void OnEnable()
        {
            target.firstHoverEntered.AddListener(OnHoverEntered);
            target.lastHoverExited.AddListener(OnHoverExited);
            target.selectEntered.AddListener(OnSelected);
            console.PlacementChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            target.firstHoverEntered.RemoveListener(OnHoverEntered);
            target.lastHoverExited.RemoveListener(OnHoverExited);
            target.selectEntered.RemoveListener(OnSelected);
            console.PlacementChanged -= Refresh;
            mouseHover = false;
        }

        internal void SetMouseHover(bool value)
        {
            mouseHover = value;
            Refresh();
        }

        internal void Choose() => console.SetPlacement(placement);

        private void OnSelected(SelectEnterEventArgs args) => Choose();
        private void OnHoverEntered(HoverEnterEventArgs args) => Refresh();
        private void OnHoverExited(HoverExitEventArgs args) => Refresh();

        private void Refresh()
        {
            bool hovered = mouseHover || target.isHovered;
            if (placement == console.Placement)
            {
                fill.color = hovered ? new Color32(218, 255, 243, 255) : new Color32(164, 226, 210, 255);
                label.color = new Color32(16, 44, 44, 255);
            }
            else
            {
                fill.color = hovered ? new Color32(115, 169, 170, 153) : Color.clear;
                label.color = new Color32(232, 245, 244, 255);
            }
        }
    }
}
