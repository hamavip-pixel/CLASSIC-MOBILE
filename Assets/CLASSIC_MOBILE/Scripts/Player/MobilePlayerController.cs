using UnityEngine;

namespace ClassicMobile
{
    [RequireComponent(typeof(CharacterController))]
    public class MobilePlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5.2f;
        public float rotationSpeed = 12f;
        public float jumpHeight = 1.15f;
        public float gravity = -22f;

        [Header("References")]
        public Transform cameraTarget;

        CharacterController controller;
        float verticalVelocity;

        void Awake() => controller = GetComponent<CharacterController>();

        void Update()
        {
            Vector2 input = MobileInput.Move;
#if UNITY_EDITOR || UNITY_STANDALONE
            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Input.GetButtonDown("Jump")) MobileInput.PressJump();
#endif
            Transform cam = Camera.main != null ? Camera.main.transform : transform;
            Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
            Vector3 direction = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (controller.isGrounded && MobileInput.ConsumeJump())
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            verticalVelocity += gravity * Time.deltaTime;
            Vector3 velocity = direction * moveSpeed;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
