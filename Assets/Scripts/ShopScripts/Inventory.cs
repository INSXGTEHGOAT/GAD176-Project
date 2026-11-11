using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int capacity = 8;

    private List<int> itemIDs = new List<int>();


    public bool IsFull()
    {
        return itemIDs.Count >= capacity;
    }


    public bool AddItem(int itemID)
    {
        if (IsFull())
        {
            Debug.Log("Inventory is full!");
            return false;
        }

        itemIDs.Add(itemID);

        Debug.Log("Item added to inventory. ID: " + itemID);

        return true;
    }


    public bool HasItem(int itemID)
    {
        return itemIDs.Contains(itemID);
    }


    public bool RemoveItem(int itemID)
    {
        if (!HasItem(itemID))
        {
            Debug.Log("Item is not in the inventory!");
            return false;
        }

        itemIDs.Remove(itemID);

        Debug.Log("Item removed from inventory. ID: " + itemID);

        return true;
    }
}
