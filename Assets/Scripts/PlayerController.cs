
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float sprintMultiplier = 1.7f;
    public float crouchSpeedMultiplier = 0.5f;

    [Header("Camera")]
    public float lookSpeed = 0.12f;
    public Transform playerCamera;

    [Header("Noise System")]
    public PlayerNoiseController noiseController;

    [Header("Mobile Controls")]
    public bool sprintButtonHeld;
    public bool crouchButtonHeld;

    [Header("Stamina Connection")]
    public bool CanSprint = true;
    public bool IsRunning { get; private set; }

    private CharacterController controller;
    private float cameraPitch;

    private void Start()
    {
        controller = GetComponent<CharacterController>();

        if (noiseController == null)
            noiseController =
                GetComponent<PlayerNoiseController>();
    }

    private void Update()
    {
        Vector3 movement = Vector3.zero;

        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.position.x < Screen.width * 0.5f)
                {
                    movement.x +=
                        touch.deltaPosition.x / 50f;

                    movement.z +=
                        touch.deltaPosition.y / 50f;
                }
                else if (touch.phase == TouchPhase.Moved)
                {
                    transform.Rotate(
                        0,
                        touch.deltaPosition.x * lookSpeed,
                        0
                    );

                    cameraPitch -=
                        touch.deltaPosition.y * lookSpeed;

                    cameraPitch = Mathf.Clamp(
                        cameraPitch,
                        -70f,
                        70f
                    );

                    if (playerCamera != null)
                    {
                        playerCamera.localRotation =
                            Quaternion.Euler(
                                cameraPitch, 0, 0
                            );
                    }
                }
            }
        }
        else
        {
            movement.x = Input.GetAxis("Horizontal");
            movement.z = Input.GetAxis("Vertical");
        }

        movement = Vector3.ClampMagnitude(movement, 1f);

        bool hasMovement =
            movement.sqrMagnitude > 0.01f;

        bool crouching =
            crouchButtonHeld ||
            Input.GetKey(KeyCode.C);

        bool running =
            CanSprint &&
            !crouching &&
            hasMovement &&
            (sprintButtonHeld ||
             Input.GetKey(KeyCode.LeftShift));

        IsRunning = running;

        float currentSpeed = moveSpeed;

        if (crouching)
            currentSpeed *= crouchSpeedMultiplier;
        else if (running)
            currentSpeed *= sprintMultiplier;

        if (noiseController != null)
        {
            noiseController.isRunning = running;
            noiseController.isCrouching = crouching;
        }

        Vector3 direction =
            transform.right * movement.x +
            transform.forward * movement.z;

        direction = Vector3.ClampMagnitude(direction, 1f);

        controller.Move(
            direction * currentSpeed * Time.deltaTime
        );

        controller.Move(
            Vector3.down * 9.81f * Time.deltaTime
        );
    }
}
