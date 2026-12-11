
using UnityEngine;

public class KeyPickup : InteractableObject
{
    [Header("Key Settings")]
    public string keyID = "SchoolKey";

    private bool collected = false;

    public override string GetInteractionPrompt()
    {
        return "PRESS E TO PICK UP KEY";
    }

    public override void Interact()
    {
        if (collected)
            return;

        KeyInventory inventory =
            FindObjectOfType<KeyInventory>();

        if (inventory == null)
        {
            interactionFeedback =
                "KEY INVENTORY NOT FOUND!";
            return;
        }

        inventory.AddKey(keyID);

        collected = true;

        interactionFeedback =
            "KEY ACQUIRED: " + keyID;

        gameObject.SetActive(false);

        Debug.Log("KUNCI BERHASIL DIAMBIL: " + keyID);
    }
}
