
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

    private InteractableObject currentTarget;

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
            {
                currentTarget = target;
            }
        }

        UpdateInteractionUI();
    }

    void UpdateInteractionUI()
    {
        if (interactionText == null)
            return;

        if (currentTarget != null)
        {
            interactionText.text =
                "PRESS E TO INTERACT";
        }
        else
        {
            interactionText.text = "";
        }
    }

    public void Interact()
    {
        if (currentTarget != null)
        {
            currentTarget.Interact();
        }
    }
}
