using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int capacity = 6;

    private Dictionary<int, int> itemQuantities = new Dictionary<int, int>();

    private int currentItemCount = 0;


    
    public bool IsFull() //checking whether inventory's full
    {
        return currentItemCount >= capacity;
    }

    public bool AddItem(int itemID) //adding one copy of an item and increasing its quantity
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

        Debug.Log("Item added. ID: " + itemID +
                  " | Quantity: " + itemQuantities[itemID]);

        return true;
    }

    public bool HasItem(int itemID) //checking whether player owns at least one copy of an item
    {
        return itemQuantities.ContainsKey(itemID)
            && itemQuantities[itemID] > 0;
    }

    public bool RemoveItem(int itemID) //removes one copy of an item from the inventory
    {
        if (!HasItem(itemID))
        {
            Debug.Log("Item is not in the inventory!");
            return false;
        }

        itemQuantities[itemID]--;
        currentItemCount--;

        Debug.Log("One item removed. ID: " + itemID +
                  " | Quantity remaining: " + itemQuantities[itemID]);

        if (itemQuantities[itemID] <= 0)
        {
            itemQuantities.Remove(itemID);
        }

        return true;
    }

    public int GetQuantity(int itemID) //returns the number of copies currently owned
    {
        if (itemQuantities.TryGetValue(itemID, out int quantity))
        {
            return quantity;
        }

        return 0;
    }
}