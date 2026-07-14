using UnityEngine;

namespace ColorConnect3D
{
    /// <summary>
    /// Marker component providing the polygon bounds used by CameraFollow.
    /// Requires a PolygonCollider2D that defines the camera movement area.
    /// </summary>
    [RequireComponent(typeof(PolygonCollider2D))]
    public class CameraMargins : MonoBehaviour
    {
        
    }
}