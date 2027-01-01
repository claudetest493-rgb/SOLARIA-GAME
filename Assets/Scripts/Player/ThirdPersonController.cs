using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Solaria.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 4.8f;
        [SerializeField] private float rotationSharpness = 12f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float jumpHeight = 1.35f;
        [SerializeField] private float sprintMultiplier = 1.55f;
        [SerializeField] private Transform cameraTransform;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 moveInput;
        private bool jumpRequested;
        private bool sprintHeld;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
            ReadKeyboardInput();
            MoveCharacter(Time.deltaTime);
        }

        // UI joystick can call this method to provide normalized movement input.
        public void SetMoveInput(Vector2 input)
        {
            moveInput = Vector2.ClampMagnitude(input, 1f);
        }

        public void RequestJump() { jumpRequested = true; }
        public void SetSprint(bool held) { sprintHeld = held; }
        public void ResetAfterRespawn()
        {
            verticalVelocity = Vector3.zero;
            moveInput = Vector2.zero;
            jumpRequested = false;
            sprintHeld = false;
        }

        private void ReadKeyboardInput()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                float x = 0f;
                float y = 0f;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
                if (Mathf.Abs(x) + Mathf.Abs(y) > 0f)
                    moveInput = Vector2.ClampMagnitude(new Vector2(x, y), 1f);
                else if (!Application.isMobilePlatform)
                    moveInput = Vector2.zero;
                if (Keyboard.current.spaceKey.wasPressedThisFrame) jumpRequested = true;
                sprintHeld = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
            }
#else
            if (!Application.isMobilePlatform)
            {
                moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                moveInput = Vector2.ClampMagnitude(moveInput, 1f);
                if (Input.GetKeyDown(KeyCode.Space)) jumpRequested = true;
                sprintHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            }
#endif
        }

        private void MoveCharacter(float deltaTime)
        {
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 direction = forward * moveInput.y + right * moveInput.x;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRotation, rotationSharpness * deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            if (jumpRequested && controller.isGrounded)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpRequested = false;

            verticalVelocity.y += gravity * deltaTime;
            float speed = moveSpeed * (sprintHeld ? sprintMultiplier : 1f);
            Vector3 velocity = direction * speed + verticalVelocity;
            controller.Move(velocity * deltaTime);
        }
    }
}
