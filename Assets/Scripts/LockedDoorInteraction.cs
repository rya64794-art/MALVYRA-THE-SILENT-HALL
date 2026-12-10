
using UnityEngine;
using System.Collections;

public class LockedDoorInteraction : InteractableObject
{
    [Header("Lock Settings")]
    public string requiredKeyID = "SchoolKey";
    public bool consumeKey = false;

    [Header("Door Settings")]
    public Transform doorPivot;
    public float openAngle = 90f;
    public float animationSpeed = 2f;

    private KeyInventory inventory;
    private bool isOpen = false;
    private bool isAnimating = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        inventory = FindObjectOfType<KeyInventory>();

        if (doorPivot == null)
            doorPivot = transform;

        closedRotation = doorPivot.localRotation;
        openRotation = closedRotation *
            Quaternion.Euler(0f, openAngle, 0f);
    }

    public override void Interact()
    {
        if (isAnimating)
            return;

        if (!isOpen)
        {
            if (inventory == null)
                inventory = FindObjectOfType<KeyInventory>();

            if (inventory == null ||
                !inventory.HasKey(requiredKeyID))
            {
                Debug.Log("PINTU TERKUNCI! KAMU MEMBUTUHKAN KUNCI: "
                    + requiredKeyID);
                return;
            }

            if (consumeKey)
                inventory.RemoveKey(requiredKeyID);
        }

        StartCoroutine(ToggleDoor());
    }

    IEnumerator ToggleDoor()
    {
        isAnimating = true;

        Quaternion targetRotation =
            isOpen ? closedRotation : openRotation;

        while (Quaternion.Angle(
            doorPivot.localRotation,
            targetRotation) > 0.1f)
        {
            doorPivot.localRotation = Quaternion.Slerp(
                doorPivot.localRotation,
                targetRotation,
                Time.deltaTime * animationSpeed
            );

            yield return null;
        }

        doorPivot.localRotation = targetRotation;
        isOpen = !isOpen;
        isAnimating = false;

        Debug.Log(isOpen ? "PINTU BERHASIL DIBUKA!" :
            "PINTU BERHASIL DITUTUP!");
    }
}
