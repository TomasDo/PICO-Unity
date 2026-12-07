using System;
using UnityEngine;

namespace PicoUnity.ConsoleUI
{
    public enum ConsolePlacement
    {
        HeadFollow,
        WorldLocked
    }

    [DisallowMultipleComponent]
    public sealed class FloatingConsole : MonoBehaviour
    {
        [SerializeField] private Camera headCamera;
        [SerializeField] private ConsolePlacement placement = ConsolePlacement.HeadFollow;
        [SerializeField, Min(0.1f)] private float viewingDistance = 0.78f;
        [SerializeField, Range(0f, 40f)] private float degreesBelowGaze = 10f;
        [SerializeField, Min(0.01f)] private float followTime = 0.11f;

        private bool hasInitialPose;

        public ConsolePlacement Placement => placement;
        public event Action PlacementChanged;

        public void SetPlacement(ConsolePlacement value)
        {
            if (placement == value)
                return;

            placement = value;
            PlacementChanged?.Invoke();
        }

        private void LateUpdate()
        {
            if (hasInitialPose && placement == ConsolePlacement.WorldLocked)
                return;

            if (headCamera == null)
                headCamera = Camera.main;
            if (headCamera == null)
                return;

            Transform head = headCamera.transform;
            // Keep the title level when the wearer tilts their head sideways.
            Vector3 up = Mathf.Abs(Vector3.Dot(head.forward, Vector3.up)) < 0.999f ? Vector3.up : head.up;
            Quaternion targetRotation = Quaternion.LookRotation(head.forward, up) * Quaternion.Euler(degreesBelowGaze, 0f, 0f);
            Quaternion rotation = targetRotation;
            Vector3 center = head.position;
            if (hasInitialPose)
            {
                // Orbit around the eye position so a quick turn does not pull the panel through the viewer.
                float blend = 1f - Mathf.Exp(-Time.unscaledDeltaTime / followTime);
                Vector3 previousCenter = transform.position - transform.forward * viewingDistance;
                center = Vector3.Lerp(previousCenter, center, blend);
                rotation = Quaternion.Slerp(transform.rotation, targetRotation, blend);
            }

            transform.SetPositionAndRotation(center + rotation * (Vector3.forward * viewingDistance), rotation);
            hasInitialPose = true;
        }
    }
}
