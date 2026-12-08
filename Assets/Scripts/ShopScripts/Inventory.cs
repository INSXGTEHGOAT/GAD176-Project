using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{                                                       
    [SerializeField] private int capacity = 8;

    private Dictionary<int, int> itemQuantities = new Dictionary<int, int>();

    private int currentItemCount = 0;


    public bool IsFull()
    {
        return currentItemCount >= capacity;
    }


    public bool AddItem(int itemID)
    {
        if (IsFull())
        {
            Debug.Log("Inventory is full!");
            return false;
        }

        if (itemQuantities.ContainsKey(itemID))
        {
            itemQuantities[itemID]++;
        }
        else
        {
            itemQuantities.Add(itemID, 1);
        }

        currentItemCount++;

        Debug.Log("Item added. ID: " + itemID + " | Quantity: " + itemQuantities[itemID]);
        return true;
    }


    public bool HasItem(int itemID)
    {
        return itemQuantities.ContainsKey(itemID) && itemQuantities[itemID] > 0;
    }


    public bool RemoveItem(int itemID)
    {
        if (!HasItem(itemID))
        {
            Debug.Log("Item is not in the inventory!");
            return false;
        }

        
        itemQuantities[itemID]--;

        currentItemCount--;

        Debug.Log("One item removed. ID: " + itemID + " | Quantity remaining: " + itemQuantities[itemID]);

        if (itemQuantities[itemID] <= 0)
        {
            itemQuantities.Remove(itemID);
        }

        return true;
    }


    public int GetQuantity(int itemID)
    {
        if (itemQuantities.ContainsKey(itemID))
        {
            return itemQuantities[itemID];
        }

        return 0;
    }
}