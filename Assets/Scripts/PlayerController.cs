using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float lookSpeed = 0.12f;
    public Transform playerCamera;

    private CharacterController controller;
    private float cameraPitch;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector3 movement = Vector3.zero;

        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.position.x < Screen.width * 0.5f)
                {
                    movement.x += touch.deltaPosition.x / 50f;
                    movement.z += touch.deltaPosition.y / 50f;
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
                        cameraPitch, -70f, 70f
                    );

                    if (playerCamera != null)
                        playerCamera.localRotation =
                            Quaternion.Euler(cameraPitch, 0, 0);
                }
            }
        }
        else
        {
            movement.x = Input.GetAxis("Horizontal");
            movement.z = Input.GetAxis("Vertical");
        }

        Vector3 direction =
            transform.right * movement.x +
            transform.forward * movement.z;

        direction = Vector3.ClampMagnitude(direction, 1f);

        controller.Move(
            direction * moveSpeed * Time.deltaTime
        );

        controller.Move(
            Vector3.down * 9.81f * Time.deltaTime
        );
    }
}
