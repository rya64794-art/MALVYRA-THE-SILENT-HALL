
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [Min(0.1f)]
    public float moveSpeed = 3f;

    [Min(1f)]
    public float sprintMultiplier = 1.7f;

    [Min(0.1f)]
    public float crouchSpeedMultiplier = 0.5f;

    [Header("Gravity")]
    public float gravity = -20f;

    [Header("Camera")]
    [Min(0.01f)]
    public float lookSpeed = 0.12f;

    public Transform playerCamera;

    [Header("Noise System")]
    public PlayerNoiseController noiseController;

    [Header("Mobile Controls")]
    public bool mobileControlsEnabled;

    private Vector2 mobileMovementInput;
    private Vector2 mobileLookInput;

    public bool sprintButtonHeld;
    public bool crouchButtonHeld;

    [Header("Stamina Connection")]
    public bool CanSprint = true;

    public bool IsRunning { get; private set; }

    private CharacterController controller;
    private float cameraPitch;
    private float verticalVelocity;

    private void Start()
    {
        controller = GetComponent<CharacterController>();

        if (noiseController == null)
        {
            noiseController =
                GetComponent<PlayerNoiseController>();
        }
    }

    private void Update()
    {
        if (controller == null || !controller.enabled)
            return;

        Vector2 movementInput;

        if (mobileControlsEnabled)
        {
            movementInput = mobileMovementInput;
        }
        else
        {
            movementInput = new Vector2(
                Input.GetAxis("Horizontal"),
                Input.GetAxis("Vertical")
            );
        }

        movementInput = Vector2.ClampMagnitude(
            movementInput,
            1f
        );

        ApplyCameraLook();

        bool hasMovement =
            movementInput.sqrMagnitude > 0.01f;

        bool crouching =
            crouchButtonHeld ||
            (!mobileControlsEnabled &&
             Input.GetKey(KeyCode.C));

        bool running =
            CanSprint &&
            !crouching &&
            hasMovement &&
            (sprintButtonHeld ||
             (!mobileControlsEnabled &&
              Input.GetKey(KeyCode.LeftShift)));

        IsRunning = running;

        float currentSpeed = moveSpeed;

        if (crouching)
        {
            currentSpeed *= crouchSpeedMultiplier;
        }
        else if (running)
        {
            currentSpeed *= sprintMultiplier;
        }

        if (noiseController != null)
        {
            noiseController.isRunning = running;
            noiseController.isCrouching = crouching;
        }

        Vector3 direction =
            transform.right * movementInput.x +
            transform.forward * movementInput.y;

        direction = Vector3.ClampMagnitude(direction, 1f);

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity =
            direction * currentSpeed;

        velocity.y = verticalVelocity;

        controller.Move(
            velocity * Time.deltaTime
        );
    }

    private void ApplyCameraLook()
    {
        Vector2 lookInput = mobileLookInput;

        mobileLookInput = Vector2.zero;

        if (lookInput.sqrMagnitude > 0f)
        {
            transform.Rotate(
                0f,
                lookInput.x * lookSpeed,
                0f
            );

            cameraPitch -= lookInput.y * lookSpeed;

            cameraPitch = Mathf.Clamp(
                cameraPitch,
                -70f,
                70f
            );

            if (playerCamera != null)
            {
                playerCamera.localRotation =
                    Quaternion.Euler(cameraPitch, 0f, 0f);
            }
        }

        if (!mobileControlsEnabled)
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            transform.Rotate(
                0f,
                mouseX * lookSpeed,
                0f
            );

            cameraPitch -= mouseY * lookSpeed;

            cameraPitch = Mathf.Clamp(
                cameraPitch,
                -70f,
                70f
            );

            if (playerCamera != null)
            {
                playerCamera.localRotation =
                    Quaternion.Euler(cameraPitch, 0f, 0f);
            }
        }
    }

    // Dipanggil oleh joystick virtual.
    public void SetMovementInput(Vector2 input)
    {
        mobileMovementInput = Vector2.ClampMagnitude(
            input,
            1f
        );
    }

    // Dipanggil oleh area sentuh kamera.
    public void SetLookInput(Vector2 delta)
    {
        mobileLookInput += delta;
    }

    // Aktifkan mode kontrol Android.
    public void SetMobileControlsEnabled(bool enabled)
    {
        mobileControlsEnabled = enabled;

        mobileMovementInput = Vector2.zero;
        mobileLookInput = Vector2.zero;
    }

    public void SetSprintHeld(bool held)
    {
        sprintButtonHeld = held;
    }

    public void SetCrouchHeld(bool held)
    {
        crouchButtonHeld = held;
    }

    private void OnDisable()
    {
        IsRunning = false;
        sprintButtonHeld = false;
        crouchButtonHeld = false;
        mobileMovementInput = Vector2.zero;
        mobileLookInput = Vector2.zero;

        if (noiseController != null)
        {
            noiseController.isRunning = false;
            noiseController.isCrouching = false;
        }
    }
}
