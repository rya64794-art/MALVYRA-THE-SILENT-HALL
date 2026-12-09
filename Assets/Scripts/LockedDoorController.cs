using UnityEngine;

public class LockedDoorController : MonoBehaviour
{
    public float openAngle = 90f;
    public float openSpeed = 2f;

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        closedRotation = transform.rotation;
        openRotation = closedRotation *
            Quaternion.Euler(0, openAngle, 0);
    }

    void Update()
    {
        Quaternion target = isOpen
            ? openRotation
            : closedRotation;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target,
            Time.deltaTime * openSpeed
        );
    }

    public void TryOpenDoor()
    {
        if (!KeyController.hasKey)
        {
            Debug.Log("PINTU TERKUNCI! CARI KUNCINYA...");
            return;
        }

        isOpen = !isOpen;
    }
}
