using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject[] itemObjects;
    [SerializeField] private TMP_Text[] quantityTexts;


    public void UpdateItemQuantity(int itemID, int quantity) //ui informing the player of quantity and 
    {                                                               //showing them the item in inventory
        if (itemID < 0 || itemID >= itemObjects.Length)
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