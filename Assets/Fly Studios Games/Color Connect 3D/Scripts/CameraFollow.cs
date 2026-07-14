using UnityEngine;

namespace ColorConnect3D
{
    /// <summary>
    /// Smoothly follows a target while clamping the camera within polygon bounds (CameraMargins).
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Header("Follow Camera Settings")]
        [Space]
        [Tooltip("Transform the camera follows.")]
        public Transform target;

        [Tooltip("Initial positional offset from the target.")]
        public Vector3 initialOffset;

        [Tooltip("SmoothDamp interpolation time in seconds.")]
        [Range(0f, 1f)]
        public float smoothTime = 0.25f;

        [Tooltip("Additional padding applied to camera bounds.")]
        public float paddingOffset;

        private Vector3 currentVelocity;

        private CameraMargins cameraMargins;
        private PolygonCollider2D cameraMarginsPolygonCollider2D;

        private void Start()
        {
            cameraMargins = FindObjectOfType<CameraMargins>();

            if (cameraMargins != null)
            {
                cameraMarginsPolygonCollider2D = cameraMargins.GetComponent<PolygonCollider2D>();
            }
            else
            {
                Debug.LogWarning("CameraMargins component not found in the scene.");
            }

            if (target != null)
            {
                // Set initial camera position based on target and offset
                transform.position = target.position + initialOffset;
            }
        }

        private void LateUpdate()
        {
            if (target == null || cameraMargins == null)
                return;

            // Desired position of the camera relative to target
            Vector3 desiredPosition = target.position + initialOffset;

            // Calculate bounds with padding
            Bounds bounds = cameraMarginsPolygonCollider2D.bounds;
            bounds.Expand(paddingOffset);

            // Clamp the desired position inside bounds
            Vector3 clampedPosition = ClampToBox(desiredPosition, bounds);

            // Smoothly move the camera
            transform.position = Vector3.SmoothDamp(transform.position, clampedPosition, ref currentVelocity, smoothTime);
        }

        /// <summary>
        /// Clamps a position inside a 2D bounds box (X/Y).
        /// </summary>
        private Vector3 ClampToBox(Vector3 position, Bounds bounds)
        {
            Vector3 clampedPosition = position;
            clampedPosition.x = Mathf.Clamp(clampedPosition.x, bounds.min.x, bounds.max.x);
            clampedPosition.y = Mathf.Clamp(clampedPosition.y, bounds.min.y, bounds.max.y);
            return clampedPosition;
        }
    }
}