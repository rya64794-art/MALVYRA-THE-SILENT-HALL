
using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Text interactionText;

    [Header("Interaction Settings")]
    public float interactionDistance = 3f;
    public KeyCode interactionKey = KeyCode.E;

    [Header("Message Settings")]
    public float messageDuration = 2.5f;

    private InteractableObject currentTarget;
    private string statusMessage = "";
    private float messageTimer = 0f;

    void Start()
    {
        if (interactionText != null)
            interactionText.text = "";
    }

    void Update()
    {
        DetectInteractable();

        if (Input.GetKeyDown(interactionKey))
        {
            Interact();
        }

        UpdateMessageTimer();
        UpdateInteractionUI();
    }

    void DetectInteractable()
    {
        currentTarget = null;

        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(
            ray,
            out hit,
            interactionDistance))
        {
            InteractableObject target =
                hit.collider.GetComponentInParent
                <InteractableObject>();

            if (target != null)
                currentTarget = target;
        }
    }

    void UpdateMessageTimer()
    {
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;

            if (messageTimer <= 0f)
                statusMessage = "";
        }
    }

    void UpdateInteractionUI()
    {
        if (interactionText == null)
            return;

        if (!string.IsNullOrEmpty(statusMessage))
        {
            interactionText.text = statusMessage;
        }
        else if (currentTarget != null)
        {
            interactionText.text =
                currentTarget.GetInteractionPrompt();
        }
        else
        {
            interactionText.text = "";
        }
    }

    public void Interact()
    {
        if (currentTarget == null)
            return;

        currentTarget.Interact();

        if (!string.IsNullOrEmpty(
            currentTarget.interactionFeedback))
        {
            ShowMessage(
                currentTarget.interactionFeedback
            );

            currentTarget.interactionFeedback = "";
        }
    }

    public void ShowMessage(string message)
    {
        statusMessage = message;
        messageTimer = messageDuration;
    }
}
