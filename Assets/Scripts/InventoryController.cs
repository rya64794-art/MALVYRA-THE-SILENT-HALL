using UnityEngine;
using System.Collections.Generic;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance;

    private List<string> items = new List<string>();

    void Awake()
    {
        Instance = this;
    }

    public void AddItem(string itemName)
    {
        if (items.Contains(itemName))
            return;

        items.Add(itemName);

        Debug.Log("ITEM DIDAPATKAN: " + itemName);
    }

    public bool HasItem(string itemName)
    {
        return items.Contains(itemName);
    }

    public void RemoveItem(string itemName)
    {
        items.Remove(itemName);
    }

    public void ShowInventory()
    {
        Debug.Log("INVENTORY:");

        foreach (string item in items)
        {
            Debug.Log("- " + item);
        }
    }
}
