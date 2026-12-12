using UnityEngine;

namespace AgenticStudio
{
    /// <summary>
    /// Marks the volume of one room. Used by the light-leak scanner to decide which room a light
    /// lives in and which rooms its light reaches. Put it on a GameObject with a BoxCollider set
    /// as trigger (ideally on the "Ignore Raycast" layer so it never blocks gameplay raycasts).
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    [DisallowMultipleComponent]
    public sealed class RoomVolume : MonoBehaviour
    {
        [Tooltip("Room identifier shown in reports. Defaults to the GameObject name.")]
        [SerializeField] private string roomId = string.Empty;

        private BoxCollider box;

        public string RoomId => string.IsNullOrEmpty(roomId) ? name : roomId;

        public BoxCollider Box
        {
            get
            {
                if (box == null) box = GetComponent<BoxCollider>();
                return box;
            }
        }

        /// <summary>True when the world-space point is inside the (oriented) box.</summary>
        public bool Contains(Vector3 worldPoint)
        {
            var b = Box;
            if (b == null) return false;
            Vector3 local = transform.InverseTransformPoint(worldPoint) - b.center;
            Vector3 half = b.size * 0.5f;
            return Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.y) <= half.y && Mathf.Abs(local.z) <= half.z;
        }

        private void Reset()
        {
            var b = GetComponent<BoxCollider>();
            b.isTrigger = true;
            gameObject.layer = 2; // Ignore Raycast
        }

        private void OnDrawGizmosSelected()
        {
            var b = Box;
            if (b == null) return;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.25f);
            Gizmos.DrawCube(b.center, b.size);
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 1f);
            Gizmos.DrawWireCube(b.center, b.size);
        }
    }
}
