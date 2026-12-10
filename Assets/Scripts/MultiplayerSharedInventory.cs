using UnityEngine;
using System.Collections.Generic;

public class MultiplayerSharedInventory : MonoBehaviour
{
    [System.Serializable]
    public class InventoryItem
    {
        public string itemName;
        public int amount;
    }

    public int maxItemSlots = 20;

    public List<InventoryItem> items =
        new List<InventoryItem>();

    public bool AddItem(string itemName, int amount)
    {
        if (string.IsNullOrWhiteSpace(itemName) ||
            amount <= 0)
            return false;

        foreach (InventoryItem item in items)
        {
            if (item.itemName == itemName)
            {
                item.amount += amount;
                return true;
            }
        }

        if (items.Count >= maxItemSlots)
            return false;

        items.Add(new InventoryItem
        {
            itemName = itemName,
            amount = amount
        });

        return true;
    }

    public bool UseItem(string itemName)
    {
        foreach (InventoryItem item in items)
        {
            if (item.itemName == itemName &&
                item.amount > 0)
            {
                item.amount--;

                if (item.amount <= 0)
                    items.Remove(item);

                return true;
            }
        }

        return false;
    }

    public int GetItemAmount(string itemName)
    {
        foreach (InventoryItem item in items)
        {
            if (item.itemName == itemName)
                return item.amount;
        }

        return 0;
    }

    public void ClearInventory()
    {
        items.Clear();
    }
}
