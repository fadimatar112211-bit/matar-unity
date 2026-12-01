using UnityEngine;

namespace Matar.Characters
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class RangerMotor : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float moveSpeed = 5.2f;
        [SerializeField, Min(0.01f)] private float turnSpeed = 14f;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Animator animator;

        private CharacterController controller;
        private Vector2 moveInput;

        public Vector2 MoveInput
        {
            get => moveInput;
            set => moveInput = Vector2.ClampMagnitude(value, 1f);
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (visualRoot == null) visualRoot = transform;
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
            if (direction.sqrMagnitude > 1f) direction.Normalize();

            controller.SimpleMove(direction * moveSpeed);

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                visualRoot.rotation = Quaternion.Slerp(
                    visualRoot.rotation, target, turnSpeed * Time.deltaTime);
            }

            if (animator != null)
                animator.SetFloat("MoveSpeed", direction.magnitude, 0.1f, Time.deltaTime);
        }
    }
}
