using UnityEngine;

namespace ColorConnect3D
{
    /// <summary>
    /// Manages the main cube interactions: kill/win zones and triggering encouraging UI text based on nearby hits.
    /// </summary>
    public class MainCubeManager : MonoBehaviour
    {
        public static MainCubeManager Instance { get; private set; }

        [Header("Touch Tags Settings")]
        [Space]
        [Tooltip("Tag used to detect kill zones.")]
        public string killZoneTag;
        [Tooltip("Tag used to detect win zones.")]
        public string winZoneTag;

        [Header("Encouraging Text Settings")]
        [Space]
        [Tooltip("Layer mask for raycast to detect environment around the cube.")]
        public LayerMask encouragingTextHitLayerMask;
        [Tooltip("Parent/position where encouraging text is instantiated.")]
        public Transform encouragingTextInstantiatePosition;
        [Tooltip("Prefab for the encouraging text UI.")]
        public GameObject encouragingTextPrefab;

        [Header("Follow Target")]
        [Space]
        [Tooltip("Point for the camera to follow.")]
        public Transform cameraFollowTarget;
        [Tooltip("Placement point used to position new cubes.")]
        public Transform cubeToPlace;

        private float rayLength = 1f; // Length of the raycast
        private int hitsCount; // Number of hits from raycasting

        private void Awake()
        {
            Instance = this;
        }

        public void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(killZoneTag))
            {
                GameController.Instance.GameOver();
                Destroy(gameObject);
            }

            if (other.CompareTag(winZoneTag))
            {
                GameController.Instance.GameWin();
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Resets cube to the given position, then performs a proximity raycast to show encouraging text.
        /// </summary>
        public void ResetPosition(Transform lastPoint)
        {
            transform.position = lastPoint.position;
            Raycast(transform);
        }

        /// <summary>
        /// Casts rays in 4 directions to count nearby hits and show encouraging text based on hit count.
        /// </summary>
        public void Raycast(Transform hitTargetPosition)
        {
            Ray rayUp = new Ray(hitTargetPosition.position, hitTargetPosition.up);
            Debug.DrawRay(rayUp.origin, rayUp.direction * rayLength, Color.red, 2);

            if (Physics.Raycast(rayUp, out RaycastHit hitUp, rayLength, encouragingTextHitLayerMask))
                hitsCount++;

            Ray rayDown = new Ray(hitTargetPosition.position, -hitTargetPosition.up);
            Debug.DrawRay(rayDown.origin, rayDown.direction * rayLength, Color.red, 2);

            if (Physics.Raycast(rayDown, out RaycastHit hitDown, rayLength, encouragingTextHitLayerMask))
                hitsCount++;

            Ray rayRight = new Ray(hitTargetPosition.position, hitTargetPosition.right);
            Debug.DrawRay(rayRight.origin, rayRight.direction * rayLength, Color.red, 2);

            if (Physics.Raycast(rayRight, out RaycastHit hitRight, rayLength, encouragingTextHitLayerMask))
                hitsCount++;

            Ray rayLeft = new Ray(hitTargetPosition.position, -hitTargetPosition.right);
            Debug.DrawRay(rayLeft.origin, rayLeft.direction * rayLength, Color.red, 2);

            if (Physics.Raycast(rayLeft, out RaycastHit hitLeft, rayLength, encouragingTextHitLayerMask))
                hitsCount++;

            if (hitsCount >= 1)
            {
                GameObject newEncouragingTextPrefab = Instantiate(encouragingTextPrefab, encouragingTextInstantiatePosition.position, Quaternion.identity, encouragingTextInstantiatePosition);
                // Ensure the instance is active so coroutines can be started on its MonoBehaviours
                if (!newEncouragingTextPrefab.activeInHierarchy)
                    newEncouragingTextPrefab.SetActive(true);

                EncouragingText encouragingText = newEncouragingTextPrefab.GetComponent<EncouragingText>();
                if (encouragingText != null)
                    encouragingText.ShowText(hitsCount);
            }

            Invoke(nameof(ResetHitsCount), 0.1f);
        }

        /// <summary>
        /// Resets hit count and encodes the count into cameraFollowTarget Z (used elsewhere to drive UI).
        /// </summary>
        private void ResetHitsCount()
        {
            Vector3 newPosition = cameraFollowTarget.position;
            newPosition.z = hitsCount;
            cameraFollowTarget.position = newPosition;
            hitsCount = 0;
        }
    }
}