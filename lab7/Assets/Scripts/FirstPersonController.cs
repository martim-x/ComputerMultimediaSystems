using UnityEngine;

namespace Lab7
{
    /// <summary>
    /// Учебный FPS-контроллер на CharacterController: WASD + мышь, гравитация, прыжок, захват курсора.
    /// Ввод — классический Input Manager (Input.GetAxis / KeyCode); в проекте включён режим
    /// "Both", поэтому legacy-ввод работает вместе с пакетом Input System.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Движение")]
        public float moveSpeed = 4.5f;
        public float lookSensitivity = 2.0f;
        public float gravity = -19.62f;
        public float jumpHeight = 1.1f;

        [Header("Обзор")]
        public Transform cameraPivot;
        public float maxPitch = 85f;
        public bool lockCursor = true;

        private CharacterController controller;
        private float pitch;
        private float verticalVelocity;

        public float Pitch => pitch;
        public float VerticalVelocity => verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Start()
        {
            if (lockCursor)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void OnDisable()
        {
            if (lockCursor)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        private void Update()
        {
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            ApplyLook(Input.GetAxis("Mouse X") * lookSensitivity, Input.GetAxis("Mouse Y") * lookSensitivity);
            ApplyMove(input, Time.deltaTime);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                TryJump();
            }
        }

        /// <summary>Поворот корпуса по yaw и камеры по pitch с ограничением.</summary>
        public void ApplyLook(float mouseX, float mouseY)
        {
            transform.Rotate(0f, mouseX, 0f, Space.Self);
            pitch = FirstPersonMotion.ClampPitch(pitch - mouseY, maxPitch);
            if (cameraPivot != null)
            {
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
        }

        /// <summary>
        /// Применяет движение, не читая устройства ввода: используется Update и редакторной проверкой.
        /// </summary>
        public void ApplyMove(Vector2 input, float deltaTime)
        {
            if (controller == null)
            {
                controller = GetComponent<CharacterController>();
            }

            if (controller == null || deltaTime <= 0f)
            {
                return;
            }

            Vector3 direction = FirstPersonMotion.PlanarDirection(transform.eulerAngles.y, input);
            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += gravity * deltaTime;
            Vector3 motion = direction * moveSpeed * deltaTime + Vector3.up * (verticalVelocity * deltaTime);
            controller.Move(motion);
        }

        public void TryJump()
        {
            if (controller != null && controller.isGrounded)
            {
                verticalVelocity = FirstPersonMotion.JumpVelocity(jumpHeight, gravity);
            }
        }
    }
}
