using UnityEngine;

namespace Matar.CameraSystem
{
    public sealed class MatarCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0.1f)] private float followDistance = 10f;
        [SerializeField, Min(0.1f)] private float cameraHeight = 14f;
        [SerializeField, Range(35f, 75f)] private float pitch = 55f;
        [SerializeField, Min(0.01f)] private float smoothTime = 0.18f;

        private Vector3 velocity;

        public void SetTarget(Transform newTarget) => target = newTarget;

        private void LateUpdate()
        {
            if (target == null) return;

            Quaternion orbit = Quaternion.Euler(pitch, 0f, 0f);
            Vector3 offset = orbit * new Vector3(0f, 0f, -followDistance);
            offset.y += cameraHeight - followDistance * Mathf.Sin(pitch * Mathf.Deg2Rad);

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(
                transform.position, desiredPosition, ref velocity, smoothTime);

            Vector3 lookPoint = target.position + Vector3.up * 1.1f;
            transform.rotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        }
    }
}
