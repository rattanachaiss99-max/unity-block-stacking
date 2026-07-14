using UnityEngine;

namespace ColorConnect3D
{
    /// <summary>
    /// Destroys the GameObject after a delay.
    /// </summary>
    public class DestroyAfter : MonoBehaviour
    {
        [Tooltip("Time in seconds after which the object will be destroyed.")]
        public float destroyTime; // Time in seconds after which the object will be destroyed

        void Start()
        {
            Destroy(gameObject, destroyTime); // Destroy the object after the specified time
        }
    }
}