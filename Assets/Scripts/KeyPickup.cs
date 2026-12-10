
using UnityEngine;

public class KeyPickup : InteractableObject
{
    [Header("Key Settings")]
    public string keyID = "SchoolKey";

    private bool collected = false;

    public override void Interact()
    {
        if (collected)
            return;

        KeyInventory inventory =
            FindObjectOfType<KeyInventory>();

        if (inventory == null)
        {
            Debug.LogWarning("KEY INVENTORY BELUM DITEMUKAN!");
            return;
        }

        inventory.AddKey(keyID);

        collected = true;
        gameObject.SetActive(false);

        Debug.Log("KUNCI BERHASIL DIAMBIL: " + keyID);
    }
}
