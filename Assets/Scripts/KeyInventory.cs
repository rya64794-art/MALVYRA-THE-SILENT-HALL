
using System.Collections.Generic;
using UnityEngine;

public class KeyInventory : MonoBehaviour
{
    private HashSet<string> collectedKeys =
        new HashSet<string>();

    public void AddKey(string keyID)
    {
        if (string.IsNullOrEmpty(keyID))
            return;

        if (collectedKeys.Add(keyID))
        {
            Debug.Log("KUNCI DITAMBAHKAN: " + keyID);
        }
    }

    public bool HasKey(string keyID)
    {
        return collectedKeys.Contains(keyID);
    }

    public void RemoveKey(string keyID)
    {
        collectedKeys.Remove(keyID);
    }
}
