using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject[] itemObjects;
    [SerializeField] private TMP_Text[] quantityTexts;


    //----------------------- shows, hides, and updates the quantity display of an inventory item
    public void UpdateItemQuantity(int itemID, int quantity)
    {
        if (itemID < 0 ||
            itemID >= itemObjects.Length ||
            itemID >= quantityTexts.Length)
        {
            Debug.LogWarning("Invalid item ID: " + itemID);
            return;
        }

        if (quantity > 0)
        {
            itemObjects[itemID].SetActive(true);
            quantityTexts[itemID].text = "x" + quantity;
        }
        else
        {
            itemObjects[itemID].SetActive(false);
            quantityTexts[itemID].text = "";
        }
    }
}