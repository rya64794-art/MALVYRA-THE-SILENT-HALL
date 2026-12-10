
using UnityEngine;
using System.Collections;

public class DoorInteraction : InteractableObject
{
    [Header("Door Settings")]
    public Transform doorPivot;
    public float openAngle = 90f;
    public float animationSpeed = 2f;

    [Header("Audio")]
    public AudioSource doorAudio;
    public AudioClip openSound;
    public AudioClip closeSound;

    private bool isOpen = false;
    private bool isAnimating = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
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

        StartCoroutine(ToggleDoor());
    }

    IEnumerator ToggleDoor()
    {
        isAnimating = true;

        Quaternion targetRotation =
            isOpen ? closedRotation : openRotation;

        if (doorAudio != null)
        {
            AudioClip clip =
                isOpen ? closeSound : openSound;

            if (clip != null)
                doorAudio.PlayOneShot(clip);
        }

        while (Quaternion.Angle(
            doorPivot.localRotation,
            targetRotation) > 0.1f)
        {
            doorPivot.localRotation =
                Quaternion.Slerp(
                    doorPivot.localRotation,
                    targetRotation,
                    Time.deltaTime * animationSpeed
                );

            yield return null;
        }

        doorPivot.localRotation = targetRotation;

        isOpen = !isOpen;
        isAnimating = false;
    }
}
